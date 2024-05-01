namespace Breakout.States;

public class StateTransformer {
    public static GameStateType TransformStringToState(string state) {
        return state switch {
            "GAME_RUNNING" => GameStateType.GameRunning,
            "GAME_PAUSED" => GameStateType.GamePaused,
            "MAIN_MENU" => GameStateType.MainMenu,
            _ => throw new ArgumentException("Argument is not a valid string"),
        };
    }

    public static string TransformStateToString(GameStateType state) {
        return state switch {
            GameStateType.GameRunning => "GAME_RUNNING",
            GameStateType.GamePaused => "GAME_PAUSED",
            GameStateType.MainMenu => "MAIN_MENU",
            _ => throw new ArgumentException("Argument is not a valid GameStateType"),
        };
    }
}