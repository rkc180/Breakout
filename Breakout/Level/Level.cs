namespace Breakout.Level;

using Breakout.Blocks;
using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Math;
using DIKUArcade.Timers;
using DIKUArcade.Utilities;

/// <summary>
/// A class represting a game level.
/// </summary>
public class Level : ILevel {
    public EntityContainer<Entity> MapEntities { get; private set; } = null!;
    public EntityContainer<Entity> SpecialEffectEntities { get; private set; } = null!;
    private LevelData levelData = null!;
    public int? TimeInLevel {
        get; private set;
    }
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

    /// <summary>
    /// Increments the time in the level if it has a timer.
    /// </summary>
    public void IncrementTime() {
        TimeInLevel += 10;
    }

    /// <summary>
    /// Decrements the time in the level if it has a timer.
    /// </summary>
    public void DecrementTime() {
        TimeInLevel -= 10;
    }

    /// <summary>
    /// Renders the level and the time left in the level.
    /// </summary>
    public void Render() {
        MapEntities.RenderEntities();
        SpecialEffectEntities.RenderEntities();
        textLevel?.SetText($"Time Left: {TimeInLevel - (int) StaticTimer.GetElapsedSeconds()}");
        textLevel?.RenderText();
    }

    /// <summary>
    /// Checks if the level is completed.
    /// </summary>
    /// <returns>True if the level is completed, false otherwise.</returns>
    public bool IsLevelDone() {
        int unbreakableBlockCount = 0;
        foreach (var entity in MapEntities) {
            if (entity is UnbreakableBlock block) {
                unbreakableBlockCount++;
            }
        }

        return unbreakableBlockCount == MapEntities.CountEntities();
    }

    /// <summary>
    /// Checks if the time is over in the level.
    /// </summary>
    /// <returns>True if the time is over, false otherwise.</returns>
    public bool IsTimeOver() {
        if (TimeInLevel != null) {
            return StaticTimer.GetElapsedSeconds() >= TimeInLevel;
        } else {
            return false;
        }
    }

    /// <summary>
    /// Load the next level if there is a next level. Otherwise change to the winning state.
    /// </summary>
    public void NextLevel() {
        string file = "level" + $"{currentLvl + 1}" + ".txt";
        if (File.Exists(Path.Combine(FileIO.GetProjectPath(), "Assets/Levels", file))) {
            StaticTimer.RestartTimer();
            MapEntities = levelLoader.LoadLevel(file);
            levelData = levelLoader.LoadLevelData(file);

            TimeInLevel = levelData.MetaData.TryGetValue("Time", out string? time) ? int.Parse(time) : null;
            textLevel = null;

            if (TimeInLevel != null) {
                textLevel = new($"Time Left: {TimeInLevel}", new Vec2F(0.0f, -0.33f), new Vec2F(0.4f, 0.4f));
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