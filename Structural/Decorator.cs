using System;

namespace SchoolPatterns.Structural
{
    public interface IHomework
    {
        void DoWork();
    }

    public class BasicHomework : IHomework
    {
        public void DoWork() => Console.WriteLine("Doing basic homework.");
    }

    public class HomeworkDecorator : IHomework
    {
        protected IHomework homework;
        public HomeworkDecorator(IHomework hw) => homework = hw;
        public virtual void DoWork() => homework.DoWork();
    }

    public class ExtraHomework : HomeworkDecorator
    {
        public ExtraHomework(IHomework hw) : base(hw) { }
        public override void DoWork()
        {
            base.DoWork();
            Console.WriteLine("Doing extra exercises.");
        }
    }

    public class DecoratorDemo
    {
        public static void Run()
        {
            Console.WriteLine("--> Decorator Pattern Demo");
            IHomework hw = new ExtraHomework(new BasicHomework());
            hw.DoWork();
        }
    }
}