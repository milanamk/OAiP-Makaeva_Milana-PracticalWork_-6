
namespace prac6
{
    class Plant
    {
        //умер 
        //    родился
        //    фотосинтез
        //    информация
        //    вырос на см
        //    описание

        public string Name { get; set; }
        public double Height { get; set; }
        public int Age { get; set; }
        public string Color { get; set; }

        //собственные методы
        public void Growth(double GrowthAmount)
        {
            Height += GrowthAmount;
            Console.WriteLine($"{Name} вырос на {GrowthAmount} см. Новая высота: {Height} см.");
        }

        public void Info()
        {
            Console.WriteLine($"Растение: {Name}, Высота: {Height} см, Возраст: {Age} лет, Цвет: {Color}");
        }


        //сокрытые методы
        public void EtractingThings()
        {
            Console.WriteLine($"{Name} выделил фитонциды, смолы, соки");
        }

        public void Reproduce()
        {
            Console.WriteLine($"{Name} размножается.");
        }


        //виртуальные методы
        public virtual void Born()
        {
            Console.WriteLine($"{Name} родился.");
        }

        public virtual void Death()
        {
            Console.WriteLine($"{Name} умер.");
        }


    }
}
