using System;
using static Tumakov2.Enum;
namespace Tumakov2
{
    class Struk
    {
        public struct BankAccount // Структура
        {
            public string Number;
            public AccountType Type;
            public double Balance;
        }
        public struct Worker
        {
            public string Name;
            public University Uni;
        }
        struct Drink
        {
            public string Name;      // Название напитка
            public double Alcohol;   // Процент алкоголя
        }
        struct Student
        {
            public string LastName;      // Фамилия
            public string FirstName;     // Имя
            public int ID;              // Идентификатор
            public DateTime BirthDate;   // Дата рождения
            public char Category;        // Категория потребления
            public Drink DrinkInfo;      // Информация о напитке
            public double Volume;        // Объем выпитого
        }
    }
}
