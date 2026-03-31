using System;

namespace SchoolPatterns.Creational
{
    public interface ISubject
    {
        void Study();
    }

    public class Math : ISubject
    {
        public void Study()
        {
            Console.WriteLine("--> Studying Math...");
        }
    }

    public class History : ISubject
    {
        public void Study()
        {
            Console.WriteLine("--> Studying History...");
        }
    }

    public class SubjectFactory
    {
        public static ISubject Create(string type)
        {
            if (type == "math") return new Math();
            if (type == "history") return new History();
            return null;
        }
    }
}