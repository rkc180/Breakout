namespace Breakout.LevelLoading.LevelValidator;

public class ValidatorLegend : IValidate
{
    public bool Validate(IEnumerable<string> data)
    {
        bool isValid = true;

        foreach(string line in data) {
            if(line.Length < 8) {
                isValid = false;
            }
            if(line[1] != ')' || line[2] != ' ') {
                isValid = false;
            }
            if(!line.EndsWith(".png")) {
                isValid = false;
            }
        }
        return isValid;
    }
}