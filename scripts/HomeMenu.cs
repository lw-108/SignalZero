using Godot;

namespace SpaceExplore
{
    /// <summary>
    /// Home Menu allowing the player to choose their starship before launching into space.
    /// </summary>
    public partial class HomeMenu : Control
    {
        [Export] public OptionButton? ShipSelector { get; set; }
        [Export] public Label? ShipInfoLabel { get; set; }

        private readonly (string name, string path)[] _ships =
        {
            ("Magpie Scout (Low-Poly)", "res://scenes/assets/models/ships/low-poly_spaceship.glb"),
            ("Valkyrie Interceptor", "res://scenes/assets/models/ships/fighter_jet.glb"),
            ("HeroN Heavy Cruiser", "res://scenes/assets/models/ships/HeroN Spaceship.fbx")
        };

        public override void _Ready()
        {
            if (ShipSelector != null)
            {
                ShipSelector.Clear();
                foreach (var (name, _) in _ships)
                {
                    ShipSelector.AddItem(name);
                }
                ShipSelector.ItemSelected += OnShipSelected;
                OnShipSelected(0);
            }
        }

        private void OnShipSelected(long index)
        {
            if (index < 0 || index >= _ships.Length) return;
            GameSession.SelectedShipPath = _ships[index].path;
            if (ShipInfoLabel != null)
            {
                ShipInfoLabel.Text = $"Selected: {_ships[index].name}";
            }
        }

        public void OnLaunchPressed()
        {
            GetTree().ChangeSceneToFile("res://scenes/Main.tscn");
        }
    }
}
