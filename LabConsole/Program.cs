using System;
using System.Text;
using LabLibrary;

namespace LabConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ ===");
                Console.WriteLine("1. Завдання 2: Ієрархія класів Animal -> Fish, Bird");
                Console.WriteLine("2. Завдання 3: Клас натуральних дробів Fraction");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть пункт: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        DemoAnimals();
                        break;
                    case "2":
                        DemoFractions();
                        break;
                    case "0":
                        Console.WriteLine("Роботу завершено.");
                        return;
                    default:
                        Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                        break;
                }
            }
        }

        static void DemoAnimals()
        {
            Console.WriteLine("\n--- 1. Конструктори та виклик базового конструктора ---");
            Fish defaultFish = new Fish();
            Fish oceanFish = new Fish(2, 3.5, "Самка", true);
            Fish copiedFish = new Fish(oceanFish);

            Bird defaultBird = new Bird();
            Bird flyingBird = new Bird(1, 0.4, "Самець", true);
            Bird flightlessBird = new Bird(5, 18.0, false);
            Bird copiedBird = new Bird(flightlessBird);

            Console.WriteLine("\n--- 2. Зміна властивостей ---");
            defaultFish.SetWaterType(true);
            defaultFish.ChangeAge(1);
            defaultFish.ChangeWeight(0.8);

            flightlessBird.ChangeGender("Самка");
            flightlessBird.ToggleCanFly();

            Console.WriteLine("\n--- 3. Масив об'єктів похідних класів і ShowInfo() ---");
            Animal[] animals = new Animal[]
            {
                defaultFish,
                oceanFish,
                copiedFish,
                defaultBird,
                flyingBird,
                flightlessBird,
                copiedBird
            };

            foreach (Animal animal in animals)
            {
                animal.ShowInfo();
            }

            Console.WriteLine("\n--- 4. Порівняння об'єктів ---");
            Console.WriteLine($"oceanFish.Equals(copiedFish): {oceanFish.Equals(copiedFish)}");
            Console.WriteLine($"oceanFish.Equals(defaultFish): {oceanFish.Equals(defaultFish)}");
            Console.WriteLine($"flyingBird.CompareTo(flightlessBird): {flyingBird.CompareTo(flightlessBird)}");
            Console.WriteLine($"flightlessBird.CompareTo(flyingBird): {flightlessBird.CompareTo(flyingBird)}");
        }

        static void DemoFractions()
        {
            Console.WriteLine("\n--- 1. Конструктори та ToString() ---");
            Fraction f0 = new Fraction();              // 0/1
            Fraction fInt = new Fraction(7);           // 7/1
            Fraction f1 = new Fraction(24, 110);       // скоротиться до 12/55
            Fraction f2 = new Fraction(3, 4);          // 3/4
            Fraction fCopy = new Fraction(f1);         // копія 12/55

            Console.WriteLine($"f0 (за замовчуванням): {f0}");
            Console.WriteLine($"fInt (ціле 7): {fInt}");
            Console.WriteLine($"f1 (24/110 після скорочення): {f1}");
            Console.WriteLine($"f2: {f2}");
            Console.WriteLine($"fCopy (копія f1): {fCopy}");

            Console.WriteLine("\n--- 2. Унарні операції +, - ---");
            Console.WriteLine($"+f2 = {+f2}");
            Console.WriteLine($"-f2 = {-f2}");

            Console.WriteLine("\n--- 3. Бінарні арифметичні операції +, -, *, / ---");
            Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
            Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
            Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
            Console.WriteLine($"{f1} / {f2} = {f1 / f2}");

            Console.WriteLine("\n--- 4. Оператори порівняння >, >=, <=, ==, != ---");
            Console.WriteLine($"{f1} > {f2}: {f1 > f2}");
            Console.WriteLine($"{f1} >= {f2}: {f1 >= f2}");
            Console.WriteLine($"{f1} <= {f2}: {f1 <= f2}");
            Console.WriteLine($"{f1} == {fCopy}: {f1 == fCopy}");
            Console.WriteLine($"{f1} != {f2}: {f1 != f2}");

            Console.WriteLine("\n--- 5. Приведення типу до double ---");
            double dec1 = (double)f1;
            double dec2 = (double)f2;
            Console.WriteLine($"(double)({f1}) = {dec1:F4}");
            Console.WriteLine($"(double)({f2}) = {dec2:F4}");
        }
    }
}