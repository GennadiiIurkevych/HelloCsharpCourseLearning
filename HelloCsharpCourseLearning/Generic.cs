using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HelloCsharpCourseLearning
{
    class Generic
    {
        // Generic-метод Swapз, що міняє місцями два значення
        static void Swap<T>(ref T arg, ref T contrarg)
        {
            /*Чи потрібний цей блок?
                if (arg == null && contrarg == null)  //перевірка на null для захисту від помилок при роботі з типом посилання
                    return;
            */

            // Тимчасова змінна для збереження першого значення
            T exchange = arg;
            arg = contrarg;
            contrarg = exchange;
        }
        static void Main()
        {
            int a = 5, b = 10;
            Console.WriteLine($"До обмiну: a = {a}, b = {b}");
            Swap(ref a, ref b);
            Console.WriteLine($"Пiсля обміну a = {a}, b = {b}");

            string x = "hello", y = "world";
            Console.WriteLine($"До обмiну: x = {x}, y = {y}");
            Swap(ref x, ref y);
            Console.WriteLine($"Пiсля обміну x = {x}, y = {y}");
        }
    }
}
