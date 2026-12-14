using UnityEngine;
using UnityEngine.InputSystem;

namespace CrystalForest
{
    public sealed class LocalGame : MonoBehaviour
    {
        public PlayerMotor[] players;
        public Transform[] spawnPoints;
        public CrystalCollectible[] crystals;
        public ForestUI ui;
        public RoundState Round { get; } = new RoundState();
        public int Selection { get; private set; }
        public PlayerMotor ActivePlayer => players[Selection];
        public string CharacterName => Selection == 0 ? "Arissa" : "SkeletonZombie";
        public bool InMenu { get; private set; }
        public float Elapsed { get; private set; }
        void Awake() { Round.Changed += Refresh; }
        void Start() { ShowMenu(); }
        void OnDestroy() { Round.Changed -= Refresh; }
        void Update()
        {
            if (Round.Playing) Elapsed += Time.deltaTime;
            if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ShowMenu();
        }
        public void SelectArissa() { Select(0); }
        public void SelectSkeleton() { Select(1); }
        public void Select(int index)
        {
            if (!InMenu) return;
            Selection = Mathf.Clamp(index, 0, players.Length - 1);
            ui.RefreshSelection();
        }
        public void Play()
        {
            InMenu = false; Elapsed = 0;
            for (int i = 0; i < players.Length; i++)
            {
                bool active = i == Selection;
                players[i].gameObject.SetActive(active);
                players[i].CanMove = active;
                players[i].GetComponent<LocalPlayerInput>().AcceptInput = active;
                if (active) players[i].Teleport(spawnPoints[i].position);
            }
            foreach (var crystal in crystals) crystal.Restore();
            Round.Begin();
        }
        public void ShowMenu()
        {
            InMenu = true; Round.Stop();
            foreach (var p in players) { p.CanMove = false; p.GetComponent<LocalPlayerInput>().AcceptInput = false; p.gameObject.SetActive(false); }
            ui.Render();
        }
        void Refresh()
        {
            if (Round.Complete) foreach (var p in players) { p.CanMove = false; p.GetComponent<LocalPlayerInput>().AcceptInput = false; }
            if (ui) ui.Render();
        }
        public void Quit()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
