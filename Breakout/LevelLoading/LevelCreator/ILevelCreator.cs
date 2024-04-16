namespace Breakout.LevelLoading.LevelCreator;

using DIKUArcade.Entities;

interface ILevelCreator {
    EntityContainer<Entity> CreateLevel(LevelData obj);
}