namespace Breakout.SpecialEffects;

/// <summary>
/// Interface for a special effect factory.
/// </summary>
public interface ISpecialEffectFactory<T> {
    /// <summary>
    /// Creates a special effect of type T.
    /// </summary>
    /// <typeparam name="T">The type of special effect to create.</typeparam>
    /// <param name="hasTimeInLevel">A boolean indicating whether the special effect has time in the level.</param>
    /// <returns>The created special effect.</returns>
    T CreateSpecialEffect(bool hasTimeInLevel);

    /// <summary>
    /// Creates a special effect image based on the specified special effect type.
    /// </summary>
    /// <param name="specialEffectType">The type of special effect.</param>
    /// <returns>The special effect image.</returns>
    string CreateSpecialEffectImage(T specialEffectType);
}