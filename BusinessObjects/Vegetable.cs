namespace BusinessObjects
{
    public class Vegetable : FoodProduct
    {
        public virtual string Kind => "Овощ";
        public Vegetable(string name, double calories) : base(name, calories) { }
        public override string Describe() => $"{Kind}: {Name} ({Calories} ккал/100г)";
    }
    public class RootVegetable : Vegetable
    {
        public override string Kind => "Корневой овощ";
        public RootVegetable(string name, double calories) : base(name, calories) { }
    }
    public class FruitVegetable : Vegetable
    {
        public override string Kind => "Плодовый овощ";
        public FruitVegetable(string name, double calories) : base(name, calories) { }
    }
    public class LeafyVegetable : Vegetable
    {
        public override string Kind => "Лиственный овощ";
        public LeafyVegetable(string name, double calories) : base(name, calories) { }
    }
}
