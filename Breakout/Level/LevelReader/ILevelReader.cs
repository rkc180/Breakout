namespace Breakout.Level.LevelReader;

public interface ILevelReader {
    IEnumerable<string> ReadLevel(string fileName);
}
