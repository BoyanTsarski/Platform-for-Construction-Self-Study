namespace ConstructionSelfStudy.Services.Calculators
{
    public record MaterialLine(string Name, double Quantity, string Unit, decimal UnitPrice)
    {
        public decimal Total => Math.Round((decimal)Quantity * UnitPrice, 2);
    }

    public class CalculationResult
    {
        public string Title { get; init; } = string.Empty;
        public double Area { get; init; }
        public List<MaterialLine> Lines { get; init; } = new();
        public decimal TotalPrice => Lines.Sum(l => l.Total);
    }

    public record PaintInput(
        double Length, double Width, double Height, double OpeningsArea,
        bool IncludeCeiling, int Coats,
        decimal PaintPricePerLiter, decimal PrimerPricePerLiter);

    public record BrickWallInput(
        double Length, double Height, double OpeningsArea,
        decimal BrickPrice, decimal CementBagPrice, decimal SandPricePerCubicMeter);

    public record TilesInput(
        double Length, double Width, double TileWidthCm, double TileHeightCm,
        decimal TilePricePerSquareMeter, decimal AdhesiveBagPrice, decimal GroutBagPrice);
}