using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace HelloCsharpCourseLearning
{
    internal class Training
    {
        //Без обмеження — НЕ скомпілюється:
        //public T Max<T>(T a, T b)
        //{
        //    return a > b ? a : b; // оператор > не визначений для T
        //}
        // З обмеженням — компілятор знає, що T можна порівнювати:
        //static T Max<T>(T a, T b) where T : IComparable<T>
        //{
        //    return a.CompareTo(b) > 0 ? a : b;
        //}
        //static void Main()
        //{
            //    Dictionary<string, int> ages = new Dictionary<string, int>();

            //    // Додавання елементів
            //    ages.Add("Іван", 25);
            //    ages.Add("Марія", 30);
            //    ages["Олег"] = 28; // Альтернативний спосіб додавання/оновлення

            //    // Отримання значення за ключем
            //    Console.WriteLine($"Вік Марії: {ages["Марія"]}");

            //    // Перевірка наявності ключа
            //    //if (ages.ContainsKey("Іван")
            //    //    Console.WriteLine("Іван є у словнику.");

            //    //Альтернативний варіан замість if, так як тут одна умова:
            //    Console.WriteLine(ages.ContainsKey("Андрій") ? "Андрій є у словнику." : "Андрія немає у словнику.");

            //    ages.Remove("Олег");

            //    Console.WriteLine("\nСписок усіх людей:");
            //    foreach (var pair in ages)
            //        Console.WriteLine($"{pair.Key} — {pair.Value} років");

            //    //if (ages.TryGetValue("Олег", out int age))
            //    //    Console.WriteLine($"Вік Олега: {age}");
            //    //else
            //    //    Console.WriteLine("Олега немає у словнику.");

            //    //ages.Add("Олег", 32);
            //    Console.WriteLine(ages.TryGetValue("Олег", out int age) ? $"Вік Олега {age} років." : " Олега немає у словнику.");
            //}

            //// Створення HashSet з початковими значеннями
            //HashSet<string> fruits = new HashSet<string>
            //{
            //    "Apple",
            //    "Banana",
            //    "Orange"
            //};

            //// Додавання елементів
            //bool added = fruits.Add("Mango"); // true
            //Console.WriteLine(added);

            //bool duplicate = fruits.Add("Apple"); // false (дублікат)
            //Console.WriteLine(duplicate);

            //foreach (var item in fruits)
            //{
            //    Console.WriteLine($"\n{item}");
            //}


            //// Перевірка наявності
            ////if (fruits.Contains("Banana"))

            ////    Console.WriteLine("Banana є в наборi.");

            //Console.WriteLine(fruits.Contains("Banana") ? "Banana є в наборi." : "Banana немає в наборi.");

            //// Видалення
            //fruits.Remove("Banana");

            //Console.WriteLine(fruits.Contains("Banana") ? "Banana є в наборi." : "Banana немає в наборi.");

            //// Об’єднання з іншим набором
            //HashSet<string> tropical = new HashSet<string> { "Mango", "Pineapple" };
            //fruits.UnionWith(tropical);

            //// Вивід елементів
            //Console.WriteLine("Елементи HashSet:");
            //foreach (var item in fruits)
            //{
            //    Console.WriteLine(item);
            //}

            //// Кількість елементів
            //Console.WriteLine($"Кiлькiсть: {fruits.Count}");

            // Без обмеження — НЕ скомпілюється:

            //Console.WriteLine(Max(8, 12));
            //Console.WriteLine(Max("apple", "banana"));
        //}
    }
}
