using System;

namespace Task04
{
    public class Cruiser : ISpaceship
    {
        public int Speed => 50;       
        public int FirePower => 100; 

        public void MoveForward()
        {
            Console.WriteLine("Крейсер медленно движется вперед...");
        }

        public void Rotate(int angle)
        {
            Console.WriteLine($"Крейсер поворачивается на {angle} градусов (медленно)");
        }

        public void Fire()
        {
            Console.WriteLine("Крейсер выпускает МОЩНЫЙ залп фотонными ракетами! ");
        }
    }
}
