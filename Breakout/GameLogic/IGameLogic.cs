namespace Breakout.GameLogic;

using Breakout.Balls;
using Breakout.Level;
using DIKUArcade.Entities;

interface IGameLogic {
    void Update(ref Player player, ref EntityContainer<Ball> ball, ILevel level);
}