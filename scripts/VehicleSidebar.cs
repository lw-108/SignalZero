using Godot;

namespace SpaceExplore
{
    /// <summary>
    /// Sidebar for selecting Rovers & Drones when landed on a planet.
    /// Disabled in space. Press E to toggle, Up/Down arrows to highlight, Enter to ride.
    /// </summary>
    public partial class VehicleSidebar : PanelContainer
    {
        [Export] public ItemList? VehicleList { get; set; }

        public bool IsLanded { get; set; } = false;
        private int _selectedIndex = 0;

        private readonly (string name, string type)[] _vehicles =
        {
            ("Mars Rover", "mars_rover"),
            ("Colony Rover", "colony_rover"),
            ("Recon Drone", "drone")
        };

        [Signal]
        public delegate void VehicleSelectedEventHandler(string vehicleType);

        public override void _Ready()
        {
            Visible = false;
            if (VehicleList != null)
            {
                VehicleList.Clear();
                foreach (var (name, _) in _vehicles)
                {
                    VehicleList.AddItem(name);
                }
                VehicleList.Select(0);
            }
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            // Cannot open or use vehicle sidebar while in space
            if (!IsLanded) return;

            if (@event is InputEventKey key && key.Pressed && !key.Echo)
            {
                if (key.Keycode == Key.E)
                {
                    Visible = !Visible;
                    GetViewport().SetInputAsHandled();
                }
                else if (Visible)
                {
                    if (key.Keycode == Key.Up)
                    {
                        _selectedIndex = (_selectedIndex - 1 + _vehicles.Length) % _vehicles.Length;
                        VehicleList?.Select(_selectedIndex);
                        GetViewport().SetInputAsHandled();
                    }
                    else if (key.Keycode == Key.Down)
                    {
                        _selectedIndex = (_selectedIndex + 1) % _vehicles.Length;
                        VehicleList?.Select(_selectedIndex);
                        GetViewport().SetInputAsHandled();
                    }
                    else if (key.Keycode == Key.Enter || key.Keycode == Key.KpEnter)
                    {
                        Visible = false;
                        EmitSignal(SignalName.VehicleSelected, _vehicles[_selectedIndex].type);
                        GetViewport().SetInputAsHandled();
                    }
                }
            }
        }
    }
}
