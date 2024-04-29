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
using Breakout.States.StateSwitching;

public class StateMachine : IGameEventProcessor {
    private IStateSwitcher stateSwitcher;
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