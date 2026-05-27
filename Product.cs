using System;

namespace Merchandising
{
    public class Product
    {
        public string NameProduct { get; set; }
        public string Manufacturer { get; set; }
        public decimal Price { get; set; }
        public int ProductExpirationDate { get; set; }
        public DateTime DateCreated { get; set; }

        public Product(string NameProduct, string Manufacturer, decimal Price, int ProductExpirationDate, DateTime DateCreated)
        {
            this.NameProduct = NameProduct;
            this.Manufacturer = Manufacturer;
            this.Price = Price;
            this.ProductExpirationDate = ProductExpirationDate;
            this.DateCreated = DateCreated;
        }

        public override string ToString()
        {
            return $"Продукт - {NameProduct} произведен {Manufacturer}. Дата изготовления - {DateCreated:d}, срок годности - {ProductExpirationDate} дней, цена {Price:F2} руб.";
        }
    }
}
