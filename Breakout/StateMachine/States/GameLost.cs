namespace Breakout.StateMachine.States;

using Breakout.StateMachine;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Input;
using DIKUArcade.Math;

/// <summary>
/// A class representing the state of the game when the player has lost.
/// </summary>
public class GameLost : State {
    private static GameLost instance = null!;
    private Entity backGroundImage = null!;
    private Text[] menuButtons = null!;
    private int activeMenuButton;
    private const int MAXMENUBUTTONS = 2;
    private Text showState = null!;

    /// <summary>
    /// A singleton instance of GameLost.
    /// </summary>
    /// <returns>The instance of GameLost</returns>
    public static GameLost GetInstance() {
        if (GameLost.instance == null) {
            GameLost.instance = new GameLost();
            GameLost.instance.ResetState();
        }
        return GameLost.instance;
    }

    /// <summary>
    /// Reset the state.
    /// </summary>
    public override void ResetState() {
        backGroundImage = new Entity(
            new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(1.0f, 1.0f)),
            new Image("Assets/Images/SpaceBackground.png")
        );
        menuButtons = new Text[MAXMENUBUTTONS] {
            new("Main Menu", new Vec2F(0.38f, 0.1f), new Vec2F(0.4f, 0.5f)),
            new("Quit", new Vec2F(0.36f, 0.0f), new Vec2F(0.4f, 0.5f))
        };
        this.activeMenuButton = 0;
        this.showState = new Text("GAME LOST!", new Vec2F((500 - 200) / (2.0f * 500.0f), 0.43f), new Vec2F(0.4f, 0.5f));
        this.showState.SetColor(new Vec3F(0.66f, 0.66f, 0.66f));
    }

    /// <summary>
    /// Render the state.
    /// </summary>
    public override void RenderState() {
        backGroundImage.RenderEntity();
        foreach (Text button in menuButtons) {
            button.RenderText();
            button.SetColor(new Vec3F(0.66f, 0.66f, 0.66f));
        }
        showState.RenderText();
        menuButtons[activeMenuButton].SetColor(new Vec3F(1.0f, 1.0f, 1.0f));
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
        }
    }

    /// <summary>
    /// Handles all key presses by the player.
    /// </summary>
    /// <param name="KeyboardKey">The key input.</param>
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

    /// <summary>
    /// Press the active button.
    /// </summary>
    /// <param name="activeButton">The button to activate</param>
    private static void ActivateButton(int activeButton) {
        switch (activeButton) {
            case 0: // Back to Main Menu
                EventBus.GetBus().RegisterEvent(new GameEvent {
                    EventType = GameEventType.GameStateEvent,
                    Message = "CHANGE_STATE",
                    StringArg1 = "MAIN_MENU"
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