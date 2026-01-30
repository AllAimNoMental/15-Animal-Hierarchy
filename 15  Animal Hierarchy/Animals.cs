using System;
using System.Collections.Generic;
using System.Text;


    namespace Animals
    {
        class Animal
        {
            public string animal;
            public void Eat()
            {
                Console.WriteLine(animal + " is eating");
            }

            public void Sleep()
            {
                Console.WriteLine(animal + " is sleeping");
            }
        }

        class Dog : Animal
        {
            public Dog()
            {
                animal = "Dog";
            }

            public void Bark()
            {
                Console.WriteLine("Woof!");
            }
        }

        class Cat : Animal
        {
            public Cat()
            {
                animal= "Cat";
            }

            public void Meow()
            {
                Console.WriteLine("Meow!");
            }
        }

        class Bird : Animal
        {
            public Bird()
            {
                animal = "Bird";
            }

            public void Chirp()
            {
                Console.WriteLine("Chirp!");
            }
        }
    }




