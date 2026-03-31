using System;

namespace SchoolPatterns.Creational
{
    public interface IClassroom
    {
        void Show();
    }

    public class MathClassroom : IClassroom
    {
        public void Show()
        {
            Console.WriteLine("--> Math classroom is ready");
        }
    }

    public class HistoryClassroom : IClassroom
    {
        public void Show()
        {
            Console.WriteLine("--> History classroom is ready");
        }
    }

    public interface ISchoolFactory
    {
        ISubject CreateSubject();
        IClassroom CreateClassroom();
    }

    public class MathFactory : ISchoolFactory
    {
        public ISubject CreateSubject() => new Math();
        public IClassroom CreateClassroom() => new MathClassroom();
    }

    public class HistoryFactory : ISchoolFactory
    {
        public ISubject CreateSubject() => new History();
        public IClassroom CreateClassroom() => new HistoryClassroom();
    }
}