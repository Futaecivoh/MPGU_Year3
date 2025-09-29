using System;

namespace Composition
{
    class Program
    {
        static void Main()
        {
            var g1 = new Bank("УткаБанк", 0);
            g1.AddClient(new Client("Марк", 12456, 700.5f, 2));
            g1.AddClient(new Client("Аркаша", 2354123, 2, 5));

            var g2 = new Bank("АркашаБанк", 0);
            g2.AddClient(new Client("Сыниха", 54125, 521, 6));

            var banks = new Bank[] { g1, g2 };

            foreach (var bank in banks)
            {
                Console.WriteLine(bank);
                for (int i = 0; i < bank.GetClientsCount(); i++)
                {
                    Console.WriteLine($"  {bank.GetClient(i)}");
                }
                Console.WriteLine();
            }
        }
    }
}
