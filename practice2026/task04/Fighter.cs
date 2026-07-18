using System;

namespace Task04
{
    public class Fighter : ISpaceship
    {
        public int Speed => 100;      
        public int FirePower => 50;   

        public void MoveForward()
        {
            Console.WriteLine("Истребитель быстро движется вперед! ");
        }

        public void Rotate(int angle)
        {
            Console.WriteLine($"Истребитель мгновенно поворачивается на {angle} градусов");
        }

        public void Fire()
        {
            Console.WriteLine("Истребитель стреляет легкими фотонными ракетами... ");
        }
    }
}
