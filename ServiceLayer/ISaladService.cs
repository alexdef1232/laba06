using System.Collections.Generic;
using BusinessObjects;

namespace ServiceLayer
{
    public interface ISaladService
    {
        Dictionary<string, List<FoodProduct>> GetCatalog();
        IReadOnlyList<SaladItem> GetSaladItems();
        void AddIngredientToSalad(string productName, double grams);
        void RemoveIngredientAt(int index);
        void ClearSalad();
        double GetTotalCalories();
        double GetTotalWeight();
        List<SaladItem> GetSortedVegetables(bool byWeight, bool descending);
        List<SaladItem> FindVegetablesInCalorieRange(double minCalories, double maxCalories);
        SaladItem GetLowestCalorieItem();
        SaladItem GetHighestCalorieItem();
        void ExportSaladToFile(string filePath);
        void ExportSaladToPdf(string filePath);
    }
}
