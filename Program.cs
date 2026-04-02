using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("1. Тема 1");
                Console.WriteLine("2. Тема 2");
                Console.WriteLine("3. Тема 3");
                Console.WriteLine("0. Выход");

                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var myRect = new Rectangle(10, 10, 5, 10);
                        Console.WriteLine($"Координаты левого верхнего угла ({myRect.X}, {myRect.Y})");
                        Console.WriteLine($"Площадь: {myRect.Area}");
                        Console.WriteLine($"Периметр: {myRect.Perimeter}");

                        try
                        {
                            myRect.Width = -5;
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Ошибка: {ex.Message}");
                        }
                        break;
                    case "2":
                        try
                        {
                            Console.Write("Наименование: ");
                            var name = Console.ReadLine();

                            Console.Write("Производитель: ");
                            var manufacturer = Console.ReadLine();

                            Console.Write("Цена: ");
                            var price = Convert.ToDecimal(Console.ReadLine());

                            Console.Write("Срок годности (в днях): ");
                            var expirationDays = Convert.ToInt32(Console.ReadLine());

                            var productionDate = DateTime.Now;

                            var myProduct = new Product(name, manufacturer, price, productionDate, expirationDays);
                            Console.WriteLine("\nРезультат:");
                            Console.WriteLine(myProduct.ToString());
                        }
                        catch (Exception ex) 
                        {
                            Console.WriteLine($"Ошибка при создании товара: {ex.Message}");
                        }
                        break;
                    case "3":
                        try
                        {
                            Console.Write("Наименование: ");
                            var name = Console.ReadLine();

                            Console.Write("Производитель: ");
                            var manufacturer = Console.ReadLine();

                            Console.Write("Базовая цена: ");
                            var price = Convert.ToDecimal(Console.ReadLine());

                            Console.Write("Срок годности (в днях): ");
                            var expirationDays = Convert.ToInt32(Console.ReadLine());

                            Console.Write("Размер скидки (%): ");
                            var discount = Convert.ToDecimal(Console.ReadLine());

                            var productionDate = DateTime.Now;

                            var promoProduct = new DiscountedProduct(name, manufacturer, price, productionDate, expirationDays, discount);

                            Console.WriteLine("\nРезультат:");
                            Console.WriteLine(promoProduct.ToString()); 
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Ошибка при создании товара: {ex.Message}");
                        }
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    


                }
               
           
        }
    }

    public class Rectangle
    {
        public double X { get; set; }
        public double Y { get; set; }

        private double _width;

        public double Width
        {
            get { return _width; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Ширина не может быть отрицательной");
                }

                _width = value;
            }
        }

        private double _height;

        public double Height
        {
            get { return _height; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Высота не может быть отрицательной");
                }
                _height = value;
            }
        }

        public double Area => Width * Height;
        public double Perimeter => (Width + Height) * 2;

        public Rectangle(double x, double y, double width, double height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }
    }

    public class Product
    {
        private decimal _price;
        private int _expirationDays;
        private DateTime _productionDate;
        public string Name {  get; set; }
        public string Manufacturer { get; set; }

        public decimal Price
        {
            get { return _price; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Цена не может быть отрицательной");
                }

                _price = value;
            }
        }

        public int ExpirationDays
        {
            get { return _expirationDays; }

            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Срок годности не может быть отрицательным");
                }
                _expirationDays = value;
            }
        }

        public DateTime ProductionDate
        {
            get { return _productionDate; }

            set
            {
                if (value > DateTime.Now)
                {
                    throw new ArgumentException("Дата производства не может быть в будущем");
                }

                _productionDate = value;
            }
        }

        public DateTime ValidUntil => ProductionDate.AddDays(ExpirationDays);

        public Product (string name, string manufacturer, decimal price, DateTime productionDate, int expirationDays)
        {
            Name = name;
            Manufacturer = manufacturer;
            Price = price;
            ProductionDate = productionDate;    
            ExpirationDays = expirationDays;
        }

        public override string ToString()
        {
            return $"Товар: {Name}, \nПроизводитель: {Manufacturer}, \nЦена: {Price} руб., \nГоден до: {ValidUntil:dd.MM.yyyy}";
        }
    }

    public class DiscountedProduct : Product
        {
            private decimal _discount;

            public decimal Discount
            {
                get { return _discount; }

                set
                {
                    if (value < 0 || value > 100)
                    {
                        throw new ArgumentException("Скидка на может быть меньше 0 и больше 100");
                    }
                    _discount = value;
                }
            }

            public decimal DiscountedPrice => Price - Price * (_discount / 100);

            public DiscountedProduct(string name, string manufacturer, decimal price, DateTime productionDate, int expirationDays, decimal discount)
                : base(name, manufacturer, price, productionDate, expirationDays)
            {
                Discount = discount;
            }
            public override string ToString()
            {
                return $"{base.ToString()}, \nСкидка: {Discount}%, \nАкционная цена: {DiscountedPrice:F2} руб.\n";
            }
        }
    }
}
