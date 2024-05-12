namespace Breakout.LevelLoading.LevelParser;

public class Validator : IValidator {
    public bool ValidateMapData(IEnumerable<string> data) {
        int? width = null;

        foreach (string line in data) {
            width ??= line.Length;

            if (!IsValidMapLine(line, width)) {
                return false;
            }
        }

        if (!data.Any()) {
            Console.WriteLine("(ValidatorMap) Map height has to be atleast 1");
            return false;
        }
        return true;
    }

    private static bool IsValidMapLine(string line, int? width) {
        if (line.Length == 0) {
            Console.WriteLine("(ValidatorMap) Map width has to be atleast 1");
            return false;
        }
        if (line.Contains(' ')) {
            Console.WriteLine("(ValidatorMap) Space is not a valid character");
            return false;
        }
        if (line.Length != width) {
            Console.WriteLine("(ValidatorMap) Map width has to be the same for all lines");
            return false;
        }
        return true;
    }

    public bool ValidateMetaData(string data) {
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

    public bool ValidateLegendData(string data) {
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

    public bool ValidateLevelData(LevelData data) {
        if (!data.MapData.Any() || !data.MetaData.Any() || !data.LegendData.Any()) {
            Console.WriteLine("(ValidatorLevelData) Some data is empty");
            return false;
        }

        foreach (string line in data.MapData) {
            foreach (char c in line) {
                if (c == '-')
                    continue;
                if (!data.LegendData.ContainsKey(c.ToString())) {
                    Console.WriteLine("(ValidatorLevelData) Legend does not contain an image for '" + c + "'");
                    return false;
                }
            }
        }
        foreach (KeyValuePair<string, string> line in data.MetaData) {
            bool parseAble = double.TryParse(line.Value, out double time);
            if (line.Key != "Time")
                continue;

            if (!parseAble) {
                Console.WriteLine("(ValidatorLevelData) Time is not a valid number");
                return false;
            }
            if (parseAble && time <= 0) {
                Console.WriteLine("(ValidatorLevelData) Time is not positve");
                return false;
            }
        }
        return true;
    }
}