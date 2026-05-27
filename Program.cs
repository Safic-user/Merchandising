using System;

namespace Merchandising
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Введите наименование продукта");
                string name = Console.ReadLine();

                Console.WriteLine("Введите производителя продукта");
                string manufacturer = Console.ReadLine();

                Console.WriteLine("Введите дату изготовления продукта");
                DateTime dateCreated = DateTime.Parse(Console.ReadLine());

                Console.WriteLine("Введите срок годности продукта в количестве дней");
                int expirationDate = int.Parse(Console.ReadLine());

                Console.WriteLine("Введите стоимость продукта");
                decimal price = decimal.Parse(Console.ReadLine());
                price = Math.Round(price, 2);

                if (expirationDate <=0 || price <=0) throw new Exception("Стоимость или срок годности не могут быть отрицательными!");

                Product product = new Product(name, manufacturer, price, expirationDate, dateCreated);
                Console.WriteLine(product);
            }
            catch (FormatException)
            {
                Console.WriteLine("Были введены некорректные данные.");
            }
            catch (Exception  ex) 
            {  
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
