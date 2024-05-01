namespace Breakout.LevelLoading.LevelValidator;

public class ValidatorMetaData : IValidate<string> {
    public bool Validate(string data) {
        if (!data.Contains(": ")) {
            Console.WriteLine("(ValidatorMetaData) MetaData does not contain: 'string: '");
            return false;
        }
        if (data.StartsWith(":") || data.EndsWith(": ")) {
            Console.WriteLine("(ValidatorMetaData) MetaData starts with ':' or ends with ': '");
            return false;
        }
        if (!char.IsUpper(data[0])) {
            Console.WriteLine("(ValidatorMetaData) MetaData does not start with an uppercase letter");
            return false;
        }
        return true;
    }
}