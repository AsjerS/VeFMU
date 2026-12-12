<div align="center">
  <img src="assets/logo.svg" alt="VeFMU Logo" width="112" height="112" />

  ## VeFMU - Versatile Fan Management Utility

  [![Release](https://img.shields.io/github/v/release/AsjerS/VeFMU?style=flat-square)](https://github.com/AsjerS/VeFMU/releases)
  [![License](https://img.shields.io/github/license/AsjerS/VeFMU?style=flat-square)](LICENSE)
  [![Platform](https://img.shields.io/badge/platform-Windows%2011-0078D4?style=flat-square)](https://github.com/AsjerS/VeFMU/releases)
  [![Runtime](https://img.shields.io/badge/runtime-.NET%2011.0-512BD4?style=flat-square)](https://dotnet.microsoft.com/download/dotnet/11.0)
</div>

## Installation

Download a release from [**here**](https://github.com/AsjerS/VeFMU/releases/latest) and install it.

The program requires [.NET Desktop Runtime 11](https://dotnet.microsoft.com/download/dotnet/11.0) to run.

## Screenshots

| Tray icon menu | Quick switch menu |
| --- | --- |
| <img src="assets/screenshot-tray.webp" alt="Screenshot of the tray icon menu" /> | <img src="assets/screenshot-quick.webp" alt="Screenshot of the quick switch menu" /> |

## Features

- Can manage your fans using LibreHardwareMonitorLib.
- Built-in support for hotkeys.
- High performance: only uses 12\~40 MB RAM (lower when idle for a long time), using \~0.0% CPU.
  - Optimised: only calculates/polls what it needs to, only as often as you tell it to in the config.
  - Fast WinForms UI: left-click to switch profiles, middle-click to reload, right-click for the menu.
- Versatile: uses a simple TOML configuration to try to give you as much control as possible.
  - If some control is missing, open an issue and I'll attempt to add it.
- It does not ...
  - ... connect to the internet.
  - ... perform unnecessary disk writes.
  - ... overwrite any fan speeds by default.
  - ... prompt for auto updates.
  - ... have much of a GUI.
- Has a portable mode.

## Configuration

### `config.toml`

```toml
ConfigVersion_DoNotModify = 1
# how often it should poll your hardware for fan speed updates
PollIntervalMs = 3000
# what profile it should apply at startup
StartupProfile = "default"
```

### `profiles/default.toml`

```toml
# the block below auto-generates for reference with SensorInput

# --- Available Sensors ---
# Nuvoton NCT6686D (CPU) -> "/lpc/nct6686d/0/temperature/0"
# Nuvoton NCT6686D (System) -> "/lpc/nct6686d/0/temperature/1"
# Nuvoton NCT6686D (VRM MOS) -> "/lpc/nct6686d/0/temperature/2"
# Nuvoton NCT6686D (PCH) -> "/lpc/nct6686d/0/temperature/3"
# Nuvoton NCT6686D (CPU Socket) -> "/lpc/nct6686d/0/temperature/4"
# Nuvoton NCT6686D (PCIe x1) -> "/lpc/nct6686d/0/temperature/5"
# Nuvoton NCT6686D (M2 #1) -> "/lpc/nct6686d/0/temperature/6"
# AMD Ryzen 5 8400F (Core (Tctl/Tdie)) -> "/amdcpu/0/temperature/2"
# NVIDIA GeForce RTX 2080 (GPU Core) -> "/gpu-nvidia/0/temperature/0"
# NVIDIA GeForce RTX 2080 (GPU Hot Spot) -> "/gpu-nvidia/0/temperature/2"
# NVIDIA GeForce RTX 2080 (GPU Memory Junction) -> "/gpu-nvidia/0/temperature/3"
# -------------------------

# optional hotkey to switch to this profile
[Hotkey]
# uses https://learn.microsoft.com/dotnet/api/system.windows.forms.keys
Key = "F1"
Ctrl = true
Alt = true
Shift = false
Win = false
# the final hotkey results in: Ctrl+Alt+F1

# Nuvoton NCT6686D - CPU Fan
[Fans."/lpc/nct6686d/0/control/0/control"]
# sensor to use for the SpeedCurve
SensorInput = "/lpc/nct6686d/0/temperature/0"
# controls whether the curve should be stepped (default, recommended) or linear
IsLinear = false
# offset temperature between when a fan should change speed and when it actually changes speed
# useful to prevent a fan from rapidly switching between two speeds
HysteresisTemperature = 3.0
# the speed curve to apply to the fan
# in the format [Temperature (Celsius), Speed (%)]
SpeedCurve = [
  [0, 0], # at 0°C, apply 0% speed
  [50, 30], # at 50°C, apply 30% speed
  [70, 50], # at 70°C, apply 50% speed
  [85, 100] # at 85°C, apply 100% speed
]

# Nuvoton NCT6686D - Pump Fan
[Fans."/lpc/nct6686d/0/control/1/control"]
SensorInput = "/lpc/nct6686d/0/temperature/0"
IsLinear = false
HysteresisTemperature = 3.0
SpeedCurve = [
  [0, 50] # flat curve: always be at 50% speed
]

# Nuvoton NCT6686D - System Fan #1
[Fans."/lpc/nct6686d/0/control/2/control"]
SensorInput = "/lpc/nct6686d/0/temperature/0"
IsLinear = false
HysteresisTemperature = 3.0
SpeedCurve = [[0, 50]] # can also format on one line

# Nuvoton NCT6686D - System Fan #2
[Fans."/lpc/nct6686d/0/control/3/control"]
SensorInput = "/lpc/nct6686d/0/temperature/0"
IsLinear = false
HysteresisTemperature = 3.0
SpeedCurve = [] # empty SpeedCurve (default): don't do anything to this fan
# you may also remove an entire block like this if you don't need it

# ...

# NVIDIA GeForce RTX 2080 - GPU Fan
[Fans."/gpu-nvidia/0/control/1/control"]
SensorInput = "/gpu-nvidia/0/temperature/0" # tries to take the sensor associated to the fan
IsLinear = false
HysteresisTemperature = 3.0
SpeedCurve = [
  [0, 31.415], # you can be very precise with the control
  [65.536, 16] # and even make the curve go down
]
```
