using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DZ2
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Задача 1. Выведите на экран информацию о каждом типе данных в виде: Тип данных – максимальное значение – минимальное значение");
            Console.WriteLine($"int: {int.MinValue}, {int.MaxValue}");//int.MinValue и int.MaxValue — это встроенные константы, которые хранят минимальное и максимальное значения для типа int
            Console.WriteLine($"long: {long.MinValue}, {long.MaxValue}");
            Console.WriteLine($"float: {float.MinValue}, {float.MaxValue}");
            Console.WriteLine($"double: {double.MinValue}, {double.MaxValue}");

            Console.WriteLine("Задача 2. Напишите программу, в которой принимаются данные пользователя в виде имени, города, возраста и PIN-кода. Далее сохраните все значение в соответствующей переменной, а затем распечатайте всю информацию в правильном формате.");
            Console.Write("Введите ваше имя: ");
            string name = Console.ReadLine();
            Console.Write("Введите город проживания: ");
            string city = Console.ReadLine();
            Console.Write("Введите возраст: ");
            int age = int.Parse(Console.ReadLine());
            Console.Write("Введите PIN-код: ");
            string pin = Console.ReadLine();
            Console.WriteLine($"Ваши данные: имя -> {name}, город -> {city}, возраст -> {age}, PIN-код -> {pin}");

            Console.WriteLine("Задача 3. Преобразуйте входную строку: строчные буквы замените на заглавные, заглавные – на строчные.");
            Console.Write("Введите строку для преобразования -> ");
            string input = Console.ReadLine();
            string result = ""; //Создаем пустую строку для результата
            foreach (char c in input)//Проходим по каждому символу входной строки
            {
                if (char.IsUpper(c))// Проверяем, является ли символ заглавным, если заглавная, то
                    result += char.ToLower(c);// Преобразуем в строчный и добавляем в result
                else if (char.IsLower(c))
                    result += char.ToUpper(c);// Преобразуем в заглавный и добавляем в result
                else
                    result += c; // Для символов, не являющихся буквами
            }
            Console.WriteLine($"Исходная строка: {input}");
            Console.WriteLine($"Преобразованная строка: {result}");

            Console.WriteLine("Задача 4. Введите строку, введите подстроку. Необходимо найти количество вхождений и вывести на экран.");
            Console.WriteLine("Введите основную строку:");
            string osnStr = Console.ReadLine();
            Console.WriteLine("Введите подстроку:");
            string podStr = Console.ReadLine();
            int count = 0;
            int index = osnStr.IndexOf(podStr);
            while (index != -1) // пока подстрока находится
            {
                count++;
                index = osnStr.IndexOf(podStr, index + podStr.Length);
            }
            Console.WriteLine($"Количество вхождений: {count}");

            Console.WriteLine("Задача 5. Цель этой задачи - определить, сколько бутылок виски беспошлинной торговли вам нужно будет купить, чтобы экономия по сравнению с обычной средней ценой фактически покрыла расходы на ваш отпуск.");
            Console.Write("Введите цену бутылки: ");
            int normPrice = int.Parse(Console.ReadLine());
            Console.Write("Введите цену в Duty Free: ");
            int salePrice = int.Parse(Console.ReadLine());
            Console.Write("Введите стоимость отпуска: ");
            int holidayPrice = int.Parse(Console.ReadLine());
            int savingPerBottle = normPrice - salePrice;
            int res = holidayPrice / savingPerBottle;
            Console.WriteLine($"Необходимо купить {res} бутылок");

            Console.WriteLine("Задача 6.");
            Student[] students = new Student[5];
            students[0] = new Student
            {
                LastName = "Штабровская",
                FirstName = "Анна",
                ID = 1,
                BirthDate = new DateTime(2006, 12, 28),
                Category = 'c',
                DrinkInfo = new Drink { Name = "Шампанское", Alcohol = 12 },
                Volume = 0.6
            };
            students[1] = new Student
            {
                LastName = "Шаповаленко",
                FirstName = "Инесса",
                ID = 2,
                BirthDate = new DateTime(2007, 7, 26),
                Category = 'a',
                DrinkInfo = new Drink { Name = "Водка", Alcohol = 40 },
                Volume = 0.2
            };

            students[2] = new Student
            {
                LastName = "Уразова",
                FirstName = "Арина",
                ID = 3,
                BirthDate = new DateTime(2007, 4, 18),
                Category = 'd',
                DrinkInfo = new Drink { Name = "Вода", Alcohol = 0 },
                Volume = 1.5
            };

            students[3] = new Student
            {
                LastName = "Волкова",
                FirstName = "Дарья",
                ID = 4,
                BirthDate = new DateTime(2007, 1, 30),
                Category = 'b',
                DrinkInfo = new Drink { Name = "Пиво", Alcohol = 4 },
                Volume = 1.5
            };

            students[4] = new Student
            {
                LastName = "Петров",
                FirstName = "Марк",
                ID = 5,
                BirthDate = new DateTime(2007, 2, 20),
                Category = 'c',
                DrinkInfo = new Drink { Name = "Виски", Alcohol = 40 },
                Volume = 0.2
            };
            double totalVolume = 0;   // общий объем жидкости
            double totalAlcohol = 0;  // общий объем спирта
            int countOfAlcoholic = 0;
            foreach (var s in students)
            {
                totalVolume += s.Volume;
                if (s.DrinkInfo.Alcohol != 0)
                {
                    totalAlcohol += s.Volume * (s.DrinkInfo.Alcohol);
                    countOfAlcoholic++;
                }
            }

            Console.WriteLine($"Общий объем выпитой жидкости: {totalVolume} л");
            Console.WriteLine($"Общий объем спирта: {totalAlcohol} л");

            double percentAlcohol = (totalAlcohol / totalVolume);
            Console.WriteLine($"Процент алкоголя в жидкости: {percentAlcohol:F2}%");
        }

    }
}
