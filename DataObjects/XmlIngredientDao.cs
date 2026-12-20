using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using BusinessObjects;

namespace DataObjects
{
    public class XmlIngredientDao : IIngredientDao
    {
        private readonly string _xmlFilePath;

        public XmlIngredientDao(string xmlFilePath = "ingredients.xml")
        {
            _xmlFilePath = xmlFilePath;
            EnsureDefaultXmlExists();
        }
        private void EnsureDefaultXmlExists()
        {
            if (File.Exists(_xmlFilePath)) return;

            var doc = new XDocument(
                new XElement("Ingredients",
                    new XElement("Category", new XAttribute("name", "Корневые овощи"),
                        new XElement("Product", new XAttribute("type", "RootVegetable"),
                            new XElement("Name", "Морковь"),
                            new XElement("Calories", "37")),
                        new XElement("Product", new XAttribute("type", "RootVegetable"),
                            new XElement("Name", "Редис"),
                            new XElement("Calories", "20")),
                        new XElement("Product", new XAttribute("type", "RootVegetable"),
                            new XElement("Name", "Свёкла"),
                            new XElement("Calories", "43"))
                    ),
                    new XElement("Category", new XAttribute("name", "Плодовые овощи"),
                        new XElement("Product", new XAttribute("type", "FruitVegetable"),
                            new XElement("Name", "Помидор"),
                            new XElement("Calories", "25")),
                        new XElement("Product", new XAttribute("type", "FruitVegetable"),
                            new XElement("Name", "Огурец"),
                            new XElement("Calories", "20")),
                        new XElement("Product", new XAttribute("type", "FruitVegetable"),
                            new XElement("Name", "Перец болгарский"),
                            new XElement("Calories", "27"))
                    ),
                    new XElement("Category", new XAttribute("name", "Лиственные овощи"),
                        new XElement("Product", new XAttribute("type", "LeafyVegetable"),
                            new XElement("Name", "Листья салата"),
                            new XElement("Calories", "17")),
                        new XElement("Product", new XAttribute("type", "LeafyVegetable"),
                            new XElement("Name", "Шпинат"),
                            new XElement("Calories", "23")),
                        new XElement("Product", new XAttribute("type", "LeafyVegetable"),
                            new XElement("Name", "Капуста пекинская"),
                            new XElement("Calories", "16"))
                    ),
                    new XElement("Category", new XAttribute("name", "Заправки, масла и соусы"),
                        new XElement("Product", new XAttribute("type", "Oil"),
                            new XElement("Name", "Оливковое масло"),
                            new XElement("Calories", "927")),
                        new XElement("Product", new XAttribute("type", "Sauce"),
                            new XElement("Name", "Соус Песто"),
                            new XElement("Calories", "450")),
                        new XElement("Product", new XAttribute("type", "Sauce"),
                            new XElement("Name", "Соевый соус"),
                            new XElement("Calories", "51")),
                        new XElement("Product", new XAttribute("type", "Dressing"),
                            new XElement("Name", "Лимонный сок"),
                            new XElement("Calories", "22"))
                    )
                )
            );

            doc.Save(_xmlFilePath);
        }

        private FoodProduct CreateProductFromXml(XElement prodElem)
        {
            string type = prodElem.Attribute("type")?.Value ?? "Vegetable";
            string name = prodElem.Element("Name")?.Value ?? "Без названия";
            string calRaw = (prodElem.Element("Calories")?.Value ?? "0").Replace(',', '.');
            double calories = double.Parse(calRaw, CultureInfo.InvariantCulture);

            switch (type)
            {
                case "Vegetable": return new Vegetable(name, calories);
                case "RootVegetable": return new RootVegetable(name, calories);
                case "FruitVegetable": return new FruitVegetable(name, calories);
                case "LeafyVegetable": return new LeafyVegetable(name, calories);
                case "Oil": return new Oil(name, calories);
                case "Sauce": return new Sauce(name, calories);
                case "Dressing": return new Dressing(name, calories);
                default: return new Vegetable(name, calories);
            }
        }

        public Dictionary<string, List<FoodProduct>> GetAllCategorizedProducts()
        {
            var result = new Dictionary<string, List<FoodProduct>>();
            XDocument doc = XDocument.Load(_xmlFilePath);

            foreach (var catElem in doc.Descendants("Category"))
            {
                string categoryName = catElem.Attribute("name")?.Value ?? "Прочее";
                var products = catElem.Elements("Product")
                                      .Select(CreateProductFromXml)
                                      .ToList();
                result[categoryName] = products;
            }

            return result;
        }

        public List<FoodProduct> GetProductsByCategory(string categoryName)
        {
            var all = GetAllCategorizedProducts();
            return all.ContainsKey(categoryName) ? all[categoryName] : new List<FoodProduct>();
        }

        public FoodProduct GetProductByName(string name)
        {
            return GetAllCategorizedProducts()
                .Values
                .SelectMany(list => list)
                .FirstOrDefault(p => p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
