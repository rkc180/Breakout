namespace BreakoutTests.LevelLoadingTests;

using Breakout.Blocks;
using Breakout.LevelLoading;
using Breakout.LevelLoading.LevelCreator;
using DIKUArcade.Entities;
using DIKUArcade.GUI;
using DIKUArcade.Math;
using NuGet.Frameworks;

public class LevelCreatorTests {
    private LevelCreator levelCreator;
    private LevelData validLevelData;
    private List<string> mapData;
    private Dictionary<string, string> metaData;
    private Dictionary<string, string> legendData;

    [SetUp]
    public void Setup() {
        Window.CreateOpenGLContext();
        string imagePath = "../../../Breakout/Assets/Images/";
        this.levelCreator = new LevelCreator();
        this.mapData = new List<string> { "-uhn" };
        this.metaData = new Dictionary<string, string> { { "Hardened", "h" }, { "Unbreakable", "u" }, { "PowerUp", "h" } };
        this.legendData = new Dictionary<string, string> { { "u", imagePath + "green-block.png" }, { "h", imagePath + "green-block.png" }, { "n", imagePath + "green-block.png" } };
        this.validLevelData = new LevelData(mapData, metaData, legendData);
    }

    [Test]
    public void TestInvalidLevelData() {
        Assert.That(levelCreator.CreateLevel(new LevelData(new List<string>(), metaData, legendData)), Is.EqualTo(new EntityContainer<Entity>()));
    }

    [Test]
    public void TestValidLevelData() {
        EntityContainer<Entity> entities = levelCreator.CreateLevel(validLevelData);
        Assert.That(entities.CountEntities(), Is.EqualTo(3));
        int i = 0;
        foreach (Block block in entities) {
            if (i == 0) {
                Assert.Multiple(() => {
                    Assert.That(block, Is.InstanceOf<UnbreakableBlock>());
                    Assert.That(block.Shape.Position.GetHashCode(), Is.EqualTo(new Vec2F(0.25f, 1.0f).GetHashCode()));
                });
            }
            if (i == 1) {
                Assert.Multiple(() => {
                    Assert.That(block, Is.InstanceOf<HardenedBlock>());
                    Assert.That(block.Shape.Position.GetHashCode(), Is.EqualTo(new Vec2F(0.5f, 1.0f).GetHashCode()));
                    Assert.That(block.PowerUp, Is.True);
                });
            }
            if (i == 2) {
                Assert.Multiple(() => {
                    Assert.That(block, Is.InstanceOf<Block>());
                    Assert.That(block.Shape.Position.GetHashCode(), Is.EqualTo(new Vec2F(0.75f, 1.0f).GetHashCode()));
                });
            }
            i++;
        }
    }
}