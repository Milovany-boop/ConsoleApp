using System;
using System.Collections.Generic;
using System.Globalization;

class Vtoroe
{
    static void Main()
    {
        string[] stroki = Console.ReadLine().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        Stack<double> sborka = new Stack<double>();
        bool oshibka = false;

        foreach (string x in stroki)
        {
            if (double.TryParse(x, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
            {
                sborka.Push(num);
            }
            else
            {
                if (sborka.Count < 2)
                {
                    oshibka = true;
                    break;
                }

                double b = sborka.Pop();
                double a = sborka.Pop();

                if (x == "+") sborka.Push(a + b);
                else if (x == "-") sborka.Push(a - b);
                else if (x == "*") sborka.Push(a * b);
                else if (x == "/") sborka.Push(a / b);
                else if (x == "^") sborka.Push(Math.Pow(a, b));
                else
                {
                    oshibka = true;
                    break;
                }
            }
        }

        if (oshibka || sborka.Count != 1)
            Console.WriteLine("NULL");
        else
            Console.WriteLine(sborka.Pop());
    }
}