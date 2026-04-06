using System;

class Program
{
    static void Main()
    {
        double resurs = 100; 
        double maxPribil = 0;
        double luchsheX = 0;

        
        for (double x = 0; x <= resurs; x++)
        {
            double y = resurs - x; 

            double pribil = 0;
            double ostatok = resurs;

            // 4 года
            for (int god = 1; god <= 4; god++)
            {
                x = Math.Min(x, ostatok);
                y = ostatok - x;

                pribil += 2 * x + 3 * y;     
                ostatok = 0.6 * x + 0.2 * y; 
            }

            if (pribil > maxPribil)
            {
                maxPribil = pribil;
                luchsheX = x;
            }
        }

        Console.WriteLine("Максимальная прибыль: " + maxPribil);
        Console.WriteLine("Лучше вложить в А в 1-й год: " + luchsheX);
    }
}