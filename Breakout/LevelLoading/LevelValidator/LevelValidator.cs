namespace Breakout.LevelLoading.LevelValidator;

public class LevelValidator: IValidate
{
    private ValidatorLegend validatorLegend;
    private ValidatorMap validatorMap;
    private ValidatorMetaData validatorMetaData;

    public LevelValidator()
    {
        this.validatorLegend = new ValidatorLegend();
        this.validatorMap = new ValidatorMap();
        this.validatorMetaData = new ValidatorMetaData();
    }

    public bool Validate(LevelData levelData)
    {
        return validatorLegend.Validate(levelData.LegendData) &&
               validatorMap.Validate(levelData.MapData) &&
               validatorMetaData.Validate(levelData.MetaData);
    }
}