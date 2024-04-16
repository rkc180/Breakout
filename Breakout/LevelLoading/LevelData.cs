namespace Breakout.LevelLoading;

public class LevelData {
    
    public IEnumerable<string> MapData { get; private set; }
    public Dictionary<string, string> MetaData { get; private set; }
    public Dictionary<char, string> LegendData { get; private set; }
    
    public LevelData(IEnumerable<string> mapData, Dictionary<string, string> metaData, Dictionary<char, string> legendData) {
        this.MapData = mapData;
        this.MetaData = metaData;
        this.LegendData = legendData;
    }
}