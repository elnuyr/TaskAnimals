
using TaskAnimals;

class Program
{
    static void Main()
    {
        Dog dog1 = new Dog("Rex", 5, "Hav hav", "Alman cobani");
        Dog dog2 = new Dog("Max", 3, "Hav ", "Bulldog");

        Cat cat1 = new Cat("Mestan", 2, "Miyav", "Ag");
        Cat cat2 = new Cat("Simba", 4, "Miyav miyav", "Qara");

        Bird bird1 = new Bird("Sahin", 1, "Cik cik", 15);
        Bird bird2 = new Bird("Serce", 2, "Cik", 20);

        Animal[] animals = { dog1, dog2, cat1, cat2, bird1, bird2 };
        foreach (var animal in animals)
        {
            animal.GetInfo();
        }
        Console.ReadLine();
    }
}