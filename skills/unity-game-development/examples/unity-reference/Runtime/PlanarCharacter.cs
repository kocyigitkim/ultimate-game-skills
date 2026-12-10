using UnityEngine;

namespace AGDL.Reference
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlanarCharacter : MonoBehaviour
    {
        [SerializeField, Min(0)] float speed = 5;
        [SerializeField, Min(0)] float acceleration = 25;
        [SerializeField, Min(0.01f)] float gravity = 20;
        [SerializeField, Min(0)] float jumpHeight = 1.5f;
        CharacterController controller;
        Vector3 planar;
        float vertical;
        void Awake() => controller = GetComponent<CharacterController>();

        // Call once per simulation step from the real input adapter. World-space X/Z input.
        // A single jumpPressed event is consumed by the caller; this is a minimal grounded motor.
        public CollisionFlags Tick(Vector2 input, bool jumpPressed, float dt)
        {
            if (!(dt > 0) || float.IsInfinity(dt)) return CollisionFlags.None;
            var wish = Vector2.ClampMagnitude(input, 1);
            planar = Vector3.MoveTowards(planar, new Vector3(wish.x, 0, wish.y) * speed, acceleration * dt);
            if (controller.isGrounded && vertical <= 0)
                vertical = jumpPressed ? GameRules.JumpSpeed(jumpHeight, gravity) : -0.5f;
            vertical -= gravity * dt;
            var flags = controller.Move((planar + Vector3.up * vertical) * dt);
            if ((flags & CollisionFlags.Above) != 0 && vertical > 0) vertical = 0;
            if ((flags & CollisionFlags.Below) != 0 && vertical < 0) vertical = -0.5f;
            return flags;
        }
    }
}
