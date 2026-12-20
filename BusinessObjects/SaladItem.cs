using BusinessObjects.BusinessRules;

namespace BusinessObjects
{
    public class SaladItem : BusinessObject
    {
        public FoodProduct Product { get; set; }
        public double Grams { get; set; }
        public double TotalCalories => Product != null ? Product.Calories * Grams / 100.0 : 0;
        public SaladItem(FoodProduct product, double grams)
        {
            Product = product ?? throw new ArgumentNullException(nameof(product));
            Grams = grams;
        AddRule(new NumberRangeRule(nameof(Grams), 0, true, "Масса ингредиента (в граммах) должна быть больше нуля."));
        }
        public override string ToString() => $"{Product.Describe()} — {Grams:F1} г ({TotalCalories:F1} ккал)";
    }
}

