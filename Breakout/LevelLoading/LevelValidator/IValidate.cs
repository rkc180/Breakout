namespace Breakout.LevelLoading.LevelValidator;

public interface IValidate<T> {
    bool Validate(T obj);
}