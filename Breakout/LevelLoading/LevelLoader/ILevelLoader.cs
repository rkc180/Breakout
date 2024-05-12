namespace Breakout.LevelLoading.LevelLoader;

using DIKUArcade.Entities;

interface ILevelLoader {
    EntityContainer<Entity> LoadLevel(string fileName);

    LevelData LoadLevelData(string fileName);
}

