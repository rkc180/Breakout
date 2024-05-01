namespace BreakoutTests.LevelLoadingTests;

using Breakout.Blocks;
using Breakout.LevelLoading;
using Breakout.LevelLoading.LevelCreator;
using DIKUArcade.Entities;
using DIKUArcade.GUI;
using DIKUArcade.Math;

public class LevelCreatorTests {
    private LevelCreator levelCreator = null!;
    private LevelData validLevelData = null!;
    private List<string> mapData = null!;
    private Dictionary<string, string> metaData = null!;
    private Dictionary<string, string> legendData = null!;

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
    public void TestInvalidLevelCreation() {
        Assert.That(levelCreator.CreateLevel(new LevelData()), Is.EqualTo(new EntityContainer<Entity>()));
    }

    [Test]
    public void TestValidLevelCreation() {
        EntityContainer<Entity> entities = levelCreator.CreateLevel(validLevelData);
        Assert.That(entities.CountEntities(), Is.EqualTo(3));
        int i = 0;
        foreach (Block block in entities) {
            Assert.That(block.Shape.Position.Y, Is.EqualTo(0f).Within(0.01f));
            if (i == 0) {
                Assert.Multiple(() => {
                    Assert.That(block, Is.InstanceOf<UnbreakableBlock>());
                    Assert.That(block.Shape.Position.X, Is.EqualTo(0.25f).Within(0.01f));
                });
            }
            if (i == 1) {
                Assert.Multiple(() => {
                    Assert.That(block, Is.InstanceOf<HardenedBlock>());
                    Assert.That(block.Shape.Position.X, Is.EqualTo(0.5f).Within(0.01f));
                    Assert.That(block.PowerUp, Is.True);
                });
            }
            if (i == 2) {
                Assert.Multiple(() => {
                    Assert.That(block, Is.InstanceOf<Block>());
                    Assert.That(block.Shape.Position.X, Is.EqualTo(0.75f).Within(0.01f));
                });
            }
            i++;
        }
    }
}