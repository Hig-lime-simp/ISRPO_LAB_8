//using MyApp.Models;
namespace ISRPO_LAB_8
{
    //struct Person
    //{
    //    public string name;
    //    public int age;

    //    public void Print()
    //    {
    //        Console.WriteLine($"Mws: {name}  Возраст: {age}");
    //    }
    //}
    struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
    }
    struct Rectangle
    {
        public int Width;
        public int Height;
        public Point Position;

        public Rectangle(int width, int height, Point poz)
        {
            Width = width;
            Height = height;
            Position = poz;
        }
        public void CalculateArea()
        {
            Console.WriteLine($"Площадь прямоугольника {Width * Height}");
        }
        public void CalculatePerimeter()
        {
            Console.WriteLine($"Перимитр прямоугольника {(Width*2) + (Height*2)}");
        }
        public bool ContainsPoint(Point point)
        {
            return point.X >= Position.X && point.X <= Position.X + Width && point.Y >= Position.Y && point.Y <= Position.Y + Height;
        }
        public void Print()
        {
            Console.WriteLine($"Позиция {Position},Ширина {Width}, Высота {Height}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            //Person pers = new Person();
            //Console.WriteLine(pers.Name);

            //pers.Age = 37;

            //pers.Print();

            //var apple = new Product { Name = "Яблоко", Price = 10.5m, Quan = 5 };
            //var banana = new Product { Name = "Банан", Price = 7.2m, Quan = -2 };

            //Console.WriteLine($"{apple.Name} * {apple.Quan} = {apple.Total} Руб.");
            //Console.WriteLine($"{banana.Name} * {banana.Quan} = {banana.Total} Руб.");

            //Hero hero = new Hero("Ривен", 120);
            //Console.WriteLine($"Имя героя: {hero.Name} здоровье героя : {hero.level} Мана: {hero.mana} Статус: {hero.Status}");

            //hero.TakeDamage(50);
            //hero.Heal(30);
            //hero.TakeDamage(200);
            //hero.Heal(50);

            //Car supra = new Car();
            //supra.Brand = "Toyta";
            //supra.Model = "2jz";
            //supra.Year = 1980;
            //supra.Mileage = 2000;
            //supra.Print();

            //Car bmw = new Car();
            //supra.Brand = "m5";
            //supra.Model = "idk";
            //supra.Year = 2007;
            //supra.Mileage = 50;
            //supra.Print();

            //User nikita = new User();
            //nikita.Name = Console.ReadLine();
            //nikita.Email = Console.ReadLine();
            //nikita.isActive = Console.ReadLine();

            //ValueChecker test = new ValueChecker();
            //test.CheckType(32);

            //global::System.Console.WriteLine(); //Ошибка т.к в глобальнои прострастве имен уже существует класс систем! И изходя из ошибки, не имеет нужных методов внутри себя

            Point start = new Point(10, 10);
            Point test = new Point(15, 15);
            Point test2 = new Point(33, 11);
            Rectangle first = new Rectangle(20, 15, start);
            first.CalculateArea();
            first.CalculatePerimeter();
            Console.WriteLine($"Точка внутри прямоугольника {first.ContainsPoint(test)}");
            Console.WriteLine($"Точка внутри прямоугольника {first.ContainsPoint(start)}");
            Console.WriteLine($"Точка внутри прямоугольника {first.ContainsPoint(test2)}");

        }
    }
    //public class System
    //{
    //     int type;
    //}
}
//namespace MyApp.Models
//{
//    internal class User
//    {
//        public string? Name;
//        public string? Email;
//        public string? isActive;

//    }
//}



