namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public class LevelMetaDataParser : ILevelMetaDataParser {

    private ValidatorMetaData validatorMetaData;

    public LevelMetaDataParser() {
        this.validatorMetaData = new ValidatorMetaData();
    }

    public Dictionary<string,string> ParseMetaData(IEnumerable<string> data) {
        bool inMetaData = false;
        List<string> metaData = new List<string>();

        foreach (string line in data) {
            if (line.ToLower().Contains("meta:")) { inMetaData = true; continue; }
            if (line.ToLower().Contains("meta/")) break;
            if (inMetaData) {
                metaData.Add(line);
            }
        }
        Dictionary<string, string> metaDataDictionary = new Dictionary<string, string>();
        if (validatorMetaData.Validate(metaData)) {
            foreach (string line in metaData) {
                string[] parts = line.Split(": ");
                metaDataDictionary.Add(parts[0], parts[1]);
            }
        }
        
        return metaDataDictionary;
    }
}