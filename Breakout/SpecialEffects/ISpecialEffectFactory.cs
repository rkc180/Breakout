namespace Breakout.SpecialEffects;

public interface ISpecialEffectFactory<T> {
    T CreateSpecialEffect(bool hasTimeInLevel);
    string CreateSpecialEffectImage(T specialEffectType);
}