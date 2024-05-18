namespace Breakout.SpecialEffects;

using DIKUArcade.Entities;

public interface ISpecialEffect<TType> where TType : Entity {
    TType SpawnSpecialEffect();
}