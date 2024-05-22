namespace Breakout.SpecialEffects;

using DIKUArcade.Entities;

public interface ISpecialBlock<TType> where TType : Entity {
    TType SpawnSpecialEffect();
}