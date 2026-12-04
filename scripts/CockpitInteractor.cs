using Godot;

namespace SpaceExplore
{
    /// <summary>
    /// Raycasts from the cockpit camera to detect and activate DiegeticInteractable controls.
    /// </summary>
    public partial class CockpitInteractor : RayCast3D
    {
        [Export] public Label? PromptLabel { get; set; }
        private DiegeticInteractable? _currentTarget;

        public override void _Ready()
        {
            TargetPosition = new Vector3(0, 0, -3.0f);
            CollideWithAreas = true;
            CollideWithBodies = false;
        }

        public override void _Process(double delta)
        {
            var collider = GetCollider() as DiegeticInteractable;

            if (collider != _currentTarget)
            {
                _currentTarget?.OnHoverExit();
                _currentTarget = collider;
                _currentTarget?.OnHoverEnter();

                if (PromptLabel != null)
                {
                    PromptLabel.Text = _currentTarget != null ? _currentTarget.PromptText : string.Empty;
                    PromptLabel.Visible = _currentTarget != null;
                }
            }
        }

        public override void _Input(InputEvent @event)
        {
            if (@event.IsActionPressed("interact") && _currentTarget != null)
            {
                _currentTarget.Interact();
            }
        }
    }
}
