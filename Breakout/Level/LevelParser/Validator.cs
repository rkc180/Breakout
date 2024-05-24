namespace Breakout.Level.LevelParser;

using System.Diagnostics;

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
            Debug.WriteLine("(ValidatorMap) Map height has to be atleast 1");
            return false;
        }
        return true;
    }

    private static bool IsValidMapLine(string line, int? width) {
        if (line.Length == 0) {
            Debug.WriteLine("(ValidatorMap) Map width has to be atleast 1");
            return false;
        }
        if (line.Contains(' ')) {
            Debug.WriteLine("(ValidatorMap) Space is not a valid character");
            return false;
        }
        if (line.Length != width) {
            Debug.WriteLine("(ValidatorMap) Map width has to be the same for all lines");
            return false;
        }
        return true;
    }

    public bool ValidateMetaData(string data) {
        if (!data.Contains(": ")) {
            Debug.WriteLine("(ValidatorMetaData) MetaData does not contain: 'string: '");
            return false;
        }
        if (data.StartsWith(":") || data.EndsWith(": ")) {
            Debug.WriteLine("(ValidatorMetaData) MetaData starts with ':' or ends with ': '");
            return false;
        }
        if (!char.IsUpper(data[0])) {
            Debug.WriteLine("(ValidatorMetaData) MetaData does not start with an uppercase letter");
            return false;
        }
        return true;
    }

    public bool ValidateLegendData(string data) {
        if (data.Length < 8) {
            Debug.WriteLine("(ValidatorLegend) Line is too short");
            return false;
        }
        if (data[1] != ')' || data[2] != ' ') {
            Debug.WriteLine("(ValidatorLegend) Line does not start with 'char) ' ");
            return false;
        }
        if (!data.EndsWith(".png")) {
            Debug.WriteLine("(ValidatorLegend) Line is not a valid image");
            return false;
        }
        return true;
    }

    public bool ValidateLevelData(LevelData data) {
        if (!data.MapData.Any() || !data.MetaData.Any() || !data.LegendData.Any()) {
            Debug.WriteLine("(ValidatorLevelData) Some data is empty");
            return false;
        }

        foreach (string line in data.MapData) {
            foreach (char c in line) {
                if (c == '-')
                    continue;
                if (!data.LegendData.ContainsKey(c.ToString())) {
                    Debug.WriteLine("(ValidatorLevelData) Legend does not contain an image for '" + c + "'");
                    return false;
                }
            }
        }
        foreach (KeyValuePair<string, string> line in data.MetaData) {
            bool parseAble = double.TryParse(line.Value, out double time);
            if (line.Key != "Time")
                continue;

            if (!parseAble) {
                Debug.WriteLine("(ValidatorLevelData) Time is not a valid number");
                return false;
            }
            if (parseAble && time <= 0) {
                Debug.WriteLine("(ValidatorLevelData) Time is not positve");
                return false;
            }
        }
        return true;
    }
}