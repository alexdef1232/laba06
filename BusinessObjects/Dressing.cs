namespace BusinessObjects
{ 
    public class Dressing : FoodProduct
    {
        public virtual string Kind => "Заправка";

        public Dressing(string name, double calories) : base(name, calories) { }

        public override string Describe() => $"{Kind}: {Name} ({Calories} ккал/100г)";
    }
    public class Oil : Dressing
    {
        public override string Kind => "Масло";
        public Oil(string name, double calories) : base(name, calories) { }
    }
    public class Sauce : Dressing
    {
        public override string Kind => "Соус";
        public Sauce(string name, double calories) : base(name, calories) { }
    }
}
