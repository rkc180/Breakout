namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public class LevelParser : ILevelParser {
    private ValidatorMap validatorMap;
    private ValidatorMetaData validatorMetaData;
    private ValidatorLegend validatorLegend;
    private IMapper mapper;
    private IFilter filter;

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
        Dictionary<string, string> validatedMetaData = mapper.MapDataToDict(metaData, ": ", this.validatorMetaData);
        Dictionary<string, string> validatedLegendData = mapper.MapDataToDict(legendData, ") ", this.validatorLegend);

        LevelData levelData = new LevelData(validatedMapData, validatedMetaData, validatedLegendData);
        return levelData;
    }
}

