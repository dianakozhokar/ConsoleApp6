using System;

namespace ConsoleApp6
{
    class Car
    {
      
        public string Name { get; set; }
        public string Color { get; set; }
        public double Price { get; set; }
        public const string CompanyName = "AutoGroup";

        
        public Car()
        {
            Name = "Невідомо";
            Color = "Без кольору";
            Price = 0;
        }

        
        public Car(string name, string color, double price)
        {
            Name = name;
            Color = color;
            Price = price;
        }

        
        public void Input()
        {
            Console.Write("Назва: ");
            Name = Console.ReadLine();
            Console.Write("Колір: ");
            Color = Console.ReadLine();
            Console.Write("Ціна: ");
            Price = double.Parse(Console.ReadLine());
        }

        
        public void Print()
        {
            Console.WriteLine($"Назва: {Name}, Колір: {Color}, Ціна: {Price:F2}, Виробник: {CompanyName}");
        }

        
        public void ChangePrice(double x)
        {
            Price -= Price * (x / 100);
        }

        
        public string PrintInfo()
        {
            return $"[{Name}] - {Color}, {Price:F2} грн ({CompanyName})";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            Car[] cars = new Car[3];
            for (int i = 0; i < cars.Length; i++)
            {
                Console.WriteLine($"\nВведення даних про авто №{i + 1}:");
                cars[i] = new Car();
                cars[i].Input();
            }

            
            Console.WriteLine("\n--- Після зниження ціни на 10% ---");
            foreach (Car car in cars)
            {
                car.ChangePrice(10);
                car.Print();
            }

            
            Console.Write("\nВведіть новий колір для білих авто: ");
            string newColor = Console.ReadLine();

            foreach (Car car in cars)
            {
                if (car.Color.ToLower() == "white" || car.Color.ToLower() == "білий")
                    car.Color = newColor;
            }

            
            Console.WriteLine("\n--- Оновлені дані про авто ---");
            foreach (Car car in cars)
            {
                Console.WriteLine(car.PrintInfo());
            }
        }
    }
}