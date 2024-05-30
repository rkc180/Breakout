namespace Breakout.SpecialEffects;

/// <summary>
/// A class for a hazard factory.
/// </summary>
public class HazardFactory : ISpecialEffectFactory<HazardType> {

    /// <summary>
    /// Creates a special effect of type HazardType.
    /// </summary>
    /// <param name="hasTimeInLevel">A boolean indicating whether the hazard effect has time in the level.</param>
    /// <returns>The created hazard effect.</returns>
    public HazardType CreateSpecialEffect(bool hasTimeInLevel) {
        List<HazardType> hazards = new() {
            HazardType.LoseLife,
            HazardType.Slowness
        };
        if (hasTimeInLevel) {
            hazards.Add(HazardType.ClockDown);
        }

        Random rand = new();
        return hazards[rand.Next(0, hazards.Count)];
    }

    /// <summary>
    /// Creates a hazard image based on the specified hazard type.
    /// </summary>
    /// <param name="specialEffectType">The type of special effect.</param>
    /// <returns>The hazard image.</returns>
    public string CreateSpecialEffectImage(HazardType powerUpType) {
        return powerUpType switch {
            HazardType.ClockDown => "clock-down",
            HazardType.LoseLife => "LoseLife",
            HazardType.Slowness => "Slowness",
            _ => throw new ArgumentException("Invalid power up type")
        };
    }
}
