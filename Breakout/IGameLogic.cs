namespace Breakout;

using Breakout.Balls;
using Breakout.LevelLoading;
using DIKUArcade.Entities;

interface IGameLogic {
    void Update(ref Player player, ref EntityContainer<Ball> ball, ILevel level);
}