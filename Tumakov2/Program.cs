using System;
using static Tumakov2.Enum;
using static Tumakov2.Struk;
namespace Tumakov2
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Упражнение 3.1. Создать перечислимый тип данных отображающий виды банковскогосчета (текущий и сберегательный). Создать переменную типа перечисления, присвоить ей значение и вывести это значение на печать.");
            AccountType account = AccountType.Сберегательный;// создаем переменную типа перечисления
            Console.WriteLine($"Тип счета: {account}");

            Console.WriteLine("Упражнение 3.2. Создать структуру данных, которая хранит информацию о банковском счете – его номер, тип и баланс. Создать переменную такого типа, заполнить структуру значениями и напечатать результат.");
            BankAccount accoun = new BankAccount();
            accoun.Number = "123456789";
            accoun.Type = AccountType.Текущий;
            accoun.Balance = 100000.52;
            Console.WriteLine($"Номер счета: {accoun.Number}, Тип: {accoun.Type}, Баланс: {accoun.Balance}");

            Console.WriteLine("Домашняя работа 3.2. Создать перечислимый тип ВУЗ{КГУ, КАИ, КХТИ}. Создать структуру работник с двумя полями: имя, ВУЗ. Заполнить структуру данными и распечатать.");
            Worker employee;
            employee.Name = "Уразова Арина";
            employee.Uni = University.КГУ;
            Console.WriteLine($"Работник: {employee.Name}");
            Console.WriteLine($"Университет: {employee.Uni}");

        }
    }
}
