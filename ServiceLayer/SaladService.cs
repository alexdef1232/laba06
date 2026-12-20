using System.Collections.Generic;
using BusinessObjects;
using DataObjects;

namespace ServiceLayer
{
    public class SaladService : ISaladService
    {
        private readonly IIngredientDao _ingredientDao;
        private readonly ISaladDao _saladDao;
        private readonly Salad _currentSalad;
        public SaladService()
        {
            _ingredientDao = new XmlIngredientDao("ingredients.xml");
            _saladDao = new XmlSaladDao();
            _currentSalad = new Salad();
        }
        public Dictionary<string, List<FoodProduct>> GetCatalog()
        {
            return _ingredientDao.GetAllCategorizedProducts();
        }

        public IReadOnlyList<SaladItem> GetSaladItems()
        {
            return _currentSalad.Items;
        }

        public void AddIngredientToSalad(string productName, double grams)
        {
            FoodProduct product = _ingredientDao.GetProductByName(productName);
            if (product != null)
            {
                _currentSalad.Add(product, grams);
            }
        }
        public void RemoveIngredientAt(int index)
        {
            _currentSalad.RemoveAt(index);
        }

        public void ClearSalad()
        {
            _currentSalad.Clear();
        }

        public double GetTotalCalories() => _currentSalad.TotalCalories();

        public double GetTotalWeight() => _currentSalad.TotalWeight();

        public List<SaladItem> GetSortedVegetables(bool byWeight, bool descending)
        {
            return byWeight
                ? _currentSalad.SortVegetablesByWeight(descending)
                : _currentSalad.SortVegetablesByCalories(descending);
        }

        public List<SaladItem> FindVegetablesInCalorieRange(double minCalories, double maxCalories)
        {
            return _currentSalad.FilterVegetablesByCalories(minCalories, maxCalories);
        }

        public SaladItem GetLowestCalorieItem() => _currentSalad.FindLowestCalorieProduct();

        public SaladItem GetHighestCalorieItem() => _currentSalad.FindHighestCalorieProduct();

        public void ExportSaladToFile(string filePath)
        {
            _saladDao.SaveSaladReport(_currentSalad, filePath);
        }
        public void ExportSaladToPdf(string filePath)
        {
            _saladDao.SaveSaladPdfReport(_currentSalad, filePath);
        }
    }
}
