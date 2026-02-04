using System;

namespace prac6
{

    class Program
    {

        static void Main(string[] args)
        {
            // Создаем обычное растение
            Plant tree = new Plant { Name = "Дуб", Color = "Зеленый", Age = 5, Height = 200 };
            tree.Info();
            tree.Born();
            tree.Growth(15);
            tree.EtractingThings();
            tree.Reproduce();
            tree.Death();

            Console.WriteLine();

            // Создаем цветок
            Flower rose = new Flower { Name = "Роза", Color = "Красная", Age = 1, Height = 10, PetalCount = 5, Smell = "Сладкий" };
            rose.Info();
            rose.Attraction();
            rose.Growth(3);
            rose.EtractingThings();
            rose.Reproduce();      
            rose.Born();          
            rose.Death();           

            int remainingPetals = rose.FallingOff(2);
            Console.WriteLine($"У {rose.Name} осталось лепестков: {remainingPetals}");
        }


    }
}
    
