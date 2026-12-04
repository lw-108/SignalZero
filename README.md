<div align="center">

```text
███████╗██╗ ██████╗ ███╗   ██╗ █████╗ ██╗         ██╗ ██╗     ███████╗███████╗██████╗  ██████╗ 
██╔════╝██║██╔════╝ ████╗  ██║██╔══██╗██║        ██╔╝██╔╝     ╚══███╔╝██╔════╝██╔══██╗██╔═══██╗
███████╗██║██║  ███╗██╔██╗ ██║███████║██║       ██╔╝██╔╝        ███╔╝ █████╗  ██████╔╝██║   ██║
╚════██║██║██║   ██║██║╚██╗██║██╔══██║██║      ██╔╝██╔╝        ███╔╝  ██╔══╝  ██╔══██╗██║   ██║
███████║██║╚██████╔╝██║ ╚████║██║  ██║███████╗██╔╝██╔╝        ███████╗███████╗██║  ██║╚██████╔╝
╚══════╝╚═╝ ╚═════╝ ╚═╝  ╚═══╝╚═╝  ╚═╝╚══════╝╚═╝ ╚═╝         ╚══════╝╚══════╝╚═╝  ╚═╝ ╚═════╝ 
                                                                                               
          [ DEEP-SPACE SALVAGE  •  INTERSTELLAR EXPLORATION  •  GODOT 4 C# ]
```

</div>

![SIGNAL // ZERO](https://res.cloudinary.com/dma4ltfxa/image/upload/v1796382092/background_d3py3w.png)

### Live Telemetry Replay: `WARP -> ORBIT -> LANDING -> EXTRACTION`
```text
[FRAME 01 // LIGHT-SPEED WARP]
   .  *    .   *       .   *    .       *    .     *   .
     \   \   \   \   ======>  [MAGPIE]  ======>  *   .
   .   *    \   \   \     .       *    .     *     .

[FRAME 02 // APPROACHING EXOPLANET & PULSAR]
          *     .        (  O  )  <-- Acheron-IV
    \  |  /           .     *        [PRESS L TO LAND]
   (*)   <-- Pulsar
    /  |  \     .     *       .      *

[FRAME 03 // SURFACE EXTRACTION (ROVER + SIGNAL)]
      \  |  /      [SIG: 42%  |  BAT: 78%  |  CORE: LOCKED]
   ___/_____\___       ~ ~ ~ ~ ~ ~ ~ ~ ~ ~
  /  [ROVER]    \     ( ( ( BEACON ) ) )   <-- *BEEP... BEEP...*
 _\__(O)___(O)___\____/___________________\_____________________
```

## Overview
**SIGNAL // ZERO** is a 3D open-world interstellar space exploration and planetary extraction game built with **Godot 4 (.NET / C#)**.  
Pilot your chosen starship across a procedural galaxy, warp at light speed past exotic celestial bodies, land on uncharted exoplanets, and deploy rovers and drones to recover lost black-box cores.



## Storyline
You are a lone Deep-Space Recovery Specialist aboard a battered salvage vessel. A century ago, a corporate terraforming and research expedition—**Project Helios**—went dark across a cluster of unstable exoplanets. Your employer doesn't care about the crew; they want the black-box cores, exotic samples, and telemetry logs before the system's dying star triggers a radiation sweep.

As you tune into faint distress beacons and explore the surface, the logs don't match the company's story. Project Helios didn't fail from an accident—they found something beneath the crust, and the "automated distress signals" you're hunting are actually warnings.



## Game Elements
- **Ship Selection Home Menu:** Choose between multiple 3D starships (`low-poly_spaceship.glb`, `fighter_jet.glb`, `HeroN Spaceship.fbx`) before launching.
- **Interstellar Space Travel & Light-Speed Warp:** Fly in **3rd-Person Chase** or **Cockpit View** with dynamic FOV warp stretching.
- **Celestial Objects:**
  - **Star Types:** Red Giant, White Dwarf, Blue Hypergiant, and Ultra Giant.
  - **Exotic Phenomena:** Rotating **Pulsar** with twin energy beams, **Black Hole** with accretion disk and gravitational pull, **Asteroid Fields**, **Comets**, and **Fireballs**.
  - **Landable Exoplanets:** `Acheron-IV`, `Vesper-Prime`, and `Kalypso-Void`.
- **3D Planetary Exploration:** Each exoplanet generates 3D mountains, asteroid craters, scattered rocks, and unique atmospheric fog.
- **First-Person & Vehicle Extraction:** Explore on foot in first-person, or open the vehicle sidebar (`E`) once landed to ride the **Mars Rover**, **Colony Rover**, or **Recon Drone**.
- **Diegetic CRT Signal-Loss Shader:** Video feeds degrade with scanlines, horizontal jitter, chromatic aberration, and static noise as signal strength drops.



## Godot 4 + C# Implementation
### Core & Session
- [`scenes/HomeMenu.tscn`](scenes/HomeMenu.tscn) / [`scripts/HomeMenu.cs`](scripts/HomeMenu.cs) — Startup menu for selecting your starship
- [`scripts/GameSession.cs`](scripts/GameSession.cs) — Stores selected ship and current planet across scenes
- [`scripts/GameManager.cs`](scripts/GameManager.cs) — Coordinates mission phases (`OrbitScan` → `SurfaceDeployed` → `Extracting` → `MissionComplete`)

### Space Flight & Universe
- [`scripts/SpaceshipController.cs`](scripts/SpaceshipController.cs) — 3D space flight, Light-Speed Warp (`Shift`), camera toggle, and planet landing (`L`)
- [`scripts/UniverseGenerator.cs`](scripts/UniverseGenerator.cs) — Procedural starfield, stars, pulsar, black hole, exoplanets, asteroids, comets, and fireballs

### Planetary Exploration & Vehicles
- [`scripts/PlanetSurfaceGenerator.cs`](scripts/PlanetSurfaceGenerator.cs) — Procedural 3D planetary terrain, craters, rocks, and atmospheric fog
- [`scripts/PlayerFPS.cs`](scripts/PlayerFPS.cs) — First-person on-foot planetary movement
- [`scripts/VehicleSidebar.cs`](scripts/VehicleSidebar.cs) — Landed-only vehicle selector (`E`, `Up`/`Down`, `Enter`)
- [`scripts/RoverController.cs`](scripts/RoverController.cs) / [`scripts/DroneController.cs`](scripts/DroneController.cs) — 3D planetary Rover and aerial Drone controllers with battery drain

### Cameras, Signals & Shaders
- [`scripts/CameraManager.cs`](scripts/CameraManager.cs) / [`scripts/SignalHunter.cs`](scripts/SignalHunter.cs) — Camera feed switching and distance/frequency signal strength
- [`scripts/MissionHUD.cs`](scripts/MissionHUD.cs) — Telemetry HUD, mission phases, and CRT shader updates
- [`shaders/signal_crt.gdshader`](shaders/signal_crt.gdshader) — CRT scanlines, RGB split, and static interference shader



## Controls & How to Run

### How to Run
1. Open the project in **Godot 4 (.NET)**.
2. Click **Build** (top-right) to compile the C# solution (`SpaceExplore.csproj`).
3. Press **F5** to launch `scenes/HomeMenu.tscn`, select your ship, and click **LAUNCH INTO SPACE**.

### Controls
- **Space Flight:**
  - `W / S` or `Up / Down Arrow` — Thrust Forward / Reverse
  - `A / D` or `Left / Right Arrow` — Turn Left / Right
  - `Q / E` — Pitch Up / Down
  - `Shift` — **Light-Speed Warp**
  - `Tab` — Toggle **3rd-Person** / **Cockpit View**
  - `L` (near an exoplanet) — **Land on Planet**
- **On Planet (First-Person):**
  - `Up Arrow` — Walk Forward
  - `Shift + Up Arrow` — Sprint
  - `Left / Right Arrow` — Turn
  - `E` — Open **Vehicle Sidebar** (`Up / Down Arrow` to highlight, `Enter` to ride Rover/Drone)
- **Rover / Drone:**
  - `W A S D` or `Arrow Keys` — Drive / Fly
  - `1 / 2 / 3` — Switch Camera Feeds
  - `P` / `Space` — Ping Signal
