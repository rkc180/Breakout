namespace Breakout.StateMachine;

using DIKUArcade.Input;
using DIKUArcade.State;

/// <summary>
/// An abstract class representing a state in the game.
/// </summary>
public abstract class State : IGameState {
    /// <summary>
    /// Handles all key inputs by the player.
    /// </summary>
    /// <param name="action">The input action of the player. Either press or release.</param>
    /// <param name="key">The key input</param>
    public abstract void HandleKeyEvent(KeyboardAction action, KeyboardKey key);

    /// <summary>
    /// Render the current state.
    /// </summary>
    public abstract void RenderState();

    /// <summary>
    /// Reset the state.
    /// </summary>
    public abstract void ResetState();

    /// <summary>
    /// Switches the current state to a new state.
    /// </summary>
    /// <param name="stateToSwitchTo">The new state to switch to.</param>
    public virtual State SwitchState(State stateToSwitchTo) {
        stateToSwitchTo.ResetState();
        return stateToSwitchTo;
    }

    /// <summary>
    /// Updates the current state.
    /// </summary>
    public virtual void UpdateState() {
    }
}