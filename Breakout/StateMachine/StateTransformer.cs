namespace Breakout.StateMachine;

/// <summary>
/// A class for transforming between strings and GameStateTypes.
/// </summary>
public class StateTransformer {
    /// <summary>
    /// Transform a string to the corresponding GameStateType.
    /// </summary>
    /// <param name="state">a string to transform</param>
    /// <returns>A GameStateType representing a state</returns>
    /// <exception cref="ArgumentException">Exception if the string does not represent a state.</exception>
    public static GameStateType TransformStringToState(string state) {
        return state switch {
            "GAME_RUNNING" => GameStateType.GameRunning,
            "GAME_PAUSED" => GameStateType.GamePaused,
            "MAIN_MENU" => GameStateType.MainMenu,
            "GAME_LOST" => GameStateType.GameLost,
            "GAME_WON" => GameStateType.GameWon,
            _ => throw new ArgumentException("Invalid GameStateType")
        };
    }

    /// <summary>
    /// Transform a GameStateType to the corresponding string.
    /// </summary>
    /// <param name="state">a GameStateType to transform</param>
    /// <returns>A string representing a state</returns>
    /// <exception cref="ArgumentException">Exception if the type doesn't exist</exception>
    public static string TransformStateToString(GameStateType state) {
        return state switch {
            GameStateType.GameRunning => "GAME_RUNNING",
            GameStateType.GamePaused => "GAME_PAUSED",
            GameStateType.MainMenu => "MAIN_MENU",
            GameStateType.GameLost => "GAME_LOST",
            GameStateType.GameWon => "GAME_WON",
            _ => throw new ArgumentException("Invalid GameStateType")
        };
    }
}