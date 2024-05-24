namespace Breakout.SpecialEffects;

public class PowerUpFactory : ISpecialEffectFactory<PowerUpType> {
    public PowerUpType CreateSpecialEffect(bool hasTimeInLevel) {
        List<PowerUpType> powerUps = new() {
            PowerUpType.Wide,
            PowerUpType.LifePickUp,
            PowerUpType.SpeedPickUp,
            PowerUpType.SplitPowerUp
        };
        if (hasTimeInLevel) {
            powerUps.Add(PowerUpType.ClockUp);
        }

        Random rand = new();
        return powerUps[rand.Next(0, powerUps.Count)];
    }

    public string CreateSpecialEffectImage(PowerUpType powerUpType) {
        return powerUpType switch {
            PowerUpType.ClockUp => "clock-up",
            PowerUpType.Wide => "WidePowerUp",
            PowerUpType.LifePickUp => "LifePickUp",
            PowerUpType.SpeedPickUp => "SpeedPickUp",
            PowerUpType.SplitPowerUp => "SplitPowerUp",
            _ => throw new ArgumentException("Invalid power up type")
        };
    }
}
