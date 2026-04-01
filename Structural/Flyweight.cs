using System;
using System.Collections.Generic;

namespace SchoolPatterns.Structural
{
    public class StudentFlyweight
    {
        public string Name { get; private set; }
        public StudentFlyweight(string name) => Name = name;
        public void Display(string classroom) => Console.WriteLine($"{Name} in {classroom}");
    }

    public class StudentFactory
    {
        private Dictionary<string, StudentFlyweight> students = new Dictionary<string, StudentFlyweight>();
        public StudentFlyweight GetStudent(string name)
        {
            if (!students.ContainsKey(name)) students[name] = new StudentFlyweight(name);
            return students[name];
        }
    }

    public class FlyweightDemo
    {
        public static void Run()
        {
            Console.WriteLine("--> Flyweight Pattern Demo");
            StudentFactory factory = new StudentFactory();
            var s1 = factory.GetStudent("Ivan");
            var s2 = factory.GetStudent("Ivan");
            var s3 = factory.GetStudent("Oleg");
            s1.Display("Math");
            s2.Display("History");
            s3.Display("Math");
        }
    }
}