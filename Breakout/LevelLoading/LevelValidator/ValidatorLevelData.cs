namespace Breakout.LevelLoading.LevelValidator;

public class ValidatorLevelData : IValidate<LevelData> {
    public bool Validate(LevelData data) {
        if (data.MapData.Count() == 0 || data.MetaData.Count() == 0 || data.LegendData.Count() == 0) {
            Console.WriteLine("(ValidatorLevelData) Some data is empty");
            return false;
        }

        foreach (string line in data.MapData) {
            foreach (char c in line) {
                if (c == '-')
                    continue;
                if (!data.LegendData.ContainsKey(c.ToString())) {
                    Console.WriteLine("(ValidatorLevelData) Legend does not contain an image for '" + c + "'");
                    return false;
                }
            }
        }
        return true;
    }
}