using System;

class Program
{
    static void Main()
    {
        string x1 = Console.ReadLine();
        string x2 = Console.ReadLine();

        char[] arr1 = x1.ToCharArray();
        char[] arr2 = x2.ToCharArray();

        Array.Sort(arr1);
        Array.Sort(arr2);

        string res1 = new string(arr1);
        string res2 = new string(arr2);
        
        if (res1 == res2)
        {
            Console.WriteLine("YES");
        }
        else
        {
            Console.WriteLine("NO");
        }
    }
}