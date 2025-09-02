# Meadow Servo + Rotary Encoder Demo

A tiny Meadow project to have fun with coding and electronics with a young kid.  
Turn a rotary knob to move a small SG90 servo; press the knob’s button to snap the servo, and enjoy a colorful pulsing onboard LED.

This is intentionally simple and playful.

---

## What it does

- Rotating the encoder:
  - Clockwise: increases the servo angle
  - Counterclockwise: decreases the servo angle
  - Angle is clamped to the servo’s safe range
- Pressing the encoder button:
  - On press: moves servo to -90°
  - On release: moves servo to +90°
- The onboard RGB LED gently pulses through colors

Target device: Meadow F7 Feather V2  
Project: `Meadow.Servo` (C# / .NET Standard 2.1)

---

## Parts you’ll need

- 1x Meadow F7 Feather V2
- 1x SG90 (or similar) micro servo
- 1x Rotary encoder with push button (common “KY-040” type or similar)
- Jumper wires
- Optional: external 5V supply for the servo (recommended if the servo stalls or browns out USB power)

---

## Wiring

Servo (SG90):
- Brown/Black (GND) → GND on Meadow or external PSU GND
- Red (V+) → 5V (VUSB) or external 5V
- Orange/Yellow (Signal) → D02 (PWM) on Meadow

Rotary Encoder with Button:
- A → D07
- B → D08
- Button (SW) → D06
- GND → GND on Meadow
- VCC (if present on module’s PCB, e.g., KY-040) → 3V3 on Meadow

Important:
- If you power the servo from an external 5V supply, connect the grounds together (external GND to Meadow GND).
- Secure the servo horn—little hands love to explore!

Pin mapping (as used in code):
- Servo PWM: D02 @ 50 Hz
- Encoder A/B: D07 / D08
- Encoder Button: D06

---

## Getting started

Prerequisites:
- .NET SDK (6 or newer is fine)
- Meadow Tooling and drivers installed
- IDE: Visual Studio, VS Code, or JetBrains Rider

Build and deploy (typical flow):
1. Connect the Meadow F7 Feather V2 via USB.
2. Open `Meadow.sln`.
3. Restore/build the solution.
4. Deploy to your Meadow using your IDE’s Meadow extension/tooling, or the Meadow CLI.
5. Open a serial/USB console to view logs (you’ll see “Initialize…” and rotary/angle logs).

Tip: If using a CLI, follow the official Meadow docs for your installed version for the exact deploy/debug commands.

---

## Playing and learning (kid-friendly ideas)

- Turn the knob slowly and watch the servo follow the angle—count aloud together.
- Press and release the knob—see how it snaps to set positions.
- Change the code to:
  - Move larger/smaller steps per tick (e.g., +5° instead of +1°).
  - Change the “button press” angles to something silly.
  - Slow down or speed up the LED pulsing.

Look for these parts in the code (`Meadow.Servo/MeadowApp.cs`):
- Servo setup at pin D02 with 50 Hz PWM
- RotaryEncoderWithButton on D07/D08/D06
- Onboard LED pulsing in `CycleColors`

---

## Safety tips for working with kids

- Keep fingers away from the servo horn while it moves.
- Don’t force the servo—let it move freely.
- If the servo gets warm or jittery, unplug and check wiring.
- Use short demo sessions with breaks.
- Always supervise hands-on activities.

---

## Troubleshooting

- Servo not moving:
  - Check the signal wire is on D02.
  - Ensure common ground between Meadow and servo power.
  - Try external 5V power for the servo if it browns out.
- Encoder not responding:
  - Verify A/B wires are on D07/D08 (try swapping if direction is inverted).
  - Ensure the button pin is on D06 and GND is connected.
- No logs:
  - Confirm you’re attached to the correct serial/USB port.
  - Rebuild and redeploy the app.

---

## Project structure

- `Meadow.Servo/MeadowApp.cs` – Main app: servo control, encoder events, LED pulsing
- `Meadow.Servo/*.yaml` – Device, Wi-Fi, and app configs
- `Meadow.Servo/Meadow.Servo.csproj` – Project file and dependencies

---

## License

This is a simple educational/demo project—use it freely for learning and fun.
