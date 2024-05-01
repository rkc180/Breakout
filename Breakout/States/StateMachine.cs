namespace Breakout.States;

using Breakout.States.StateSwitching;
using DIKUArcade.Events;
using DIKUArcade.State;

public class StateMachine : IGameEventProcessor {
    private readonly IStateSwitcher stateSwitcher;
    public IGameState ActiveState {
        get; private set;
    }

    public StateMachine() {
        EventBus.GetBus().Subscribe(GameEventType.GameStateEvent, this);
        ActiveState = MainMenu.GetInstance();
        this.stateSwitcher = new StateSwitcher();

    }

    private void SwitchState(GameStateType stateType) {
        this.ActiveState = stateSwitcher.Switch(this.ActiveState, stateType);
    }

    public void ProcessEvent(GameEvent gameEvent) {
        switch (gameEvent.EventType) {
            case GameEventType.GameStateEvent:
                SwitchState(StateTransformer.TransformStringToState(gameEvent.StringArg1));
                break;
        }
    }
}