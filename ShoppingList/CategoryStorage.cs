using ShoppingList.Models;
using System.Diagnostics;
using System.Xml.Linq;

namespace ShoppingList
{
    internal class CategoryStorage
    {
        private static string path = Path.Combine(FileSystem.AppDataDirectory, "categories.xml");

        public static void CreateFile()
        {
            if (!File.Exists(path))
            {
                XDocument doc = new XDocument(
                    new XElement("Categories",
                        new XElement("Category", "Inne"),
                        new XElement("Category", "Nabiał"),
                        new XElement("Category", "Mięsne"),
                        new XElement("Category", "Owoce"),
                        new XElement("Category", "Warzywa"),
                        new XElement("Category", "Elektronika"),
                        new XElement("Category", "Chemia")
                    )
                );

                doc.Save(path);
            }

            Debug.WriteLine(path);
        }

        public static void AddCategory(string categoryName)
        {
            CreateFile();

            XDocument doc = XDocument.Load(path);
            doc.Root!.Add(new XElement("Category", categoryName));

            doc.Save(path);
        }

        public static List<Category> GetCategories()
        {
            CreateFile();

            XDocument doc = XDocument.Load(path);
            List<Category> categories = new List<Category>();

            foreach (XElement element in doc.Root!.Elements("Category"))
            {
                categories.Add(new Category(element.Value));
            }

            return categories;
        }
    }
}
