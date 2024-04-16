namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public class LevelMapParser : ILevelMapParser {

    private ValidatorMap validatorMap;

    public LevelMapParser() {
        this.validatorMap = new ValidatorMap();
    }

    public IEnumerable<string> ParseMap(IEnumerable<string> data) {
        bool inMapData = false;
        List<string> mapData = new List<string>();

        foreach (string line in data) {
            if (line.ToLower().Contains("map:")) { inMapData = true; continue; }
            if (line.ToLower().Contains("map/")) break;
            if (inMapData) {
                mapData.Add(line);
            }
        }
        if (!validatorMap.Validate(mapData)) {
            mapData = new List<string>();
        }
        return mapData;
    }
}