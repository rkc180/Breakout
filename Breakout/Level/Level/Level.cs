namespace Breakout.Level.Level;

using Breakout.Blocks;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;
using DIKUArcade.Timers;

/// <summary>
/// A class represting a game level.
/// </summary>
public class Level : ILevel {
    public EntityContainer<Entity> MapEntities {
        get; private set;
    }
    public EntityContainer<Entity> SpecialEffectEntities {
        get; private set;
    }
    private LevelData levelData;
    public int? TimeInLevel {
        get; private set;
    }
    private readonly LevelLoader.ILevelLoader levelLoader;
    private Text? textLevel;


    public Level(string fileName) {
        levelLoader = new LevelLoader.LevelLoader();
        MapEntities = levelLoader.LoadLevel(fileName);
        levelData = levelLoader.LoadLevelData(fileName);
        SpecialEffectEntities = new EntityContainer<Entity>();

        TimeInLevel = levelData.MetaData.TryGetValue("Time", out string? time) ? int.Parse(time) : null;
        textLevel = null;

        if (TimeInLevel != null) {
            textLevel = new($"Time Left: {TimeInLevel}", new Vec2F(0.0f, -0.33f), new Vec2F(0.4f, 0.4f));
            textLevel.SetColor(new Vec3F(1.0f, 1.0f, 1.0f));
        }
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
}