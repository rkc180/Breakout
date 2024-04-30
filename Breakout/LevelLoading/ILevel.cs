namespace Breakout.LevelLoading;

using Breakout.Blocks;
using Breakout.LevelLoading;
using Breakout.States;
using DIKUArcade.Entities;
using DIKUArcade.Utilities;
using DIKUArcade.Events;

public interface ILevel {
    EntityContainer<Entity> MapEntities { get; }
    void Render();
    void NextLevel();
    bool IsLevelDone();
}