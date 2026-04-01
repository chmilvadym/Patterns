using System;

namespace SchoolPatterns.Structural
{
    // Реализация
    public interface ILessonImplementor
    {
        void TeachLesson(string subject);
    }

    public class MathLesson : ILessonImplementor
    {
        public void TeachLesson(string subject) => Console.WriteLine($"Teaching {subject} with math methods.");
    }

    public class HistoryLesson : ILessonImplementor
    {
        public void TeachLesson(string subject) => Console.WriteLine($"Teaching {subject} with history stories.");
    }

    // Абстракция
    public abstract class Lesson
    {
        protected ILessonImplementor implementor;
        public Lesson(ILessonImplementor impl) => implementor = impl;
        public abstract void Teach();
    }

    public class SchoolLesson : Lesson
    {
        private string subject;
        public SchoolLesson(string subject, ILessonImplementor impl) : base(impl) => this.subject = subject;
        public override void Teach() => implementor.TeachLesson(subject);
    }

    public class BridgeDemo
    {
        public static void Run()
        {
            Console.WriteLine("--> Bridge Pattern Demo");
            Lesson math = new SchoolLesson("Math", new MathLesson());
            math.Teach();
            Lesson history = new SchoolLesson("History", new HistoryLesson());
            history.Teach();
        }
    }
}