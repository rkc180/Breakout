namespace Breakout.Level;

using Breakout.Blocks;
using Breakout.SpecialEffects;
using Breakout.States;
using DIKUArcade.Entities;
using DIKUArcade.Events;
using DIKUArcade.Utilities;

public interface ILevel {
    EntityContainer<Entity> MapEntities {
        get;
    }
    EntityContainer<Entity> SpecialEffectEntities {
        get;
    }

    void AddTime();
    void RemoveTime();

    void Render();
    void NextLevel();
    bool IsLevelDone();
    bool IsTimeOver();
}