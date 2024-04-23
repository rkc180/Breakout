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
            if (line.ToLower().Contains(keyToFind + "/")) {
                inData = false;
                break;
            }
            if (inData) {
                foundData.Add(line);
            }
        }
        if (inData == false) {
            return foundData;
        } else {
            return new List<string>();
        }
    }
}