using Godot;

namespace SpaceExplore
{
    /// <summary>
    /// First-person on-foot planetary explorer:
    /// Walk with Up Arrow only, Sprint with Shift + Up Arrow.
    /// </summary>
    public partial class PlayerFPS : CharacterBody3D
    {
        [Export] public float WalkSpeed { get; set; } = 7.0f;
        [Export] public float SprintSpeed { get; set; } = 14.0f;
        [Export] public float TurnSpeed { get; set; } = 2.0f;
        [Export] public float Gravity { get; set; } = 9.8f;
        [Export] public Camera3D? FpsCamera { get; set; }

        public bool IsActive { get; set; } = false;

        public override void _PhysicsProcess(double delta)
        {
            if (!IsActive) return;

            float dt = (float)delta;
            Vector3 velocity = Velocity;

            if (!IsOnFloor())
                velocity.Y -= Gravity * dt;

            // Walk with Up Arrow only; Sprint with Shift + Up Arrow
            bool walking = Input.IsKeyPressed(Key.Up);
            bool sprinting = walking && Input.IsKeyPressed(Key.Shift);
            float speed = sprinting ? SprintSpeed : (walking ? WalkSpeed : 0.0f);

            float turn = (Input.IsKeyPressed(Key.Left) ? 1.0f : 0.0f) - (Input.IsKeyPressed(Key.Right) ? 1.0f : 0.0f);
            RotateY(turn * TurnSpeed * dt);

            Vector3 forward = -Transform.Basis.Z;
            velocity.X = forward.X * speed;
            velocity.Z = forward.Z * speed;

            Velocity = velocity;
            MoveAndSlide();
        }
    }
}
