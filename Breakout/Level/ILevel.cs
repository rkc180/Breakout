namespace Breakout.Level;

using DIKUArcade.Entities;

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