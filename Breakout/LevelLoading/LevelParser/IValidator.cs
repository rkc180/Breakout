namespace Breakout.LevelLoading.LevelParser;

public interface IValidator {
    bool ValidateMapData(IEnumerable<string> data);
    bool ValidateMetaData(string data);
    bool ValidateLegendData(string data);
    bool ValidateLevelData(LevelData data);
}