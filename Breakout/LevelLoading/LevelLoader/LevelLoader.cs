namespace Breakout.LevelLoading.LevelLoader;

using Breakout.LevelLoading.LevelCreator;
using Breakout.LevelLoading.LevelParser;
using Breakout.LevelLoading.LevelReader;
using DIKUArcade.Entities;

public class LevelLoader : ILevelLoader {

    private readonly ILevelReader levelReader;
    private readonly ILevelParser levelParser;
    private readonly ILevelCreator<LevelData> levelCreator;

    public LevelLoader() {
        this.levelReader = new LevelReader();
        this.levelParser = new LevelParser();
        this.levelCreator = new LevelCreator();
    }

    public EntityContainer<Entity> LoadLevel(string fileName) {
        IEnumerable<string> data = this.levelReader.ReadLevel(fileName);
        LevelData newData = this.levelParser.ParseLevel(data);
        return this.levelCreator.CreateLevel(newData);
    }

    public LevelData LoadLevelData(string fileName) {
        IEnumerable<string> data = this.levelReader.ReadLevel(fileName);
        return this.levelParser.ParseLevel(data);
    }
}
