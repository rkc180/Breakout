namespace Breakout.LevelLoading.LevelCreator;

using DIKUArcade.Entities;

interface ILevelCreator<T> {
    EntityContainer<Entity> CreateLevel(T obj);
}