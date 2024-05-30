namespace Breakout.StateMachine;

public class StateTransformer {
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