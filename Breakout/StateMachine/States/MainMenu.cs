namespace Breakout.StateMachine.States;

using Breakout.StateMachine;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Graphics;
using DIKUArcade.Input;
using DIKUArcade.Math;
using DIKUArcade.State;

/// <summary>
/// A class representing the state of the game when the player is in the main menu.
/// </summary>
public class MainMenu : State {
    private static MainMenu instance = null!;
    private Entity backGroundImage = null!;
    private Text[] menuButtons = null!;
    private int activeMenuButton;
    private const int MAXMENUBUTTONS = 2;

    /// <summary>
    /// A singleton instance of MainMenu.
    /// </summary>
    /// <returns>The instance of MainMenu</returns>
    public static MainMenu GetInstance() {
        if (MainMenu.instance == null) {
            MainMenu.instance = new MainMenu();
            MainMenu.instance.ResetState();
        }
        return MainMenu.instance;
    }

    /// <summary>
    /// Reset the state.
    /// </summary>
    public override void ResetState() {
        backGroundImage = new Entity( // Add background
            new StationaryShape(new Vec2F(0.0f, 0.0f), new Vec2F(1.0f, 1.0f)),
            new Image("Assets/Images/BreakoutTitleScreen.png")
        );
        menuButtons = new Text[MAXMENUBUTTONS] { // Add menubuttons
            new("New Game", new Vec2F(0.36f, 0.1f), new Vec2F(0.4f, 0.5f)),
            new("Quit", new Vec2F(0.43f, 0.0f), new Vec2F(0.4f, 0.5f))
        };
        activeMenuButton = 0;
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
                KeyPress(key);
                break;
        }
    }

    /// <summary>
    /// Handles all key presses by the player.
    /// </summary>
    /// <param name="KeyboardKey">The key input.</param>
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
                ActivateButton(activeMenuButton);
                break;
        }
    }

    /// <summary>
    /// Press the active button.
    /// </summary>
    /// <param name="activeButton">The button to activate</param>
    public static void ActivateButton(int activeButton) {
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