namespace Breakout.LevelLoading;

public class LevelData {

    public IEnumerable<string> MapData {
        get; private set;
    }
    public Dictionary<string, string> MetaData {
        get; private set;
    }
    public Dictionary<string, string> LegendData {
        get; private set;
    }

    public LevelData(IEnumerable<string> mapData, Dictionary<string, string> metaData, Dictionary<string, string> legendData) {
        this.MapData = mapData;
        this.MetaData = metaData;
        this.LegendData = legendData;
    }
    public LevelData() {
        this.MapData = new List<string>();
        this.MetaData = new Dictionary<string, string>();
        this.LegendData = new Dictionary<string, string>();
    }
}