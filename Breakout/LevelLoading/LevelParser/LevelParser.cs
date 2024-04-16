namespace Breakout.LevelLoading.LevelParser;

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
        IEnumerable<string> mapData = this.levelMapParser.ParseMap(data);
        Dictionary<string,string> metaData = this.levelMetaDataParser.ParseMetaData(data);
        Dictionary<char, string> legendData = this.levelLegendParser.ParseLegend(data);
        return new LevelData(mapData, metaData, legendData);
    }
}

