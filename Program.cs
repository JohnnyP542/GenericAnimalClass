using System;

namespace GenericAnimalClass
{
    public class Animal<T>
    {
        private T data;

        public Animal(T value)
        {
            data = value;
        }

        public T getAnimal()
        {
            return data;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {

            Animal<string> animalName = new Animal<string>("Jaguar");

            Animal<string> animalHabitat = new Animal<string>("Tropical rainforests, grasslands");

            Animal<bool> endangered = new Animal<bool>(true);

            Animal<bool> extinct = new Animal<bool>(false);

            Animal<int> averageLifespan = new Animal<int>(20);

            Console.WriteLine("Animal Information:\n");

            Console.WriteLine($"Name: {animalName.getAnimal()}");
            Console.WriteLine($"Habitat: {animalHabitat.getAnimal()}");
            Console.WriteLine($"Endangered: {endangered.getAnimal()}");
            Console.WriteLine($"Extinct: {extinct.getAnimal()}");
            Console.WriteLine($"Average Lifespan: {averageLifespan.getAnimal()} years");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}