namespace Breakout.LevelLoading;

using Breakout.Blocks;
using Breakout.PowerUps;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;
using DIKUArcade.Timers;
using DIKUArcade.Utilities;

public class Level : ILevel {
    public EntityContainer<Entity> MapEntities { get; private set; } = null!;
    public EntityContainer<PowerUp> PowerUpEntities { get; private set; } = null!;
    private LevelData levelData = null!;
    private int? timeInLevel;
    private readonly LevelLoader.ILevelLoader levelLoader;
    private Text? textLevel;
    private int currentLvl;


    public Level() {
        this.levelLoader = new LevelLoader.LevelLoader();
        this.MapEntities = new EntityContainer<Entity>();
        this.PowerUpEntities = new EntityContainer<PowerUp>();
        this.currentLvl = 0;
        this.NextLevel();
    }

    public void AddTime() {
        timeInLevel += 10;
    }

    public void Render() {
        MapEntities.RenderEntities();
        PowerUpEntities.RenderEntities();
        textLevel?.SetText($"Time Left: {timeInLevel - (int) StaticTimer.GetElapsedSeconds()}");
        textLevel?.RenderText();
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

    public bool IsTimeOver() {
        if (timeInLevel != null) {
            return StaticTimer.GetElapsedSeconds() >= timeInLevel;
        } else {
            return false;
        }
    }


    public void NextLevel() {
        string file = "level" + $"{currentLvl + 1}" + ".txt";
        if (File.Exists(Path.Combine(FileIO.GetProjectPath(), "Assets/Levels", file))) {
            StaticTimer.RestartTimer();
            this.MapEntities = this.levelLoader.LoadLevel(file);
            this.levelData = this.levelLoader.LoadLevelData(file);

            timeInLevel = levelData.MetaData.TryGetValue("Time", out string? time) ? int.Parse(time) : null;
            textLevel = null;

            if (timeInLevel != null) {
                textLevel = new($"Time Left: {timeInLevel}", new Vec2F(0.0f, -0.33f), new Vec2F(0.4f, 0.4f));
                textLevel.SetColor(new Vec3F(1.0f, 1.0f, 1.0f));
            }
            currentLvl++;
        } else {
            EventBus.GetBus().RegisterEvent(new GameEvent {
                EventType = GameEventType.GameStateEvent,
                Message = "CHANGE_STATE",
                StringArg1 = "GAME_WON"
            });
        }
    }
}