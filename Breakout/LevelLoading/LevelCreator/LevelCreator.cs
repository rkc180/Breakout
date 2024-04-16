namespace Breakout.LevelLoading.LevelCreator;

using DIKUArcade.Entities;

public class LevelCreator : ILevelCreator {

    public LevelCreator() {}

    public EntityContainer<Entity> CreateLevel(LevelData data) {
        return new EntityContainer<Entity>();
    }
} 