namespace Breakout.LevelLoading.LevelLoader;

public class LevelLoader : ILevelLoader {

    private ILevelReader levelReader;
    private ILevelParser levelParser;
    private IValidator levelValidator;
    private ILevelCreator levelCreator;

    public LevelLoader() {
        this.levelReader = new LevelReader();
        this.levelParser = new LevelParser();
        this.levelValidator = new LevelValidator();
        this.levelCreator = new levelCreator();
    }

    public EntityContainer<Entity> LoadLevel(string fileName) {
        IEnumerable<string> data = this.levelReader.ReadLevel(fileName);
        LevelData newData = this.levelParser.ParseLevel(data);
        if (this.levelValidator.Validate(newData)) return this.levelCreator.CreateLevel(newData);
        return new EntityContainer<Entity>();
    }
}
