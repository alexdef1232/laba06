using System.Collections.Generic;
using BusinessObjects;
namespace DataObjects
{
    public interface IIngredientDao
    {
        Dictionary<string, List<FoodProduct>> GetAllCategorizedProducts();
        List<FoodProduct> GetProductsByCategory(string categoryName);
        FoodProduct GetProductByName(string name);
    }
}
