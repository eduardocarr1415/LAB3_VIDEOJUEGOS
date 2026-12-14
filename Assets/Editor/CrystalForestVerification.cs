using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CrystalForest;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

[InitializeOnLoad]
public static class CrystalForestVerification
{
    static CrystalForestVerification()
    {
        EditorApplication.playModeStateChanged += state =>
        {
            if (state == PlayModeStateChange.EnteredPlayMode && File.Exists("Temp/CrystalForest.verify"))
            {
                File.Delete("Temp/CrystalForest.verify");
                new GameObject("Verificación temporal").AddComponent<CrystalForestRuntimeVerification>();
            }
        };
    }
}

public sealed class CrystalForestRuntimeVerification : MonoBehaviour
{
    readonly List<string> results = new List<string>();
    readonly List<string> errors = new List<string>();
    void Check(bool value, string label) { results.Add((value ? "PASS " : "FAIL ") + label); if (!value) Debug.LogError("Prueba: " + label); }
    void OnEnable() { Application.logMessageReceived += Log; }
    void OnDisable() { Application.logMessageReceived -= Log; }
    void Log(string message,string stack,LogType type) { if(type == LogType.Error || type == LogType.Exception) errors.Add(message+"\n"+stack); }
    IEnumerator Start()
    {
        var previousInputBehavior=InputSystem.settings.editorInputBehaviorInPlayMode;
        InputSystem.settings.editorInputBehaviorInPlayMode=InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        var testKeyboard=InputSystem.AddDevice<Keyboard>("CrystalForestTestKeyboard");
        testKeyboard.MakeCurrent();
        yield return null; yield return null;
        var game=FindFirstObjectByType<LocalGame>();
        if(!game) { Check(false,"Existe LocalGame"); Finish(); yield break; }
        Check(game.InMenu && game.ui.menu.activeSelf,"Menú inicial visible");
        Check(game.crystals.Length == 6 && game.crystals.Select(c=>c.crystalId).Distinct().Count()==6,"Exactamente seis cristales con ID único");
        Check(GameObject.Find("NetworkManager")==null,"NetworkManager inactivo durante partida local");
        foreach(var m in FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None).SelectMany(r=>r.sharedMaterials).Where(m=>m))
            if(!m.shader || !m.shader.isSupported) Check(false,"Shader compatible: "+m.name);
        Check(!FindObjectsByType<Transform>(FindObjectsInactive.Include,FindObjectsSortMode.None).Any(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject)>0),"Sin componentes MonoBehaviour perdidos");
        Directory.CreateDirectory("Documentation/Evidence");
        ScreenCapture.CaptureScreenshot("Documentation/Evidence/menu.png"); yield return new WaitForSeconds(.3f);
        for(int index=0;index<2;index++)
        {
            game.ShowMenu(); game.Select(index); game.Play(); yield return new WaitForSeconds(.2f);
            Check(game.Selection==index && game.ActivePlayer.gameObject.activeSelf && game.players.Count(p=>p.gameObject.activeSelf)==1,"Selección y único personaje activo: "+game.CharacterName);
            var player=game.ActivePlayer;
            var animator=player.GetComponentInChildren<Animator>();
            Check(animator.avatar && animator.avatar.isValid && animator.avatar.isHuman && !animator.applyRootMotion,"Avatar Humanoid y root motion desactivado: "+game.CharacterName);
            yield return new WaitForSeconds(.2f);
            Check(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"),"Estado Idle: "+game.CharacterName);
            var before=player.transform.position;
            // Exercise the real keyboard input component via the installed Input System.
            InputSystem.QueueStateEvent(testKeyboard,new KeyboardState(Key.W));
            yield return new WaitForSeconds(.45f);
            results.Add($"INFO {game.CharacterName}: before={before} after={player.transform.position} input={player.GetComponent<LocalPlayerInput>().Direction} accept={player.GetComponent<LocalPlayerInput>().AcceptInput} canMove={player.CanMove} key={testKeyboard.wKey.isPressed} current={Keyboard.current?.name} state={animator.GetCurrentAnimatorStateInfo(0).shortNameHash}");
            foreach(var renderer in player.GetComponentsInChildren<Renderer>()) results.Add($"INFO Renderer {renderer.name}: enabled={renderer.enabled} bounds={renderer.bounds} scale={renderer.transform.lossyScale}");
            Check(player.transform.position.z>before.z+.5f && animator.GetBool("Caminando") && animator.GetCurrentAnimatorStateInfo(0).IsName("Walking"),"W mueve y activa Walking: "+game.CharacterName);
            InputSystem.QueueStateEvent(testKeyboard,new KeyboardState());
            yield return new WaitForSeconds(.35f);
            Check(animator.GetCurrentAnimatorStateInfo(0).IsName("Idle"),"Transición de vuelta a Idle: "+game.CharacterName);
            before=player.transform.position;
            InputSystem.QueueStateEvent(testKeyboard,new KeyboardState(Key.RightArrow));
            yield return new WaitForSeconds(.35f);
            InputSystem.QueueStateEvent(testKeyboard,new KeyboardState());
            Check(player.transform.position.x>before.x+.4f,"Flechas desplazan: "+game.CharacterName);
            player.Teleport(new Vector3(12,.12f,0));
            for(int i=0;i<100;i++) player.Simulate(Vector2.right,.02f);
            Check(player.transform.position.x<13.1f,"Colisión con límite: "+game.CharacterName);
            yield return new WaitForSeconds(.2f);
            Check(player.transform.position.y>-.1f && player.GetComponent<CharacterController>().isGrounded,"Colisión con suelo: "+game.CharacterName);
            for(int i=0;i<6;i++)
            {
                var crystal=game.crystals[i];
                player.Teleport(crystal.transform.position+new Vector3(0,.12f,0));
                yield return new WaitForSeconds(.18f);
                Check(game.Round.Score==i+1 && crystal.IsCollected && !crystal.gameObject.activeSelf,"Trigger recolecta un punto: "+game.CharacterName+" cristal "+i);
                Check(!crystal.TryCollect(player) && !game.Round.TryCollect(i) && game.Round.Score==i+1,"Recolección duplicada rechazada: "+i);
                Check(game.ui.score.text.Contains("RESTANTES   "+game.Round.Remaining),"Marcador actualizado: "+i);
                if(i==2) { ScreenCapture.CaptureScreenshot("Documentation/Evidence/game-"+index+".png"); yield return new WaitForSeconds(.1f); }
            }
            Check(game.Round.Complete && game.Round.Score==6 && game.Round.Remaining==0 && !game.Round.Playing && !player.CanMove && game.ui.results.activeSelf,"Finalización en seis puntos: "+game.CharacterName);
            ScreenCapture.CaptureScreenshot("Documentation/Evidence/results-"+index+".png"); yield return new WaitForSeconds(.2f);
            // Exercise serialized button OnClick events, not a separate implementation.
            var replay=game.ui.results.GetComponentsInChildren<UnityEngine.UI.Button>().First(b=>b.name=="Reiniciar"); replay.onClick.Invoke();
            yield return new WaitForSeconds(.15f);
            Check(game.Round.Playing && game.Round.Score==0 && game.crystals.All(c=>!c.IsCollected && c.gameObject.activeSelf),"Botón reiniciar restaura seis cristales: "+game.CharacterName);
            game.ui.hud.GetComponentsInChildren<UnityEngine.UI.Button>().First().onClick.Invoke();
            Check(game.InMenu && game.ui.menu.activeSelf,"Botón menú principal");
        }
        Check(errors.Count==0,"Sin errores de ejecución registrados");
        InputSystem.settings.editorInputBehaviorInPlayMode=previousInputBehavior;
        InputSystem.RemoveDevice(testKeyboard);
        Finish();
    }
    void Finish()
    {
        File.WriteAllText("Documentation/runtime-verification.txt",DateTime.Now+"\n"+string.Join("\n",results)+"\n\nErrores:\n"+string.Join("\n",errors));
        EditorApplication.isPlaying=false;
    }
}
