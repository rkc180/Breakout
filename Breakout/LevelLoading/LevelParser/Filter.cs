namespace Breakout.LevelLoading.LevelParser;

public class Filter : IFilter {
    public IEnumerable<string> GetDataByKey(IEnumerable<string> data, string keyToFind) {
        bool inData = false;
        List<string> foundData = new List<string>();

        foreach (string line in data) {
            if (line.ToLower().Contains(keyToFind + ":")) {
                inData = true;
                continue;
            }
            if (line.ToLower().Contains(keyToFind + "/"))
                break;
            if (inData) {
                foundData.Add(line);
            }
        }
        return foundData;
    }
}