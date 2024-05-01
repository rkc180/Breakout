namespace Breakout.States.StateSwitching;

using Breakout.States;
using DIKUArcade.State;

interface IStateSwitcher {
    IGameState Switch(IGameState currentState, GameStateType newState);
}