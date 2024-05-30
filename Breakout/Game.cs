namespace Breakout;

using System.Collections.Generic;
using Breakout.GameLogic;
using Breakout.StateMachine;
using Breakout.StateMachine.States;
using DIKUArcade;
using DIKUArcade.Events;
using DIKUArcade.GUI;
using DIKUArcade.Input;

/// <summary>
/// A class representing the game.
/// </summary>
public class Game : DIKUGame, IGameEventProcessor {
    private readonly StateMachine.StateMachine stateMachine;

    public Game(WindowArgs windowArgs) : base(windowArgs) {
        this.window.SetKeyEventHandler(KeyHandler);
        EventBus.GetBus().InitializeEventBus(new List<GameEventType> { GameEventType.WindowEvent, GameEventType.PlayerEvent, GameEventType.GameStateEvent });
        EventBus.GetBus().Subscribe(GameEventType.WindowEvent, this);
        this.stateMachine = new StateMachine.StateMachine();
        this.stateMachine.AddState(GameStateType.MainMenu, MainMenu.GetInstance());
        this.stateMachine.AddState(GameStateType.GameRunning, GameRunning.GetInstance());
        this.stateMachine.AddState(GameStateType.GamePaused, GamePaused.GetInstance());
        this.stateMachine.AddState(GameStateType.GameLost, GameLost.GetInstance());
        this.stateMachine.AddState(GameStateType.GameWon, GameWon.GetInstance());
    }

    /// <summary>
    /// Renders the current state of the game.
    /// </summary>
    public override void Render() {
        this.stateMachine.ActiveState.RenderState();
    }

    /// <summary>
    /// Updates the current state of the game.
    /// </summary>
    public override void Update() {
        EventBus.GetBus().ProcessEventsSequentially();
        this.stateMachine.ActiveState.UpdateState();
    }

    /// <summary>
    /// Handles all key inputs by the player.
    /// </summary>
    /// <param name="action">The input action of the player. Either press or release.</param>
    /// <param name="key">The key input</param>
    private void KeyHandler(KeyboardAction action, KeyboardKey key) {
        this.stateMachine.ActiveState.HandleKeyEvent(action, key);
    }

    /// <summary>
    /// Proceses the window events.
    /// </summary>
    public void ProcessEvent(GameEvent gameEvent) {
        switch (gameEvent.EventType) {
            case GameEventType.WindowEvent:
                switch (gameEvent.Message) {
                    case "CLOSE_WINDOW":
                        window.CloseWindow();
                        break;
                }
                break;
        }
    }
}