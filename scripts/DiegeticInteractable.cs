using Godot;

namespace SpaceExplore
{
    /// <summary>
    /// Base class for clickable 3D cockpit controls (switches, dials, monitors).
    /// </summary>
    public partial class DiegeticInteractable : Area3D
    {
        [Signal]
        public delegate void ActivatedEventHandler();

        [Export] public string PromptText { get; set; } = "Interact";
        [Export] public AudioStreamPlayer3D? ClickSound { get; set; }

        public virtual void OnHoverEnter()
        {
        }

        public virtual void OnHoverExit()
        {
        }

        public virtual void Interact()
        {
            ClickSound?.Play();
            EmitSignal(SignalName.Activated);
        }
    }
}
