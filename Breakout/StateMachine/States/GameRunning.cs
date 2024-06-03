namespace Breakout.StateMachine.States;
using System.IO;
using Breakout.Balls;
using Breakout.GameLogic;
using Breakout.Level.LevelManager;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Input;
using DIKUArcade.Math;
using DIKUArcade.Timers;

/// <summary>
/// A class representing the state of the game when the game is running.
/// </summary>
public class GameRunning : State {
    private static GameRunning instance = null!;
    private Entity backGroundImage = null!;
    private Player player = null!;
    private ILevelManager levelManager = null!;
    private EntityContainer<Ball> balls = null!;
    private ILogicHandler logicHandler = null!;

    /// <summary>
    /// A singleton instance of GameRunning.
    /// </summary>
    /// <returns>The instance of GameRunning</returns>
    public static GameRunning GetInstance() {
        if (GameRunning.instance == null) {
            GameRunning.instance = new GameRunning();
            GameRunning.instance.ResetState();
        }

        // Register events to stop player movement when switching to this state
        EventBus.GetBus().RegisterEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "STOP_MOVE_LEFT"
        });
        EventBus.GetBus().RegisterEvent(new GameEvent {
            EventType = GameEventType.PlayerEvent,
            Message = "STOP_MOVE_RIGHT"
        });
        return GameRunning.instance;
    }

    /// <summary>
    /// Reset the state.
    /// </summary>
    public override void ResetState() {
        backGroundImage = new Entity(
            new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(1.0f, 1.0f)),
            new Image("Assets/Images/SpaceBackground.png")
        );
        this.player = new Player(new Image(Path.Combine("Assets", "Images", "player.png")));
        this.balls = new EntityContainer<Ball>();
        Ball ball = new(new Image("Assets/Images/ball.png"));
        this.balls.AddEntity(ball);
        EventBus.GetBus().Subscribe(GameEventType.PlayerEvent, this.player);
        this.levelManager = new LevelManager();
        this.logicHandler = new LogicHandler();
    }

    /// <summary>
    /// Update the state.
    /// </summary>
    public override void UpdateState() {
        logicHandler.Update(ref this.player, ref this.balls, levelManager);
    }

    /// <summary>
    /// Render the state.
    /// </summary>
    public override void RenderState() {
        this.backGroundImage.RenderEntity();
        this.player.Render();
        this.levelManager.Render();
        this.balls.RenderEntities();
    }

    /// <summary>
    /// Handles all key inputs by the player.
    /// </summary>
    /// <param name="action">The input action of the player. Either press or release.</param>
    /// <param name="key">The key input</param>
    public override void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        switch (action) {
            case KeyboardAction.KeyPress:
                this.KeyPress(key);
                break;
            case KeyboardAction.KeyRelease:
                this.KeyRelease(key);
                break;
        }
    }

    /// <summary>
    /// Handles all key presses by the player.
    /// </summary>
    /// <param name="KeyboardKey">The key input.</param>
    private void KeyPress(KeyboardKey key) {
        switch (key) {
            case KeyboardKey.Escape:
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.GameStateEvent,
                    Message = "CHANGE_STATE",
                    StringArg1 = "GAME_PAUSED"
                });
                break;
            case KeyboardKey.Left:
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "MOVE_LEFT"
                });
                break;
            case KeyboardKey.Right:
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "MOVE_RIGHT"
                });
                break;
        }
    }

    /// <summary>
    /// Overrides the SwitchState method in State, because we want to pause the timer if we switch to GamePaused.
    /// </summary>
    /// <param name="stateToSwitchTo">The state to switch to.</param>
    /// <returns>The new state</returns>
    public override State SwitchState(State stateToSwtichTo) {
        if (stateToSwtichTo is GamePaused) {
            StaticTimer.PauseTimer();
        }
        stateToSwtichTo.ResetState();
        return stateToSwtichTo;
    }

    /// <summary>
    /// Handles all key releases by the player.
    /// </summary>
    /// <param name="KeyboardKey">The key input.</param>
    private void KeyRelease(KeyboardKey key) {
        switch (key) {
            case KeyboardKey.Left:
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "STOP_MOVE_LEFT"
                });
                break;
            case KeyboardKey.Right:
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.PlayerEvent,
                    Message = "STOP_MOVE_RIGHT"
                });
                break;
        }
    }


}