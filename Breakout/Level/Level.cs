namespace Breakout.Level;

using Breakout.Blocks;
using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;
using DIKUArcade.Timers;
using DIKUArcade.Utilities;

public class Level : ILevel {
    public EntityContainer<Entity> MapEntities { get; private set; } = null!;
    public EntityContainer<Entity> SpecialEffectEntities { get; private set; } = null!;
    private LevelData levelData = null!;
    private int? timeInLevel;
    private readonly LevelLoader.ILevelLoader levelLoader;
    private Text? textLevel;
    private int currentLvl;


    public Level() {
        levelLoader = new LevelLoader.LevelLoader();
        MapEntities = new EntityContainer<Entity>();
        SpecialEffectEntities = new EntityContainer<Entity>();
        currentLvl = 0;
        NextLevel();
    }

    public void AddTime() {
        timeInLevel += 10;
    }

    public void RemoveTime() {
        timeInLevel -= 10;
    }

    public void Render() {
        MapEntities.RenderEntities();
        SpecialEffectEntities.RenderEntities();
        textLevel?.SetText($"Time Left: {timeInLevel - (int) StaticTimer.GetElapsedSeconds()}");
        textLevel?.RenderText();
    }

    public bool IsLevelDone() {
        int unbreakableBlockCount = 0;
        foreach (var entity in MapEntities) {
            if (entity is UnbreakableBlock block) {
                unbreakableBlockCount++;
            }
        }

        return unbreakableBlockCount == MapEntities.CountEntities();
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
            MapEntities = levelLoader.LoadLevel(file);
            levelData = levelLoader.LoadLevelData(file);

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