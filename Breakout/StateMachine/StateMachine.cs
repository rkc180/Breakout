namespace Breakout.StateMachine;

using Breakout.StateMachine.States;
using DIKUArcade.Events;
using DIKUArcade.State;

/// <summary>
/// A class containing the current state.
/// </summary>
public class StateMachine : IGameEventProcessor {
    private Dictionary<GameStateType, State> stateMap;
    public State ActiveState {
        get; private set;
    }

    public StateMachine() {
        EventBus.GetBus().Subscribe(GameEventType.GameStateEvent, this);
        this.stateMap = new();
        ActiveState = MainMenu.GetInstance();
    }

    /// <summary>
    /// Switches the current state to a new state.
    /// </summary>
    /// <param name="stateType">The new state to switch to.</param>
    private void SwitchState(GameStateType stateType) {
        this.ActiveState = ActiveState.SwitchState(stateMap[stateType]);
    }

    /// <summary>
    /// Adds a state to the StateMachine
    /// </summary>
    /// <param name="stateType">The type of the state to add</param>
    public void AddState(GameStateType stateType, State state) {
        stateMap.Add(stateType, state);
    }

    /// <summary>
    /// Processes GameStateEvents.
    /// </summary>
    public void ProcessEvent(GameEvent gameEvent) {
        switch (gameEvent.EventType) {
            case GameEventType.GameStateEvent:
                SwitchState(StateTransformer.TransformStringToState(gameEvent.StringArg1));
                break;
        }
    }
}