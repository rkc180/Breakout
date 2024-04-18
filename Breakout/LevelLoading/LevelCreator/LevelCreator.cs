namespace Breakout.LevelLoading.LevelCreator;

using DIKUArcade.Entities;
using DIKUArcade.Graphics;
using DIKUArcade.Math;
using DIKUArcade.Utilities;
using Breakout.Blocks;
using Breakout.LevelLoading.LevelValidator;

public class LevelCreator : ILevelCreator<LevelData> {
    private IValidate<LevelData> levelDataValidator;

    public LevelCreator() {
        this.levelDataValidator = new ValidatorLevelData();
    }

    public EntityContainer<Entity> CreateLevel(LevelData data) {
        EntityContainer<Entity> map =  new EntityContainer<Entity>();

        if(!levelDataValidator.Validate(data)) {
            return map;
        }
        
        List<string> mapData = (new List<string>(data.MapData));
        int mapHeight = data.MapData.Count();
        int mapWidth = mapData[0].Length;

        for (int i = 0; i < mapHeight; i++) {
            for (int j = 0; j < mapWidth; j++) {
                char value = mapData[i][j];
                
                if(value == '-') continue;

                Vec2F pos = new Vec2F((float)j/(float)mapWidth, 1.0f-(float)i/(float)mapHeight);
                
                Image image = new Image(FileIO.GetProjectPath() + "/Assets/Images/" + data.LegendData[value]);
                Vec2F extent = new Vec2F(1.0f/(float)mapWidth, -1.0f/(float)mapHeight);
            

                if(data.MetaData.ContainsKey("Hardened") && data.MetaData["Hardened"].Equals(value)) {
                    map.AddEntity(new HardenedBlock(new StationaryShape(pos, extent), image, value));
                }
                else if (data.MetaData.ContainsKey("Unbreakable") && data.MetaData["Unbreakable"].Equals(value)) {
                    map.AddEntity(new UnbreakableBlock(new StationaryShape(pos, extent), image, value));
                }
                else {
                    map.AddEntity(new Block(new StationaryShape(pos, extent), image, value));
                }

            }
        }
        Console.WriteLine("Blocks in map: " + map.CountEntities());
        Console.WriteLine("Level created");

        // Loop til PowerUp
        foreach (Block block in map) {
            if(data.MetaData.ContainsKey("PowerUp") && data.MetaData["PowerUp"].Equals(block.Value)) {
                block.AddPowerUp();
            }
        }
        return map;
    }
} 