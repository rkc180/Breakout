namespace Breakout.StateMachine;

using Breakout.StateMachine.States;
using DIKUArcade.Events;
using DIKUArcade.State;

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

    private void SwitchState(GameStateType stateType) {
        this.ActiveState = ActiveState.SwitchState(stateMap[stateType]);
    }

    public void AddState(GameStateType stateType, State state) {
        stateMap.Add(stateType, state);
    }

    public void ProcessEvent(GameEvent gameEvent) {
        switch (gameEvent.EventType) {
            case GameEventType.GameStateEvent:
                SwitchState(StateTransformer.TransformStringToState(gameEvent.StringArg1));
                break;
        }
    }
}