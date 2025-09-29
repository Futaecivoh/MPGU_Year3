using System;

class Car
{
    public string Brand { get; private set; }
    public string Model { get; private set; }
    public int Mileage { get; private set; }

    public Car(string brand, string model, int mileage = 0)
    {
        Brand = brand;
        Model = model;
        Mileage = mileage;
    }

    public void Drive(int distance)
    {
        if (distance > 0)
        {
            Mileage += distance;
            Console.WriteLine($"{Brand} {Model} проехал {distance} км.");
        }
        else
        {
            Console.WriteLine("Расстояние должно быть положительным!");
        }
    }

    public override string ToString()
    {
        return $"Марка: {Brand}, Модель: {Model}, Пробег: {Mileage} км";
    }
}

class Program
{
    static void Main()
    {
        Car moskvich = new Car("Москвич", "412", 150000);
        Car volga = new Car("Волга", "ГАЗ-24", 200000);
        Car kopeika = new Car("ВАЗ", "2101", 80000);

        Console.WriteLine(moskvich);
        Console.WriteLine(volga);
        Console.WriteLine(kopeika);

        Console.WriteLine();

        moskvich.Drive(50);
        volga.Drive(120);
        kopeika.Drive(30);

        Console.WriteLine();

        Console.WriteLine(moskvich);
        Console.WriteLine(volga);
        Console.WriteLine(kopeika);
    }
}
