namespace Breakout.LevelLoading;

using Breakout.Blocks;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Utilities;


public class Level : ILevel {
    public EntityContainer<Entity> MapEntities { get; private set; } = null!;
    private readonly LevelLoader.ILevelLoader levelLoader;
    private int currentLvl;

    public Level() {
        this.levelLoader = new LevelLoader.LevelLoader();
        this.currentLvl = 0;
        this.NextLevel();
    }

    public void Render() {
        MapEntities.RenderEntities();
    }

    public bool IsLevelDone() {
        int unbreakableBlockCount = 0;
        foreach (var entity in this.MapEntities) {
            if (entity is UnbreakableBlock block) {
                unbreakableBlockCount++;
            }
        }
        return unbreakableBlockCount == this.MapEntities.CountEntities();
    }

    public void NextLevel() {
        string file = "level" + $"{currentLvl + 1}" + ".txt";
        if (File.Exists(Path.Combine(FileIO.GetProjectPath(), "Assets/Levels", file))) {
            this.MapEntities = this.levelLoader.LoadLevel(file);
            currentLvl++;
        } else {
            EventBus.GetBus().RegisterEvent(new GameEvent {
                EventType = GameEventType.GameStateEvent,
                Message = "CHANGE_STATE",
                StringArg1 = "MAIN_MENU"
            });
        }
    }
}