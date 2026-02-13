namespace AbstractAnimalClass
{
    abstract class Animal
    {
        // Property
        public abstract string Name { get; set; }
        // Methods
        public abstract string Describe();
        public string whatAmI()
        {
            return "I am an animal";
        }
    }
    internal class Program
    {
        class Pig : Animal
        {
            //abstract ocerride
            public override string Name { get; set; }
            public bool Speaks { get; set; }
            public int Weight { get; set; }
            //default
            public Pig()
            {
                Name = string.Empty;
                Speaks = false;
                Weight = 0;
            }
            //param
            public Pig(string name, bool speaks, int weight)
            {
                Name = name;
                Speaks = speaks;
                Weight = weight;
            }
            //override method
            public override string Describe()
            {
                return "My name is " + Name + ", it is " + Speaks + " that I speak, I weigh " + Weight + " pounds";
            }

        }
        static void Main(string[] args)
        {
            Pig Wilbur = new Pig();
            Wilbur.Speaks = true;
            Wilbur.Name = "Wilbur";
            Wilbur.Weight = 60;
            Console.WriteLine(Wilbur.whatAmI());
            Console.WriteLine(Wilbur.Describe());

            Pig Babe = new Pig("Babe", true, 70);
            Console.WriteLine(Babe.whatAmI());
            Console.WriteLine(Babe.Describe());

        }
    }
}
