public class Person
    {
        public string Name { get; set; }

        public Person(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return $"Name: {Name}";
        }
    }

    //Student насл
    public class Student : Person
    {
        public Student(string name) : base(name) { }

        public void Study()
        {
            Console.WriteLine($"The {Name} is studying");
        }
    }

    //Teacher насл2
    public class Teacher : Person
    {
        public Teacher(string name) : base(name) { }

        public void Explain()
        {
            Console.WriteLine($"The {Name} is explaining");
        }
    }