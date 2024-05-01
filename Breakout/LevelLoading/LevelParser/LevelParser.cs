namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public class LevelParser : ILevelParser {
    private readonly ValidatorMap validatorMap;
    private readonly ValidatorMetaData validatorMetaData;
    private readonly ValidatorLegend validatorLegend;
    private readonly IMapper mapper;
    private readonly IFilter filter;

    public LevelParser() {
        this.validatorMap = new ValidatorMap();
        this.validatorMetaData = new ValidatorMetaData();
        this.validatorLegend = new ValidatorLegend();
        this.mapper = new Mapper();
        this.filter = new Filter();
    }

    public LevelData ParseLevel(IEnumerable<string> data) {
        IEnumerable<string> mapData = filter.GetDataByKey(data, "map");
        IEnumerable<string> metaData = filter.GetDataByKey(data, "meta");
        IEnumerable<string> legendData = filter.GetDataByKey(data, "legend");

        IEnumerable<string> validatedMapData = validatorMap.Validate(mapData) ? mapData : new List<string>();
        Dictionary<string, string> validatedMetaData = mapper.MapDataToDict(metaData, ": ", data => validatorMetaData.Validate(data));
        Dictionary<string, string> validatedLegendData = mapper.MapDataToDict(legendData, ") ", data => validatorLegend.Validate(data));

        LevelData levelData = new(validatedMapData, validatedMetaData, validatedLegendData);
        return levelData;
    }
}

