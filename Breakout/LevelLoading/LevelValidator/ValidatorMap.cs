namespace Breakout.LevelLoading.LevelValidator;

public class ValidatorMap : IValidate<IEnumerable<string>> {
    public bool Validate(IEnumerable<string> data) {
        int? width = null;
        foreach (string line in data) {
            if (width == null) {
                width = line.Length;
            }

            if (line.Length == 0) {
                Console.WriteLine("(ValidatorMap) Map width has to be atleast 1");
                return false;
            }
            if (line.Contains(" ")) {
                Console.WriteLine("(ValidatorMap) Space is not a valid character");
                return false;
            }
            if (line.Length != width) {
                Console.WriteLine("(ValidatorMap) Map width has to be the same for all lines");
                return false;
            }
        }
        if (data.Count() == 0) {
            Console.WriteLine("(ValidatorMap) Map height has to be atleast 1");
            return false;
        }
        return true;
    }
}