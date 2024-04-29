namespace Breakout.States.StateSwitching;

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
using Breakout.States;

public class StateSwitcher : IStateSwitcher {

    public StateSwitcher() {}

    public IGameState Switch(IGameState currentState, GameStateType newState) {
        switch (newState) {
            case GameStateType.GameRunning when currentState == GamePaused.GetInstance():
                return GameRunning.GetInstance();
            case GameStateType.GameRunning:
                GameRunning.GetInstance().ResetState();
                return GameRunning.GetInstance();
            case GameStateType.GamePaused when currentState == GameRunning.GetInstance():
                GamePaused.GetInstance().ResetState();
                return GamePaused.GetInstance();
            case GameStateType.MainMenu:
                MainMenu.GetInstance().ResetState();
                return MainMenu.GetInstance();
            default:
                MainMenu.GetInstance().ResetState();
                return MainMenu.GetInstance();
        }
    }
}