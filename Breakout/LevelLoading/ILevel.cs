namespace Breakout.LevelLoading;

using Breakout.Blocks;
using Breakout.LevelLoading;
using Breakout.PowerUps;
using Breakout.States;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Utilities;

public interface ILevel {
    EntityContainer<Entity> MapEntities {
        get;
    }
    EntityContainer<PowerUp> PowerUpEntities {
        get;
    }

    void AddTime();

    void Render();
    void NextLevel();
    bool IsLevelDone();
    bool IsTimeOver();
}