namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public class LevelMapParser : ILevelMapParser {

    private ValidatorMap validatorMap;

    public LevelMapParser() {
        this.validatorMap = new ValidatorMap();
    }

    public IEnumerable<string> ParseMap(IEnumerable<string> data) {
        if (!validatorMap.Validate(data)) {
            data = new List<string>();
        }
        return data;
    }
}