using UnityEngine;
namespace CrystalForest
{
    public sealed class PlayerAnimation : MonoBehaviour
    {
        public Animator animator;
        PlayerMotor motor;
        static readonly int Walking = Animator.StringToHash("Caminando");
        void Awake() { motor = GetComponent<PlayerMotor>(); if (animator) animator.applyRootMotion = false; }
        void LateUpdate() { if (animator) animator.SetBool(Walking, motor.IsWalking); }
    }
}
