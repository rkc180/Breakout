namespace Breakout.SpecialEffects;

public class HazardFactory : ISpecialEffectFactory<HazardType> {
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

    public string CreateSpecialEffectImage(HazardType powerUpType) {
        return powerUpType switch {
            HazardType.ClockDown => "clock-down",
            HazardType.LoseLife => "LoseLife",
            HazardType.Slowness => "Slowness",
            _ => throw new ArgumentException("Invalid power up type")
        };
    }
}
