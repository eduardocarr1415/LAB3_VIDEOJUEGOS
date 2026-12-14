using UnityEngine;

namespace CrystalForest
{
    [RequireComponent(typeof(CharacterController), typeof(LocalPlayerInput))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        public float speed = 4f;
        public float turnSpeed = 14f;
        public bool CanMove { get; set; }
        public bool IsWalking { get; private set; }
        CharacterController controller;
        LocalPlayerInput input;
        float verticalSpeed;
        void Awake() { controller = GetComponent<CharacterController>(); input = GetComponent<LocalPlayerInput>(); }
        void Update() { Simulate(CanMove ? input.Direction : Vector2.zero, Time.deltaTime); }
        // Pure movement entry point: a future authority adapter can supply validated input here.
        public void Simulate(Vector2 direction, float dt)
        {
            if (!controller.enabled) return;
            Vector3 move = new Vector3(direction.x, 0, direction.y);
            IsWalking = CanMove && move.sqrMagnitude > 0.001f;
            if (!CanMove) move = Vector3.zero;
            if (move.sqrMagnitude > 0.001f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 1f - Mathf.Exp(-turnSpeed * dt));
            verticalSpeed = controller.isGrounded && verticalSpeed < 0 ? -2 : Mathf.Max(verticalSpeed - 22f * dt, -30f);
            controller.Move((move * speed + Vector3.up * verticalSpeed) * dt);
        }
        public void Teleport(Vector3 position)
        {
            controller.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.identity);
            verticalSpeed = 0;
            controller.enabled = true;
        }
    }
}
