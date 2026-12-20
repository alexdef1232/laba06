using System;
using System.Collections.Generic;
using System.Linq;

namespace BusinessObjects
{
    public class Salad : BusinessObject
    {
        private readonly List<SaladItem> _items = new List<SaladItem>();
        public IReadOnlyList<SaladItem> Items => _items;

        public void Add(FoodProduct product, double grams)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));
            if (!product.IsValid())
                throw new ArgumentException(string.Join("; ", product.Errors));
            var item = new SaladItem(product, grams);
            if (!item.IsValid())
                throw new ArgumentException(string.Join("; ", item.Errors));
            var existing = _items.FirstOrDefault(x =>
                x.Product.Name.Equals(product.Name, StringComparison.OrdinalIgnoreCase) &&
                x.Product.GetType() == product.GetType());
            if (existing != null)
            {
                existing.Grams += grams;
                if (!existing.IsValid())
                    throw new ArgumentException(string.Join("; ", existing.Errors));
            }
            else
            {
                _items.Add(item);
            }
        }
        public void RemoveAt(int index)
        {
            if (index >= 0 && index < _items.Count)
                _items.RemoveAt(index);
        }
        public void Clear() => _items.Clear();
        public double TotalCalories() => _items.Sum(item => item.TotalCalories);
        public double TotalWeight() => _items.Sum(item => item.Grams);
        public IEnumerable<SaladItem> Vegetables() => _items.Where(item => item.Product is Vegetable);
        public List<SaladItem> SortVegetablesByCalories(bool descending = false)
        {
            var query = Vegetables();
            return (descending
                ? query.OrderByDescending(item => item.Product.Calories)
                : query.OrderBy(item => item.Product.Calories)).ToList();
        }
        public List<SaladItem> SortVegetablesByWeight(bool descending = false)
        {
            var query = Vegetables();
            return (descending
                ? query.OrderByDescending(item => item.Grams)
                : query.OrderBy(item => item.Grams)).ToList();
        }
        public List<SaladItem> FilterVegetablesByCalories(double low, double high)
        {
            if (double.IsNaN(low) || double.IsInfinity(low) || double.IsNaN(high) || double.IsInfinity(high))
                throw new ArgumentException("Границы калорийности должны быть конечными числами.");

            if (low > high)
                throw new ArgumentException("Нижняя граница калорийности не может быть больше верхней.");

            return Vegetables()
                .Where(item => item.Product.Calories >= low && item.Product.Calories <= high)
                .ToList();
        }
        public SaladItem FindLowestCalorieProduct()
        {
            if (_items.Count == 0) return null;
            return _items.OrderBy(item => item.Product.Calories).First();
        }
        public SaladItem FindHighestCalorieProduct()
        {
            if (_items.Count == 0) return null;
            return _items.OrderByDescending(item => item.Product.Calories).First();
        }
    }
}
