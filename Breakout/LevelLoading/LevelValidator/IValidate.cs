namespace Breakout.LevelLoading.LevelValidator;

public interface IValidate<T>
{
    public bool Validate(T obj);
}