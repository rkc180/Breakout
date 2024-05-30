namespace Breakout.SpecialEffects;

/// <summary>
/// A class for a powerup factory.
/// </summary>
public class PowerUpFactory : ISpecialEffectFactory<PowerUpType> {
    /// <summary>
    /// Creates a special effect of type PowerYpType.
    /// </summary>
    /// <param name="hasTimeInLevel">A boolean indicating whether the powerup has time in the level.</param>
    /// <returns>The created powerup.</returns>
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

    /// <summary>
    /// Creates a powerup image based on the specified powerup type.
    /// </summary>
    /// <param name="specialEffectType">The type of powerup.</param>
    /// <returns>The powerup image.</returns>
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
