namespace Breakout.LevelLoading.LevelParser;

using Breakout.LevelLoading.LevelValidator;

public class LevelLegendParser : ILevelLegendParser {

    private ValidatorLegend validatorLegend;

    public LevelLegendParser() {
        this.validatorLegend = new ValidatorLegend();
    }

    public Dictionary<char,string> ParseLegend(IEnumerable<string> data) {
        bool inLegendData = false;
        List<string> legendData = new List<string>();

        foreach (string line in data) {
            if (line.ToLower().Contains("legend:")) { inLegendData = true; continue; }
            if (line.ToLower().Contains("legend/")) break;
            if (inLegendData) {
                legendData.Add(line);
            }
        }
        Dictionary<char, string> legendDicionary = new Dictionary<char, string>();
        if (validatorLegend.Validate(legendData)) {
            foreach (string line in legendData) {
                string[] parts = line.Split(") ");
                legendDicionary.Add(parts[0][0], parts[1]);
            }
        }
        
        return legendDicionary;
    }
}