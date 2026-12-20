using BusinessObjects.BusinessRules;
namespace BusinessObjects
{
    public abstract class FoodProduct : BusinessObject
    {
        public string Name { get; set; }
        public double Calories { get; set; } 
        protected FoodProduct(string name, double calories)
        {
            Name = name?.Trim() ?? string.Empty;
            Calories = calories;

            AddRule(new NotEmptyRule(nameof(Name), "Название ингредиента не должно быть пустым."));
            AddRule(new NumberRangeRule(nameof(Calories), 0, false, "Калорийность не может быть меньше нуля."));
        }
        public abstract string Describe();
        public override string ToString() => Describe();
    }
}
