        Console.Write("Enter the dog's name: ");
            string dogName = Console.ReadLine();

            Dog myDog = new Dog();
            myDog.SetName(dogName);

            Console.WriteLine(myDog.GetName());

            myDog.Eat();
  