namespace Breakout.LevelLoading.LevelValidator;

public class ValidatorMetaData : IValidate
{
    public bool Validate(IEnumerable<string> data)
    {
        bool isValid = true;

        foreach(string line in data) {
            if(!line.Contains(": ")) {
                isValid = false;
            }
            if(line.StartsWith(":") || line.EndsWith(": ")) {
                isValid = false;
            }
        }
        return isValid;
    }
}