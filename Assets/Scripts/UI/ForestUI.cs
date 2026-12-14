using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace CrystalForest
{
    public sealed class ForestUI : MonoBehaviour
    {
        public LocalGame game;
        public GameObject menu, hud, results;
        public TMP_Text selection, score, character, status, resultDetails;
        public Image arissaCard, skeletonCard;
        public RawImage preview;
        public Texture[] portraits;
        public void RefreshSelection()
        {
            selection.text = "GUARDIÁN SELECCIONADO  /  " + game.CharacterName;
            arissaCard.color = game.Selection == 0 ? new Color(.12f,.4f,.32f,.98f) : new Color(.06f,.13f,.15f,.96f);
            skeletonCard.color = game.Selection == 1 ? new Color(.12f,.4f,.32f,.98f) : new Color(.06f,.13f,.15f,.96f);
            if (preview && portraits.Length > game.Selection) preview.texture = portraits[game.Selection];
        }
        public void Render()
        {
            menu.SetActive(game.InMenu);
            hud.SetActive(!game.InMenu && !game.Round.Complete);
            results.SetActive(!game.InMenu && game.Round.Complete);
            RefreshSelection();
            character.text = "GUARDIÁN  /  " + game.CharacterName;
            score.text = $"PUNTAJE   {game.Round.Score} / 6     •     RECOLECTADOS   {game.Round.Score}     •     RESTANTES   {game.Round.Remaining}";
            status.text = game.Round.Playing ? "EN CURSO  ·  Encuentra los seis cristales" : "PARTIDA COMPLETADA";
            resultDetails.text = $"{game.CharacterName}\n\nPuntaje obtenido: {game.Round.Score} / 6\nCristales recolectados: {game.Round.Score} / 6";
        }
    }
}
