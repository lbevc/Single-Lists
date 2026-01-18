using System;
using SingleList;

class Program
{
    static void Main(string[] args)
    {
        var integers = new GenericList<int>();
        integers.AddFront(3);
        integers.AddFront(2);
        integers.AddFront(1);


        Console.WriteLine("Integer list:");
        foreach (var i in integers)
            Console.WriteLine(i);

        Console.WriteLine("---------------");

        var strings = new GenericList<string>();
        strings.AddFront("Iva");
        strings.AddFront("Iva");
        strings.AddFront("Ana");
       

        foreach (var s in strings)
            Console.WriteLine(s);

        Console.ReadKey();
    }
}
