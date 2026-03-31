using System;

namespace SchoolPatterns.Creational
{
    public class Student
    {
        public string Name;

        public Student Clone()
        {
            return (Student)this.MemberwiseClone();
        }

        public void Show()
        {
            Console.WriteLine($"--> Student: {Name}");
        }
    }
}