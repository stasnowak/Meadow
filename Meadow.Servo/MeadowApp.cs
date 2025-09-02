using Meadow;
using Meadow.Devices;
using Meadow.Foundation.Leds;
using Meadow.Foundation.Sensors.Rotary;
using Meadow.Foundation.Servos;
using Meadow.Hardware;
using Meadow.Peripherals;
using Meadow.Peripherals.Leds;
using Meadow.Peripherals.Servos;
using Meadow.Units;
using System;
using System.Threading.Tasks;

namespace Meadow.Servo
{
    public class MeadowApp : App<F7FeatherV2>
    {
        double angle;

        public RotaryEncoderWithButton rotaryEncoder { get; private set; }
        public RgbPwmLed onboardLed { get; private set; }
        public Sg90 servo { get; private set; }

        public override Task Initialize()
        {
            Resolver.Log.Info("Initialize...");

            onboardLed = new RgbPwmLed(
                redPwmPin: Device.Pins.OnboardLedRed,
                greenPwmPin: Device.Pins.OnboardLedGreen,
                bluePwmPin: Device.Pins.OnboardLedBlue,
                CommonType.CommonAnode);

            servo = new Sg90(Device.CreatePwmPort(Device.Pins.D02, new Frequency(50)));

            rotaryEncoder = new RotaryEncoderWithButton(Device.Pins.D07, Device.Pins.D08, Device.Pins.D06);
            rotaryEncoder.Rotated += (s, e) =>
            {
                if (e.New ==
                    RotationDirection.Clockwise)
                {
                    angle++;
                    Resolver.Log.Info(angle.ToString());
                }
                else
                {
                    angle--;
                }

                if (angle >= servo.MaximumAngle.Degrees) angle = servo.MaximumAngle.Degrees;
                else if (angle <= servo.MinimumAngle.Degrees) angle = servo.MinimumAngle.Degrees;

                servo.RotateTo(new Angle(angle, Angle.UnitType.Degrees));
            };
            rotaryEncoder.PressStarted += (s, e) =>
            {
                Resolver.Log.Info("Button Pressed");
                angle = -90;
                servo.RotateTo(new Angle(-90, Angle.UnitType.Degrees));
            };
            rotaryEncoder.PressEnded += (s, e) =>
            {
                Resolver.Log.Info("Button Released");
                angle = -90;
                servo.RotateTo(new Angle(90, Angle.UnitType.Degrees));
            };

            return base.Initialize();
        }

        public override Task Run()
        {
            Resolver.Log.Info("Run...");

            return CycleColors(TimeSpan.FromMilliseconds(1000));
        }

        async Task CycleColors(TimeSpan duration)
        {
            Resolver.Log.Info("Cycle colors...");

            while (true)
            {
                await ShowColorPulse(Color.Blue, duration);
                await ShowColorPulse(Color.Cyan, duration);
                await ShowColorPulse(Color.Green, duration);
                await ShowColorPulse(Color.GreenYellow, duration);
                await ShowColorPulse(Color.Yellow, duration);
                await ShowColorPulse(Color.Orange, duration);
                await ShowColorPulse(Color.OrangeRed, duration);
                await ShowColorPulse(Color.Red, duration);
                await ShowColorPulse(Color.MediumVioletRed, duration);
                await ShowColorPulse(Color.Purple, duration);
                await ShowColorPulse(Color.Magenta, duration);
                await ShowColorPulse(Color.Pink, duration);
            }
        }

        async Task ShowColorPulse(Color color, TimeSpan duration)
        {
            await onboardLed.StartPulse(color, duration / 2);
            await Task.Delay(duration);
        }
    }
}