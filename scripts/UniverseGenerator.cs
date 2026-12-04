using Godot;
using System.Collections.Generic;

namespace SpaceExplore
{
    /// <summary>
    /// Procedurally generates an open-world interstellar sector:
    /// Starfield, Red Giants, Dwarfs, Hypergiants, Ultra Giants, Pulsars,
    /// Black Holes, Landable Exoplanets, Asteroids, Comets, and Fireballs.
    /// </summary>
    public partial class UniverseGenerator : Node3D
    {
        [Export] public SpaceshipController? PlayerShip { get; set; }
        [Export] public int StarCount { get; set; } = 1500;
        [Export] public int AsteroidCount { get; set; } = 120;

        private readonly List<Node3D> _pulsars = new();
        private readonly List<(Node3D node, float pullRadius, float pullStrength)> _blackHoles = new();
        private readonly List<(Node3D node, Vector3 velocity)> _cometsAndFireballs = new();

        public override void _Ready()
        {
            GenerateStarfield();
            SpawnStar("Red Giant (Betelgeuse-IX)", new Vector3(180, 30, -250), 28f, new Color(1.0f, 0.25f, 0.08f), 2.5f);
            SpawnStar("White Dwarf (Sirius-B)", new Vector3(-160, -20, -180), 4.5f, new Color(0.8f, 0.92f, 1.0f), 4.5f);
            SpawnStar("Blue Hypergiant (Rigel-Prime)", new Vector3(0, 80, -600), 48f, new Color(0.35f, 0.65f, 1.0f), 3.0f);
            SpawnStar("Ultra Giant (VY-Cygni)", new Vector3(-420, 40, -520), 70f, new Color(1.0f, 0.45f, 0.1f), 2.2f);

            SpawnPulsar(new Vector3(260, -40, -120));
            SpawnBlackHole(new Vector3(-250, 10, -350), 22f, 110f);

            SpawnExoplanet("Acheron-IV", new Vector3(45, 0, -90), 12f, new Color(0.55f, 0.35f, 0.25f));
            SpawnExoplanet("Vesper-Prime", new Vector3(-95, 15, -140), 15f, new Color(0.25f, 0.55f, 0.75f));
            SpawnExoplanet("Kalypso-Void", new Vector3(130, -15, -310), 18f, new Color(0.35f, 0.2f, 0.5f));

            GenerateAsteroids();
            SpawnCometsAndFireballs();
        }

        public override void _Process(double delta)
        {
            float dt = (float)delta;

            foreach (var pulsar in _pulsars)
            {
                pulsar.RotateY(dt * 8.0f);
            }

            foreach (var (comet, vel) in _cometsAndFireballs)
            {
                comet.GlobalPosition += vel * dt;
                if (comet.GlobalPosition.Length() > 900f)
                {
                    comet.GlobalPosition = -comet.GlobalPosition * 0.8f;
                }
            }

            if (PlayerShip != null && PlayerShip.IsInSpace)
            {
                foreach (var (bh, radius, strength) in _blackHoles)
                {
                    Vector3 toBh = bh.GlobalPosition - PlayerShip.GlobalPosition;
                    float dist = toBh.Length();
                    if (dist < radius && dist > 5f)
                    {
                        PlayerShip.Velocity += toBh.Normalized() * (strength / dist) * dt;
                    }
                }
            }
        }

        private void GenerateStarfield()
        {
            var mm = new MultiMesh
            {
                TransformFormat = MultiMesh.TransformFormatEnum.Transform3D,
                InstanceCount = StarCount,
                Mesh = new SphereMesh { Radius = 0.6f, Height = 1.2f }
            };

            var rng = new RandomNumberGenerator();
            rng.Randomize();

            for (int i = 0; i < StarCount; i++)
            {
                Vector3 dir = new Vector3(rng.RandfRange(-1, 1), rng.RandfRange(-1, 1), rng.RandfRange(-1, 1)).Normalized();
                float dist = rng.RandfRange(450f, 1200f);
                mm.SetInstanceTransform(i, new Transform3D(Basis.Identity, dir * dist));
            }

            var mat = new StandardMaterial3D
            {
                ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                AlbedoColor = new Color(0.95f, 0.97f, 1.0f)
            };

            var mmi = new MultiMeshInstance3D { Multimesh = mm, MaterialOverride = mat };
            AddChild(mmi);
        }

        private void SpawnStar(string starName, Vector3 pos, float radius, Color color, float emissionEnergy)
        {
            var mesh = new MeshInstance3D
            {
                Name = starName,
                Position = pos,
                Mesh = new SphereMesh { Radius = radius, Height = radius * 2f },
                MaterialOverride = new StandardMaterial3D
                {
                    AlbedoColor = color,
                    EmissionEnabled = true,
                    Emission = color,
                    EmissionEnergyMultiplier = emissionEnergy
                }
            };
            AddChild(mesh);
        }

        private void SpawnPulsar(Vector3 pos)
        {
            var pulsar = new Node3D { Name = "Pulsar", Position = pos };
            var core = new MeshInstance3D
            {
                Mesh = new SphereMesh { Radius = 4.0f, Height = 8.0f },
                MaterialOverride = new StandardMaterial3D
                {
                    EmissionEnabled = true,
                    Emission = new Color(0.4f, 0.95f, 1.0f),
                    EmissionEnergyMultiplier = 6.0f
                }
            };
            pulsar.AddChild(core);

            var beamMat = new StandardMaterial3D
            {
                EmissionEnabled = true,
                Emission = new Color(0.5f, 0.95f, 1.0f),
                EmissionEnergyMultiplier = 4.0f
            };
            var beam = new MeshInstance3D
            {
                Mesh = new CylinderMesh { TopRadius = 0.4f, BottomRadius = 2.5f, Height = 90f },
                MaterialOverride = beamMat,
                RotationDegrees = new Vector3(0, 0, 90)
            };
            pulsar.AddChild(beam);

            AddChild(pulsar);
            _pulsars.Add(pulsar);
        }

        private void SpawnBlackHole(Vector3 pos, float radius, float pullRadius)
        {
            var bh = new Node3D { Name = "BlackHole", Position = pos };

            var horizon = new MeshInstance3D
            {
                Mesh = new SphereMesh { Radius = radius, Height = radius * 2f },
                MaterialOverride = new StandardMaterial3D
                {
                    ShadingMode = BaseMaterial3D.ShadingModeEnum.Unshaded,
                    AlbedoColor = Colors.Black
                }
            };
            bh.AddChild(horizon);

            var disk = new MeshInstance3D
            {
                Mesh = new TorusMesh { InnerRadius = radius * 1.25f, OuterRadius = radius * 2.4f },
                MaterialOverride = new StandardMaterial3D
                {
                    EmissionEnabled = true,
                    Emission = new Color(1.0f, 0.55f, 0.15f),
                    EmissionEnergyMultiplier = 3.5f
                },
                RotationDegrees = new Vector3(15, 0, 10)
            };
            bh.AddChild(disk);

            AddChild(bh);
            _blackHoles.Add((bh, pullRadius, 3500f));
        }

        private void SpawnExoplanet(string planetName, Vector3 pos, float radius, Color color)
        {
            var planet = new Node3D { Name = planetName, Position = pos };

            var mesh = new MeshInstance3D
            {
                Mesh = new SphereMesh { Radius = radius, Height = radius * 2f },
                MaterialOverride = new StandardMaterial3D { AlbedoColor = color, Roughness = 0.85f }
            };
            planet.AddChild(mesh);

            var area = new Area3D();
            area.AddChild(new CollisionShape3D { Shape = new SphereShape3D { Radius = radius + 12f } });
            area.BodyEntered += (body) =>
            {
                if (body == PlayerShip && PlayerShip != null)
                    PlayerShip.NearbyPlanetName = planetName;
            };
            area.BodyExited += (body) =>
            {
                if (body == PlayerShip && PlayerShip != null && PlayerShip.NearbyPlanetName == planetName)
                    PlayerShip.NearbyPlanetName = null;
            };
            planet.AddChild(area);
            AddChild(planet);
        }

        private void GenerateAsteroids()
        {
            var rng = new RandomNumberGenerator();
            rng.Randomize();
            var mat = new StandardMaterial3D { AlbedoColor = new Color(0.35f, 0.32f, 0.3f), Roughness = 0.95f };

            for (int i = 0; i < AsteroidCount; i++)
            {
                float r = rng.RandfRange(0.8f, 3.5f);
                var ast = new MeshInstance3D
                {
                    Position = new Vector3(rng.RandfRange(-280, 280), rng.RandfRange(-60, 60), rng.RandfRange(-400, 100)),
                    Mesh = new SphereMesh { Radius = r, Height = r * 1.6f, RadialSegments = 6, Rings = 4 },
                    MaterialOverride = mat
                };
                AddChild(ast);
            }
        }

        private void SpawnCometsAndFireballs()
        {
            var rng = new RandomNumberGenerator();
            rng.Randomize();

            for (int i = 0; i < 12; i++)
            {
                bool isFireball = i % 2 == 0;
                Color c = isFireball ? new Color(1.0f, 0.35f, 0.05f) : new Color(0.45f, 0.85f, 1.0f);
                var obj = new MeshInstance3D
                {
                    Position = new Vector3(rng.RandfRange(-250, 250), rng.RandfRange(-50, 50), rng.RandfRange(-350, 50)),
                    Mesh = new SphereMesh { Radius = isFireball ? 1.5f : 2.0f, Height = 3.0f },
                    MaterialOverride = new StandardMaterial3D
                    {
                        EmissionEnabled = true,
                        Emission = c,
                        EmissionEnergyMultiplier = 4.0f
                    }
                };
                AddChild(obj);
                Vector3 vel = new Vector3(rng.RandfRange(-25, 25), rng.RandfRange(-5, 5), rng.RandfRange(15, 45));
                _cometsAndFireballs.Add((obj, vel));
            }
        }
    }
}
