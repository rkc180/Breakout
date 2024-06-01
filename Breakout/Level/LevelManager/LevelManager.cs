namespace Breakout.Level.LevelManager;

using Breakout.Level.Level;
using DIKUArcade.Events;
using DIKUArcade.Timers;
using DIKUArcade.Utilities;

/// <summary> A class for managing the levels in the game. </summary>
public class LevelManager : ILevelManager {
    /// <summary> Queue containing the all levels. </summary>
    private Queue<Level> levels = null!;
    /// <summary> Contains the currently active level. </summary>
    public ILevel ActiveLevel {
        get; private set;
    } = null!;

    public LevelManager() {
        LoadAllLevels();
        NextLevel();
    }

    /// <summary>
    /// Renders the active level.
    /// </summary>
    public void Render() {
        ActiveLevel.Render();
    }

    /// <summary>
    /// Proceeds to the next level in the game.
    /// If there are no more levels, it triggers a game won event.
    /// Otherwise, it restarts the timer and sets the active level to the next level in the queue.
    /// </summary>
    public void NextLevel() {
        if (levels.Count == 0) {
            EventBus.GetBus().RegisterEvent(new GameEvent {
                EventType = GameEventType.GameStateEvent,
                Message = "CHANGE_STATE",
                StringArg1 = "GAME_WON"
            });
        } else {
            StaticTimer.RestartTimer();
            ActiveLevel = levels.Dequeue();
        }
    }

    /// <summary>
    /// Loads all levels from the specified file name.
    /// </summary>
    /// <param name="fileName">The base name of the level files. Ex. "level" will check for "level1", "level2" and so on</param>
    public void LoadAllLevels(string fileName = "level") {
        levels = new Queue<Level>();
        int i = 1;
        string file = fileName + $"{i}" + ".txt";
        while (File.Exists(Path.Combine(FileIO.GetProjectPath(), "Assets/Levels", file))) {
            levels.Enqueue(new Level(file));
            i++;
            file = fileName + $"{i}" + ".txt";
        }
    }
}