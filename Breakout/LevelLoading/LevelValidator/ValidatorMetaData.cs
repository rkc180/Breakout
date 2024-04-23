namespace Breakout.LevelLoading.LevelValidator;

public class ValidatorMetaData : IValidate<IEnumerable<string>> {
    public bool Validate(IEnumerable<string> data) {
        foreach (string line in data) {
            if (!line.Contains(": ")) {
                Console.WriteLine("(ValidatorMetaData) MetaData does not contain: 'string: '");
                return false;
            }
            if (line.StartsWith(":") || line.EndsWith(": ")) {
                Console.WriteLine("(ValidatorMetaData) MetaData starts with ':' or ends with ': '");
                return false;
            }
            if (!char.IsUpper(line[0])) {
                Console.WriteLine("(ValidatorMetaData) MetaData does not start with an uppercase letter");
                return false;
            }
        }
        return true;
    }
}