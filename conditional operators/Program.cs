using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conditional_operators
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Завдання: Перевірити, чи є введене число додатним, від'ємним або нулем.
            Console.Write("Введіть число: ");
            int number = int.Parse(Console.ReadLine());

            if (number > 0)
            {
                Console.WriteLine("Число додатне.");
            }
            else if (number < 0)
            {
                Console.WriteLine("Число від'ємне.");
            }
            else
            {
                Console.WriteLine("Число дорівнює нулю.");
            }

            //Чи рік є високосним
            Console.Write("Введіть рік: ");
             int year = int.Parse(Console.ReadLine());
                if ((year % 4 == 0 && year % 100 != 0) || (year % 400 == 0))
                {
                    Console.WriteLine("Рік є високосним.");
                }
                else
                {
                    Console.WriteLine("Рік не є високосним.");
                }
            //Програма на податок з доходу
            Console.Write("Введіть ваш дохід: ");
            double income = double.Parse(Console.ReadLine());
            double taxRate;
            if (income <= 10000)
            {
                taxRate = 0.1; 
            }
            else if (income <= 50000)
            {
                taxRate = 0.2; 
            }
            else
            {
                taxRate = 0.3; 
            }
            double tax = income * taxRate;
            Console.WriteLine($"Сума податку: {tax}");
            //Чи символ є голосною літерою
            Console.Write("Введіть символ: ");
            char character = Console.ReadLine()[0];
            if ("aeiouAEIOU".IndexOf(character) >= 0)
            {
                Console.WriteLine("Символ є голосною літерою.");
            }
            else
            {
                Console.WriteLine("Символ не є голосною літерою.");
            }
           //Програма для визначення найбільшого з трьох чисел
            Console.Write("Введіть перше число: ");
            int num1 = int.Parse(Console.ReadLine());
            Console.Write("Введіть друге число: ");
            int num2 = int.Parse(Console.ReadLine());
            Console.Write("Введіть третє число: ");
            int num3 = int.Parse(Console.ReadLine());
            int largest;
            if (num1 >= num2 && num1 >= num3)
            {
                largest = num1;
            }
            else if (num2 >= num1 && num2 >= num3)
            {
                largest = num2;
            }
            else
            {
                largest = num3;
            }
            Console.WriteLine($"Найбільше число: {largest}");
            //Чи задана кількість років є  підлітковим віком
            Console.Write("Введіть вік: ");
            int age = int.Parse(Console.ReadLine());
            if (age >= 12 && age <= 18)
            {
                Console.WriteLine("Вік є підлітковим.");
            }
            else
            {
                Console.WriteLine("Вік не є підлітковим.");
            }
            //Чи парне чи непарне число та чи ділиться на 3
            Console.Write("Введіть число: ");
            int num = int.Parse(Console.ReadLine());
            if (num % 2 == 0)
            {
                Console.WriteLine("Число парне.");
            }
            else
            {
                Console.WriteLine("Число непарне.");
            }
            if (num % 3 == 0)
            {
                Console.WriteLine("Число ділиться на 3.");
            }
            else
            {
                Console.WriteLine("Число не ділиться на 3.");
            }
            //Яка сторона трикутника найдовша
            Console.Write("Введіть довжину першої сторони трикутника: ");
            double side1 = double.Parse(Console.ReadLine());
            Console.Write("Введіть довжину другої сторони трикутника: ");
            double side2 = double.Parse(Console.ReadLine());
            Console.Write("Введіть довжину третьої сторони трикутника: ");
            double side3 = double.Parse(Console.ReadLine());
            double longestSide;
            if (side1 >= side2 && side1 >= side3)
            {
                longestSide = side1;
            }
            else if (side2 >= side1 && side2 >= side3)
            {
                longestSide = side2;
            }
            else
            {
                longestSide = side3;
            }
            Console.WriteLine($"Найдовша сторона трикутника: {longestSide}");



        }
    }
}
