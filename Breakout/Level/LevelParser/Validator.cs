namespace Breakout.Level.LevelParser;

using System.Diagnostics;

/// <summary>
/// A class for validating mapdata, metadata, legend data and level data.
/// </summary>
public class Validator : IValidator {
    /// <summary>
    /// Validates the map data.
    /// </summary>
    /// <param name="data">The map data to validate.</param>
    /// <returns>True if the map data is valid, false otherwise.</returns>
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

    /// <summary>
    /// Validates a map line.
    /// </summary>
    /// <param name="line">The map line to validate.</param>
    /// <param name="width">The width of the first map line.</param>
    /// <returns>True if the map line is valid, false otherwise.</returns>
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

    /// <summary>
    /// Validates the metadata of a level.
    /// </summary>
    /// <param name="data">The metadata to validate.</param>
    /// <returns>True if the metadata is valid, false otherwise.</returns>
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

    /// <summary>
    /// Validates the legend data.
    /// </summary>
    /// <param name="data">The legend data to validate.</param>
    /// <returns>True if the legend data is valid; otherwise, false.</returns>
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

    /// <summary>
    /// Validates the level data.
    /// </summary>
    /// <param name="data">The level data to be validated.</param>
    /// <returns>True if the level data is valid, false otherwise.</returns>
    public bool ValidateLevelData(LevelData data) {
        if (!data.MapData.Any() || !data.MetaData.Any() || !data.LegendData.Any()) {
            Debug.WriteLine("(ValidatorLevelData) Some data is empty");
            return false;
        }

        if (!AllBlocksHasImage(data)) {
            return false;
        }

        if (!IfDataHasTimeAndTimeIsValid(data)) {
            return false;
        }
        return true;
    }


    /// <summary>
    /// Checks if the LevelData has a valid Time value.
    /// </summary>
    /// <param name="data">The LevelData to validate.</param>
    /// <returns>True if the LevelData has a valid Time value, false otherwise.</returns>
    public static bool IfDataHasTimeAndTimeIsValid(LevelData data) {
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

    /// <summary>
    /// Checks if all blocks in the level data have an associated image.
    /// </summary>
    /// <param name="data">The level data to validate.</param>
    /// <returns>True if all blocks have an image, false otherwise.</returns>
    public static bool AllBlocksHasImage(LevelData data) {
        foreach (string line in data.MapData) {
            foreach (char c in line) {
                if (c == '-')
                    continue;
                if (!data.LegendData.ContainsKey(c.ToString())) {
                    Debug.WriteLine("(ValidatorLevelData) Block does not have an image");
                    return false;
                }
            }
        }
        return true;
    }
}