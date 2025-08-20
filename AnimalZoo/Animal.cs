namespace AnimalZoo
{
    internal class Animal
    {
        static void Main(string[] args)
        {
            var elephant = new Elephant();
            Console.WriteLine(elephant.MakeSound());
            var parrot = new Parrot();
            Console.WriteLine(parrot.MakeSound());
            var lion = new Lion();
            Console.WriteLine(lion.MakeSound());
        }
        public virtual string MakeSound()
        {
            return "An animal makes a sound.";
        }
        public void Feed()
        {
            Console.WriteLine($"Feeding the animal...\n");
        }
    }
}
