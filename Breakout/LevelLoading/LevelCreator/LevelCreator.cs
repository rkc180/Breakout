namespace Breakout.LevelLoading.LevelCreator;

using Breakout.Blocks;
using Breakout.LevelLoading.LevelValidator;
using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;
using DIKUArcade.Utilities;

public class LevelCreator : ILevelCreator<LevelData> {
    private IValidate<LevelData> levelDataValidator;
    private IBlockFactory blockFactory;

    public LevelCreator() {
        this.levelDataValidator = new ValidatorLevelData();
        this.blockFactory = new BlockFactory();
    }

    public EntityContainer<Entity> CreateLevel(LevelData data) {
        EntityContainer<Entity> map = new EntityContainer<Entity>();

        if (!levelDataValidator.Validate(data)) {
            return map;
        }

        List<string> mapData = new List<string>(data.MapData);
        int mapHeight = data.MapData.Count();
        int mapWidth = mapData[0].Length;

        for (int i = 0; i < mapHeight; i++) {
            for (int j = 0; j < mapWidth; j++) {
                char value = mapData[i][j];

                if (value == '-')
                    continue;


                Vec2F pos = new Vec2F((float) j / (float) mapWidth, 1.0f - (float) i / (float) mapHeight - 1.0f / mapHeight);
                string image = FileIO.GetProjectPath() + "/Assets/Images/" + data.LegendData[value.ToString()];
                Vec2F extent = new Vec2F(1.0f / (float) mapWidth, 1.0f / (float) mapHeight);

                map.AddEntity(blockFactory.CreateBlock(pos, extent, image, value, data.MetaData));
            }
        }
        Console.WriteLine("Blocks in map: " + map.CountEntities());
        Console.WriteLine("Level created");

        foreach (Block block in map) {
            if (data.MetaData.ContainsKey("PowerUp") && data.MetaData["PowerUp"].Equals(block.Value.ToString())) {
                block.AddPowerUp();
            }
        }
        return map;
    }
}