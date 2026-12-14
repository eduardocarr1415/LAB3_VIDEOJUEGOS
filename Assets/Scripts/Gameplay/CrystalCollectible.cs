using UnityEngine;
namespace CrystalForest
{
    public sealed class CrystalCollectible : MonoBehaviour
    {
        public int crystalId;
        public LocalGame game;
        bool collected;
        public bool IsCollected => collected;
        void OnTriggerEnter(Collider other) { TryCollect(other.GetComponentInParent<PlayerMotor>()); }
        public bool TryCollect(PlayerMotor player)
        {
            if (collected || !game || player != game.ActivePlayer || !player.CanMove) return false;
            if (!game.Round.TryCollect(crystalId)) return false;
            collected = true;
            GetComponent<CrystalVisual>()?.CollectEffect();
            gameObject.SetActive(false);
            return true;
        }
        public void Restore() { collected = false; gameObject.SetActive(true); }
    }
}
