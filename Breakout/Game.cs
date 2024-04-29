namespace Breakout;

using System;
using System.Collections.Generic;
using System.IO;
using Breakout.LevelLoading.LevelLoader;
using Breakout.States;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using DIKUArcade.Math;
using DIKUArcade.Physics;
using DIKUArcade.Timers;

public class Game : DIKUGame, IGameEventProcessor {
    private StateMachine stateMachine;

    public Game(WindowArgs windowArgs) : base(windowArgs) {
        this.window.SetKeyEventHandler(KeyHandler);
        EventBus.GetBus().InitializeEventBus(new List<GameEventType> { GameEventType.WindowEvent, GameEventType.PlayerEvent, GameEventType.GameStateEvent });
        EventBus.GetBus().Subscribe(GameEventType.WindowEvent, this);
        this.stateMachine = new StateMachine();
    }

    public override void Render() {
        this.stateMachine.ActiveState.RenderState();
    }

    public override void Update() {
        EventBus.GetBus().ProcessEventsSequentially();
        this.stateMachine.ActiveState.UpdateState();
    }

    private void KeyHandler(KeyboardAction action, KeyboardKey key) {
        this.stateMachine.ActiveState.HandleKeyEvent(action, key);
    }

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