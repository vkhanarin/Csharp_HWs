using System;

class Program
{
    static void Main()
    {
        MyList<string> items = new MyList<string>(2);
        items.Add("Меч");
        items.Add("Лук");
        items.Add("Посох");

        Console.WriteLine($"Размер: {items.Size}, ёмкость: {items.Capacity}");

        items.Erase(1);
        items[0] = "Топор";

        for (int i = 0; i < items.Size; i++)
        {
            Console.WriteLine(items[i]);
        }
    }
}
