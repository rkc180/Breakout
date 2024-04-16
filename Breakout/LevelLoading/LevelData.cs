namespace Breakout.LevelLoading;

public class LevelData {
    
    IEnumerable<string> MapData { get; }
    Dictionary<string, string> MetaData { get; }
    Dictionary<char, string> LegendData { get; }
    
    public LevelData(IEnumerable<string> mapData, Dictionary<string, string> metaData, Dictionary<char, string> legendData) {
        this.MapData = mapData;
        this.MetaData = metaData;
        this.LegendData = legendData;
    }
}