namespace Breakout.SpecialEffects;

public interface ISpecialBlockFactory<T> {
    T CreateSpecialEffect(bool hasTimeInLevel);
    string CreateSpecialEffectImage(T specialEffectType);
}