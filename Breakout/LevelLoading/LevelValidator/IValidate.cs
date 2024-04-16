namespace Breakout.LevelLoading.LevelValidator;

public interface IValidate
{
    bool Validate(IEnumerable<string> obj);
}