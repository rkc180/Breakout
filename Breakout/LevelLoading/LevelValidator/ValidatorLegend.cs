namespace Breakout.LevelLoading.LevelValidator;

public class ValidatorLegend : IValidate<string> {
    public bool Validate(string data) {
        if (data.Length < 8) {
            Console.WriteLine("(ValidatorLegend) Line is too short");
            return false;
        }
        if (data[1] != ')' || data[2] != ' ') {
            Console.WriteLine("(ValidatorLegend) Line does not start with 'char) ' ");
            return false;
        }
        if (!data.EndsWith(".png")) {
            Console.WriteLine("(ValidatorLegend) Line is not a valid image");
            return false;
        }
        return true;
    }
}