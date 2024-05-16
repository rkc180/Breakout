namespace Breakout.PowerUps;

public class PowerUpFactory : IPowerUpFactory {
    public PowerUpType CreatePowerUp(bool hasTimeInLevel) {
        List<PowerUpType> powerUps = new() {
            PowerUpType.DoubleSpeedPowerUp,
            PowerUpType.LifePickUp,
            PowerUpType.SpeedPickUp,
            PowerUpType.SplitPowerUp
        };
        if (hasTimeInLevel) {
            powerUps.Add(PowerUpType.ClockUp);
        }

        Random rand = new();
        return powerUps[rand.Next(0, 1)];
    }

    public string CreatePowerUpImage(PowerUpType powerUpType) {
        return powerUpType switch {
            PowerUpType.ClockUp => "clock-up",
            PowerUpType.DoubleSpeedPowerUp => "DoubleSpeedPowerUp",
            PowerUpType.LifePickUp => "LifePickUp",
            PowerUpType.SpeedPickUp => "SpeedPickUp",
            PowerUpType.SplitPowerUp => "SplitPowerUp",
            _ => throw new ArgumentException("Invalid power up type")
        };
    }
}
