namespace Breakout.LevelLoading.LevelLoader;

interface ILevelLoader {
    EntityContainer<Entity> LoadLevel(string fileName);
}

