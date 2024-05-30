namespace Breakout.Level.LevelParser;

/// <summary>
///  A class for parsing level data.
/// </summary>
public class LevelParser : ILevelParser {
    private readonly IMapper mapper;
    private readonly IFilter filter;
    private readonly IValidator validator;

    public LevelParser() {
        this.validator = new Validator();
        this.mapper = new Mapper();
        this.filter = new Filter();
    }


    /// <summary>
    /// Parses the data into LevelData.
    /// </summary>
    /// <param name="data">The data to parse.</param>
    /// <returns>The level data in a LevelData object.</returns>
    public LevelData ParseLevel(IEnumerable<string> data) {
        IEnumerable<string> mapData = filter.GetDataByKey(data, "map");
        IEnumerable<string> metaData = filter.GetDataByKey(data, "meta");
        IEnumerable<string> legendData = filter.GetDataByKey(data, "legend");

        IEnumerable<string> validatedMapData = validator.ValidateMapData(mapData) ? mapData : new List<string>();
        Dictionary<string, string> validatedMetaData = mapper.MapDataToDict(metaData, ": ", data => validator.ValidateMetaData(data));
        Dictionary<string, string> validatedLegendData = mapper.MapDataToDict(legendData, ") ", data => validator.ValidateLegendData(data));

        LevelData levelData = new(validatedMapData, validatedMetaData, validatedLegendData);
        return validator.ValidateLevelData(levelData) ? levelData : new LevelData();
    }
}

