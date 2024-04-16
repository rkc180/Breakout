namespace Breakout.LevelLoading.LevelLoader;

using DIKUArcade.Entities;
using Breakout.LevelLoading.LevelReader;
using Breakout.LevelLoading.LevelParser;
using Breakout.LevelLoading.LevelCreator;

public class LevelLoader : ILevelLoader {

    private ILevelReader levelReader;
    private ILevelParser levelParser;
    private ILevelCreator levelCreator;

    public LevelLoader() {
        this.levelReader = new LevelReader();
        this.levelParser = new LevelParser();
        this.levelCreator = new LevelCreator();
    }

    public EntityContainer<Entity> LoadLevel(string fileName) {
        IEnumerable<string> data = this.levelReader.ReadLevel(fileName);
        LevelData newData = this.levelParser.ParseLevel(data);
        EntityContainer<Entity> level = this.levelCreator.CreateLevel(newData);
        return level;
    }
}
