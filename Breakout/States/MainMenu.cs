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

public class MainMenu : IGameState {
    private static MainMenu instance = null!;
    private Entity backGroundImage = null!;
    private Text[] menuButtons = null!;
    private int activeMenuButton;
    private const int maxMenuButtons = 2;

    public static MainMenu GetInstance() {
        if (MainMenu.instance == null) {
            MainMenu.instance = new MainMenu();
            MainMenu.instance.ResetState();
        }
        return MainMenu.instance;
    }

    public void ResetState() {
        backGroundImage = new Entity( // Add background
            new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(1.0f, 1.0f)),
            new Image("Assets/Images/BreakoutTitleScreen.png")
        );
        menuButtons = new Text[maxMenuButtons] { // Add menubuttons
            new Text("New Game", new Vec2F(0.36f, 0.1f), new Vec2F(0.4f, 0.5f)),
            new Text("Quit", new Vec2F(0.43f, 0.0f), new Vec2F(0.4f, 0.5f))
        };
        activeMenuButton = 0;
    }

    public void UpdateState() {}

    public void RenderState() {
        backGroundImage.RenderEntity();
        foreach (Text button in menuButtons) {
            button.RenderText();
            button.SetColor(new Vec3F(0.66f, 0.66f, 0.66f));
        }
        menuButtons[activeMenuButton].SetColor(new Vec3F(1.0f, 1.0f, 1.0f));
    }

    public void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        switch (action) {
            case KeyboardAction.KeyPress:
                KeyPress(key);
                break;
            case KeyboardAction.KeyRelease:
                KeyRelease(key);
                break;
        }
    }

    public void KeyPress(KeyboardKey key) {
        switch (key) {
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

    public void KeyRelease(KeyboardKey key) {}

    public void ActivateButton(int activeButton) {
        switch (activeButton) {
            case 0: // New Game
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.GameStateEvent,
                    Message = "CHANGE_STATE",
                    StringArg1 = "GAME_RUNNING"
                });
                break;
            case 1: // Quit Game
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.WindowEvent,
                    Message = "CLOSE_WINDOW"
                });
                break;
        }
    }
}