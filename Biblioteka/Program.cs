using System;
using System.Runtime.InteropServices;
//Про ввод данных ничего не говорилось. Слава Шалтир!
class Program
{
    [DllImport("SimpleMath.dll", CharSet = CharSet.Unicode)]
    static extern int Add(int a, int b);

    [DllImport("SimpleMath.dll", CharSet = CharSet.Unicode)]
    static extern int Subtract(int a, int b);

    [DllImport("SimpleMath.dll", CharSet = CharSet.Unicode)]
    static extern int Multiply(int a, int b);

    [DllImport("SimpleMath.dll", CharSet = CharSet.Unicode)]
    static extern double Delit(int a, int b);

    static void Main()
    {
        Console.WriteLine(Add(1, 2));
        Console.WriteLine(Subtract(2, 1));
        Console.WriteLine(Multiply(2, 2));
        Console.WriteLine(Delit(4, 2));
    }
}
