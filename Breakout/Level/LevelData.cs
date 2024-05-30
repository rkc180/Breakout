namespace Breakout.Level;

/// <summary>
/// A class representing level data.
/// </summary>
public class LevelData {
    /// <summary>
    /// The levels map data.
    /// </summary>
    public IEnumerable<string> MapData {
        get; private set;
    }

    /// <summary>
    /// The levels meta data.
    /// </summary>
    public Dictionary<string, string> MetaData {
        get; private set;
    }

    /// <summary>
    /// The levels legend data.
    /// </summary>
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