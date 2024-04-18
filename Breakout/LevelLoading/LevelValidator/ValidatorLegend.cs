namespace Breakout.LevelLoading.LevelValidator;

public class ValidatorLegend : IValidate<IEnumerable<string>>
{
    public bool Validate(IEnumerable<string> data)
    {
        foreach(string line in data) {
            if(line.Length < 8) {
                Console.WriteLine("(ValidatorLegend) Line is too short");
                return false;
            }
            if(line[1] != ')' || line[2] != ' ') {
                Console.WriteLine("(ValidatorLegend) Line does not start with 'char) ' ");
                return false;
            }
            if(!line.EndsWith(".png")) {
                Console.WriteLine("(ValidatorLegend) Line is not a valid image");
                return false;
            }
        }
        return true;
    }
}