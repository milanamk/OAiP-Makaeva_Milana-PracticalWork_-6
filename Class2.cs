
namespace prac6
{
    class Flower : Plant
    {
        public string Smell { get; set; }
        public int PetalCount { get; set; }

        //собственные методы

        public int FallingOff(int petals)
        {
            return PetalCount -= petals;
        }

        public void Attraction()
        {
            Console.WriteLine($"{Name} привлек опылителей своим ароматом и нектаром");
        }


        //сокрытые методы
        public new void EtractingThings()
        {
            Console.WriteLine($"{Name} выделил эфирные масла, нектар");
        }

        public new void Reproduce()
        {
            Console.WriteLine($"{Name} опылила пчела, скоро вырастут новые цветки!");
        }

        //виртуальные методы
        public override void Born()
        {
            Console.WriteLine($"{Name} расцвел");
        }

        public override void Death()
        {
            Console.WriteLine($"{Name} завял");
        }
    }
}
