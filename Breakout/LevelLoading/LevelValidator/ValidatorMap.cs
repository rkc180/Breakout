namespace Breakout.LevelLoading.LevelValidator;

public class ValidatorMap : IValidate
{
    private const float COLS = 12;
    private const float ROWS = 25;
    

    public bool Validate(IEnumerable<string> data)
    {
        bool isValid = true;

        foreach (string line in data) {
            if (line.Length != COLS) {
                isValid = false;
            }
        }
        if(data.Count() != ROWS) {
            isValid = false;
        }
        
        return isValid;
    }
}