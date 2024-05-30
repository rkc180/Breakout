namespace Breakout.Level.LevelCreator;

using Breakout.Blocks;
using Breakout.SpecialEffects;
using DIKUArcade.Entities;
using DIKUArcade.Math;
using DIKUArcade.Utilities;

/// <summary>
/// A class for creating levels.
/// </summary>
public class LevelCreator : ILevelCreator {
    /// <summary>
    /// A block factory for creating the specific blocks.
    /// </summary>
    private readonly IBlockFactory blockFactory;

    public LevelCreator() {
        this.blockFactory = new BlockFactory();
    }

    /// <summary>
    /// Creates a level based on the provided level data.
    /// </summary>
    /// <param name="levelData">The data used to create the level.</param>
    /// <returns>The entity container containing the entities of the created level.</returns>
    public EntityContainer<Entity> CreateLevel(LevelData data) {
        EntityContainer<Entity> map = new();
        if (!data.MapData.Any() || !data.MetaData.Any() || !data.LegendData.Any()) {
            return map;
        }
        List<string> mapData = new(data.MapData);
        int mapHeight = data.MapData.Count();
        int mapWidth = mapData[0].Length;

        for (int i = 0; i < mapHeight; i++) {
            for (int j = 0; j < mapWidth; j++) {
                char value = mapData[i][j];

                if (value == '-')
                    continue;

                Vec2F pos = new((float) j / (float) mapWidth, 1.0f - (float) i / (float) mapHeight - 1.0f / mapHeight);
                string image = FileIO.GetProjectPath() + "/Assets/Images/" + data.LegendData[value.ToString()];
                Vec2F extent = new(1.0f / (float) mapWidth, 1.0f / (float) mapHeight);

                map.AddEntity(blockFactory.CreateBlock(pos, extent, image, value, data.MetaData));
            }
        }
        return map;
    }
}
