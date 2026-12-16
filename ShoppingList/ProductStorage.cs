using ShoppingList.Models;
using System.Diagnostics;
using System.Xml.Linq;

namespace ShoppingList
{
    internal class ProductStorage
    {
        private static string path = Path.Combine(FileSystem.AppDataDirectory, "shoppingList.xml");

        public static void CreateFile()
        {
            if (!File.Exists(path))
            {
                XDocument doc = new XDocument(
                    new XElement("Products")
                );

                doc.Save(path);
            }

            Debug.WriteLine(path);
        }

        public static void AddProduct(Product product)
        {
            CreateFile();

            XDocument doc = XDocument.Load(path);

            doc.Root!.Add(
                new XElement("Product",
                    new XElement("ID", product.Id),
                    new XElement("Name", product.ProductName),
                    new XElement("ProductQuantity", product.ProductQuantity),
                    new XElement("ProductQuantityUnit", product.ProductQuantityUnit),
                    new XElement("IsPurchased", product.IsPurchased),
                    new XElement("IsOptional", product.IsOptional),
                    new XElement("CategoryName", product.CategoryName),
                    new XElement("StoreName", product.StoreName)
                )
            );

            doc.Save(path);
        }

        public static void UpdateProduct(Product data)
        {
            CreateFile();

            XDocument doc = XDocument.Load(path);

            foreach (XElement product in doc.Root!.Elements("Product"))
            {
                string productId = product.Element("ID").Value;

                if (productId == data.Id.ToString())
                {
                    product.SetElementValue("ProductQuantity", data.ProductQuantity);
                    product.SetElementValue("IsPurchased", data.IsPurchased);

                    break;
                }
            }

            doc.Save(path);
        }

        public static void DeleteProduct(Guid id)
        {
            CreateFile();

            XDocument doc = XDocument.Load(path);

            foreach (XElement product in doc.Root!.Elements("Product"))
            {
                string productId = product.Element("ID").Value;

                if (productId == id.ToString())
                {
                    product.Remove();
                    break;
                }
            }

            doc.Save(path);
        }

        public static List<Product> GetProducts()
        {
            CreateFile();

            XDocument doc = XDocument.Load(path);
            List<Product> products = new List<Product>();

            foreach (XElement element in doc.Root!.Elements("Product"))
            {
                string id = element.Element("ID")!.Value;
                string name = element.Element("Name")!.Value;
                string productQuantity = element.Element("ProductQuantity")!.Value;
                string productQuantityUnit = element.Element("ProductQuantityUnit")!.Value;
                string isPurchased = element.Element("IsPurchased")!.Value;
                string isOptional = element.Element("IsOptional")!.Value;
                string storeName = element.Element("StoreName")?.Value ?? "Nieprzypisany";

                Product product = new Product(
                    Guid.Parse(id),
                    name,
                    System.Xml.XmlConvert.ToDouble(productQuantity),
                    productQuantityUnit,
                    bool.Parse(isPurchased),
                    isOptional,
                    storeName
                );

                product.CategoryName = element.Element("CategoryName")?.Value ?? "Inne";
                products.Add(product);
            }

            return products;
        }
    }
}
