namespace Breakout.StateMachine;

using DIKUArcade.Input;
using DIKUArcade.State;

public abstract class State : IGameState {
    public abstract void HandleKeyEvent(KeyboardAction action, KeyboardKey key);
    public abstract void RenderState();
    public abstract void ResetState();

    public virtual State SwitchState(State stateToSwtichTo) {
        stateToSwtichTo.ResetState();
        return stateToSwtichTo;
    }

    public virtual void UpdateState() {
    }
}