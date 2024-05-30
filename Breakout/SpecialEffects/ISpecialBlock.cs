namespace Breakout.SpecialEffects;

using DIKUArcade.Entities;

/// <summary>
/// Interface for a block containing a special effect.
/// </summary>
public interface ISpecialBlock<TType> where TType : Entity {
    TType SpawnSpecialEffect();
}