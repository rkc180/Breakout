namespace Breakout;

using System;
using System.Collections.Generic;
using System.IO;
using Breakout.LevelLoading.LevelLoader;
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
    private Player player;
    private LevelLoader levelLoader;
    private EntityContainer<Entity> mapBlocks;

    public Game(WindowArgs windowArgs) : base(windowArgs) {
        this.player = new Player(new Image(Path.Combine("Assets", "Images", "player.png")));
        this.levelLoader = new LevelLoader();

        this.window.SetKeyEventHandler(KeyHandler);
        EventBus.GetBus().InitializeEventBus(new List<GameEventType> { GameEventType.WindowEvent, GameEventType.PlayerEvent });
        EventBus.GetBus().Subscribe(GameEventType.WindowEvent, this);
        EventBus.GetBus().Subscribe(GameEventType.PlayerEvent, this.player);
        this.mapBlocks = this.levelLoader.LoadLevel("level3.txt");
    }

    public override void Render() {
        this.player.RenderEntity();
        this.mapBlocks.RenderEntities();
    }

    public override void Update() {
        EventBus.GetBus().ProcessEventsSequentially();
        this.player.Move();
    }

    private void KeyHandler(KeyboardAction action, KeyboardKey key) {
        switch (action) {
            case KeyboardAction.KeyPress:
                this.KeyPress(key);
                break;
            case KeyboardAction.KeyRelease:
                this.KeyRelease(key);
                break;
        }
    }

    private void KeyPress(KeyboardKey key) {
        switch (key) {
            case KeyboardKey.Escape:
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.WindowEvent,
                    Message = "CLOSE_WINDOW",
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