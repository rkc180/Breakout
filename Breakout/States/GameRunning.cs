namespace Breakout.States;
using System;
using System.Collections.Generic;
using System.IO;
using DIKUArcade;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.GUI;
using DIKUArcade.Input;
using DIKUArcade.Math;
using DIKUArcade.Physics;
using DIKUArcade.State;
using DIKUArcade.Timers;
using Breakout.LevelLoading;
using Breakout.Balls;
using Breakout.Blocks;

public class GameRunning : IGameState {
    private static GameRunning instance = null!;
    private Entity backGroundImage = null!;
    private Player player = null!;
    private ILevel level = null!;
    private EntityContainer<Ball> balls = null!;
    private IGameLogic gameLogic = null!;

    public static GameRunning GetInstance() {
        if (GameRunning.instance == null) {
            GameRunning.instance = new GameRunning();
            GameRunning.instance.ResetState();
        }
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

    public void ResetState() {
        backGroundImage = new Entity(
            new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(1.0f, 1.0f)),
            new Image("Assets/Images/SpaceBackground.png")
        );
        this.player = new Player(new Image(Path.Combine("Assets", "Images", "player.png")));
        this.balls = new EntityContainer<Ball>();
        this.balls.AddEntity(new Ball(new Image("Assets/Images/ball.png")));
        EventBus.GetBus().Subscribe(GameEventType.PlayerEvent, this.player);
        this.level = new Level();
        this.gameLogic = new GameLogic();
    }

    public void UpdateState() {
        gameLogic.Update(ref this.player, ref this.balls, this.level);
    }

    public void RenderState() {
        this.backGroundImage.RenderEntity();
        this.player.RenderEntity();
        this.level.Render();
        this.balls.RenderEntities();
    }

    public void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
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