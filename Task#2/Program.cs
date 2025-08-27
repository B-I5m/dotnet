             Person[] people = new Person[3];

                Console.Write("Teacher: ");
            people[0] = new Teacher(Console.ReadLine());

                Console.Write("Student: ");
            people[1] = new Student(Console.ReadLine());

                Console.Write("Student: ");
            people[2] = new Student(Console.ReadLine());

                Console.WriteLine();

            ((Teacher) people[0]).Explain();
                ((Student) people[1]).Study();
                ((Student) people[2]).Study();