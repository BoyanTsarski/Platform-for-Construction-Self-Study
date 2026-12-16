namespace ConstructionSelfStudy.Services.Calculators
{
    public interface IMaterialCalculator
    {
        CalculationResult CalculatePaint(PaintInput input);
        CalculationResult CalculateBrickWall(BrickWallInput input);
        CalculationResult CalculateTiles(TilesInput input);
    }
}