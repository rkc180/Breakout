namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public class LevelParser: ILevelParser {
    private ILevelLegendParser levelLegendParser;
    private ILevelMapParser levelMapParser;
    private ILevelMetaDataParser levelMetaDataParser;

    public LevelParser() {
        this.levelLegendParser = new LevelLegendParser();
        this.levelMapParser = new LevelMapParser();
        this.levelMetaDataParser = new LevelMetaDataParser();
    }

    public LevelData ParseLevel(IEnumerable<string> data) {
        IEnumerable<string> mapData = levelMapParser.ParseMap(GetDataByKey(data, "map"));
        Dictionary<string,string> metaData = this.levelMetaDataParser.ParseMetaData(data);
        Dictionary<char, string> legendData = this.levelLegendParser.ParseLegend(data);


        LevelData levelData = new LevelData(mapData, metaData, legendData);
        return levelData;
    }

    public IEnumerable<string> GetDataByKey(IEnumerable<string> data, string keyToFind) {
        bool inData = false;
        List<string> foundData = new List<string>();

        foreach (string line in data) {
            if (line.ToLower().Contains(keyToFind + ":")) { inData = true; continue; }
            if (line.ToLower().Contains(keyToFind + "/")) break;
            if (inData) {
                foundData.Add(line);
            }
        }
        return foundData;
    }
}

