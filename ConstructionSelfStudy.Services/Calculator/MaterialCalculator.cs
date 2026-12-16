namespace ConstructionSelfStudy.Services.Calculators
{
    public class MaterialCalculator : IMaterialCalculator
    {
        public const double PaintCoveragePerLiter = 10;          
        public const double PrimerCoveragePerLiter = 10;        
        public const double TapeRollLength = 50;                 
        public const decimal TapeRollPrice = 3m;                 

        public const double BricksPerSquareMeter = 52;
        public const double MortarPerSquareMeter = 0.023;        
        public const double CementKgPerCubicMeterMortar = 300;   
        public const double SandPerCubicMeterMortar = 1.2;       
        public const double CementBagKg = 25;

        public const double AdhesiveKgPerSquareMeter = 4;
        public const double AdhesiveBagKg = 25;
        public const double GroutKgPerSquareMeter = 0.5;
        public const double GroutBagKg = 5;

        public const double PaintReserve = 1.10;
        public const double BrickReserve = 1.05;
        public const double TileReserve = 1.10;

        public CalculationResult CalculatePaint(PaintInput input)
        {
            double walls = 2 * (input.Length + input.Width) * input.Height;
            double ceiling = input.IncludeCeiling ? input.Length * input.Width : 0;
            double area = Math.Max(0, walls + ceiling - input.OpeningsArea);

            double paintLiters = RoundUp(area * input.Coats / PaintCoveragePerLiter * PaintReserve);
            double primerLiters = RoundUp(area / PrimerCoveragePerLiter * PaintReserve);
            double tapeMeters = area > 0 ? 2 * (input.Length + input.Width) * 2 : 0;
            double tapeRolls = RoundUp(tapeMeters / TapeRollLength);

            return new CalculationResult
            {
                Title = "Боядисване на стая",
                Area = Math.Round(area, 2),
                Lines =
                {
                    new MaterialLine("Латексова боя", paintLiters, "л", input.PaintPricePerLiter),
                    new MaterialLine("Грунд", primerLiters, "л", input.PrimerPricePerLiter),
                    new MaterialLine("Хартиено тиксо", tapeRolls, "ролки", TapeRollPrice)
                }
            };
        }

        public CalculationResult CalculateBrickWall(BrickWallInput input)
        {
            double area = Math.Max(0, input.Length * input.Height - input.OpeningsArea);

            double bricks = RoundUp(area * BricksPerSquareMeter * BrickReserve);
            double mortar = area * MortarPerSquareMeter;
            double cementBags = RoundUp(mortar * CementKgPerCubicMeterMortar / CementBagKg);
            double sand = RoundUp(mortar * SandPerCubicMeterMortar * 10) / 10; 

            return new CalculationResult
            {
                Title = "Тухлена стена",
                Area = Math.Round(area, 2),
                Lines =
                {
                    new MaterialLine("Тухли 25/12/6,5 см", bricks, "бр.", input.BrickPrice),
                    new MaterialLine("Цимент (чувал 25 кг)", cementBags, "чувала", input.CementBagPrice),
                    new MaterialLine("Пясък", sand, "м³", input.SandPricePerCubicMeter)
                }
            };
        }

        public CalculationResult CalculateTiles(TilesInput input)
        {
            double area = Math.Max(0, input.Length * input.Width);
            double tileArea = input.TileWidthCm * input.TileHeightCm / 10000;

            double tiles = tileArea > 0 ? RoundUp(area * TileReserve / tileArea) : 0;
            decimal pricePerTile = Math.Round((decimal)tileArea * input.TilePricePerSquareMeter, 2);
            double adhesiveBags = RoundUp(area * AdhesiveKgPerSquareMeter / AdhesiveBagKg);
            double groutBags = RoundUp(area * GroutKgPerSquareMeter / GroutBagKg);

            return new CalculationResult
            {
                Title = "Полагане на плочки",
                Area = Math.Round(area, 2),
                Lines =
                {
                    new MaterialLine($"Плочки {input.TileWidthCm}×{input.TileHeightCm} см", tiles, "бр.", pricePerTile),
                    new MaterialLine("Лепило за плочки (чувал 25 кг)", adhesiveBags, "чувала", input.AdhesiveBagPrice),
                    new MaterialLine("Фугираща смес (5 кг)", groutBags, "оп.", input.GroutBagPrice)
                }
            };
        }

        private static double RoundUp(double value) => Math.Ceiling(Math.Round(value, 6));
    }
}