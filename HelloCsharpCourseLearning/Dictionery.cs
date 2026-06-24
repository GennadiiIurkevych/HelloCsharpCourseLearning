using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace HelloCsharpCourseLearning
{
    internal class Dictionery
    {
        static void Main(string[] args)
        {
            //List<int> myList = new List<int>();

            //myList.Add(1);
            //myList.Add(2);
            //myList.Add(3);

            //Console.WriteLine(c);

            //List<int> myAnotherList = new List<int>();

            //myAnotherList.Add(4);
            //myAnotherList.Add(5);
            //myAnotherList.Add(6);
            //myAnotherList.AddRange(myList);


            //Console.WriteLine(string.Join(", ", myAnotherList));

            string text = "apple banana apple cherry banana apple";

            string[] words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            Dictionary<string, int> wordCount = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        }
    }
}
