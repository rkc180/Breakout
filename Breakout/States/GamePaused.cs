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

public class GamePaused : IGameState {
    private static GamePaused instance = null!;
    private Entity backGroundImage = null!;
    private Text[] menuButtons = null!;
    private int activeMenuButton;
    private const int maxMenuButtons = 2;
    private Text showState = null!;


    public static GamePaused GetInstance() {
        if (GamePaused.instance == null) {
            GamePaused.instance = new GamePaused();
            GamePaused.instance.ResetState();
        }
        return GamePaused.instance;
    }

    public void ResetState() {
        backGroundImage = new Entity(
            new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(1.0f, 1.0f)),
            new Image("Assets/Images/SpaceBackground.png")
        );
        menuButtons = new Text[maxMenuButtons] {
            new Text("Continue", new Vec2F(0.38f, 0.1f), new Vec2F(0.4f, 0.5f)),
            new Text("Main Menu", new Vec2F(0.36f, 0.0f), new Vec2F(0.4f, 0.5f))
        };
        this.activeMenuButton = 0;
        this.showState = new Text("GAME PAUSED", new Vec2F((500 - 200) / (2.0f * 500.0f), 0.43f), new Vec2F(0.4f, 0.5f));
        this.showState.SetColor(new Vec3F(0.66f, 0.66f, 0.66f));
    }

    public void UpdateState() {}

    public void RenderState() {
        backGroundImage.RenderEntity();
        foreach (Text button in menuButtons) {
            button.RenderText();
            button.SetColor(new Vec3F(0.66f, 0.66f, 0.66f));
        }
        showState.RenderText();
        menuButtons[activeMenuButton].SetColor(new Vec3F(1.0f, 1.0f, 1.0f));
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

    public void KeyPress(KeyboardKey keyboardKey) {
        switch (keyboardKey) {
            case KeyboardKey.Down:
                if (activeMenuButton == 1) {
                    break;
                } else {
                    activeMenuButton++;
                }
                break;
            case KeyboardKey.Up:
                if (activeMenuButton == 0) {
                    break;
                } else {
                    activeMenuButton--;
                }
                break;
            case KeyboardKey.Enter:
                this.ActivateButton(activeMenuButton);
                break;
        }
    }

    public void KeyRelease(KeyboardKey keyboardKey) {}

    public void ActivateButton(int activeButton) {
        switch (activeButton) {
            case 0: // Continue Game
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.GameStateEvent,
                    Message = "CHANGE_STATE",
                    StringArg1 = "GAME_RUNNING"
                });
                break;
            case 1: // Back to Main Menu
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.GameStateEvent,
                    Message = "CHANGE_STATE",
                    StringArg1 = "MAIN_MENU"
                });
                break;
        }
    }
}