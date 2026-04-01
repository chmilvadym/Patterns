using System;
using System.Collections.Generic;

namespace SchoolPatterns.Structural
{
    public interface IClassComponent
    {
        void Display();
    }

    public class StudentLeaf : IClassComponent
    {
        private string name;
        public StudentLeaf(string name) => this.name = name;
        public void Display() => Console.WriteLine($"Student: {name}");
    }

    public class ClassroomComposite : IClassComponent
    {
        private List<IClassComponent> components = new List<IClassComponent>();
        public void Add(IClassComponent component) => components.Add(component);
        public void Display()
        {
            Console.WriteLine("Classroom:");
            foreach (var c in components) c.Display();
        }
    }

    public class CompositeDemo
    {
        public static void Run()
        {
            Console.WriteLine("--> Composite Pattern Demo");
            ClassroomComposite classroom = new ClassroomComposite();
            classroom.Add(new StudentLeaf("Ivan"));
            classroom.Add(new StudentLeaf("Oleg"));
            classroom.Display();
        }
    }
}