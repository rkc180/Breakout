namespace Breakout.States;

using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Input;
using DIKUArcade.Math;
using DIKUArcade.State;
using DIKUArcade.Timers;

public class GamePaused : State {
    private static GamePaused instance = null!;
    private Entity backGroundImage = null!;
    private Text[] menuButtons = null!;
    private int activeMenuButton;
    private const int MAXMENUBUTTONS = 2;
    private Text showState = null!;


    public static GamePaused GetInstance() {
        if (GamePaused.instance == null) {
            GamePaused.instance = new GamePaused();
            GamePaused.instance.ResetState();
        }
        return GamePaused.instance;
    }

    public override void ResetState() {
        backGroundImage = new Entity(
            new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(1.0f, 1.0f)),
            new Image("Assets/Images/SpaceBackground.png")
        );
        menuButtons = new Text[MAXMENUBUTTONS] {
            new("Continue", new Vec2F(0.38f, 0.1f), new Vec2F(0.4f, 0.5f)),
            new("Main Menu", new Vec2F(0.36f, 0.0f), new Vec2F(0.4f, 0.5f))
        };
        this.activeMenuButton = 0;
        this.showState = new Text("GAME PAUSED", new Vec2F((500 - 200) / (2.0f * 500.0f), 0.43f), new Vec2F(0.4f, 0.5f));
        this.showState.SetColor(new Vec3F(0.66f, 0.66f, 0.66f));
    }

    public override void UpdateState() {
    }

    public override void RenderState() {
        backGroundImage.RenderEntity();
        foreach (Text button in menuButtons) {
            button.RenderText();
            button.SetColor(new Vec3F(0.66f, 0.66f, 0.66f));
        }
        showState.RenderText();
        menuButtons[activeMenuButton].SetColor(new Vec3F(1.0f, 1.0f, 1.0f));
    }

    public override void HandleKeyEvent(KeyboardAction action, KeyboardKey key) {
        switch (action) {
            case KeyboardAction.KeyPress:
                this.KeyPress(key);
                break;
            case KeyboardAction.KeyRelease:
                KeyRelease(key);
                break;
        }
    }

    private void KeyPress(KeyboardKey keyboardKey) {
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
                ActivateButton(activeMenuButton);
                break;
        }
    }

    private static void KeyRelease(KeyboardKey keyboardKey) {
    }

    private static void ActivateButton(int activeButton) {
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

    public override State SwitchState(State stateToSwtichTo) {
        if (stateToSwtichTo is not GameRunning) {
            stateToSwtichTo.ResetState();
        }
        StaticTimer.ResumeTimer();
        return stateToSwtichTo;
    }
}