using System;

namespace SchoolPatterns.Creational
{
    public class Lesson
    {
        public string Subject;
        public string Topic;

        public void Show()
        {
            Console.WriteLine($"--> Lesson: {Subject}, Topic: {Topic}");
        }
    }

    public abstract class LessonBuilder
    {
        protected Lesson lesson = new Lesson();

        public abstract void SetSubject();
        public abstract void SetTopic();

        public Lesson GetLesson() => lesson;
    }

    public class MathLessonBuilder : LessonBuilder
    {
        public override void SetSubject()
        {
            lesson.Subject = "Math";
        }

        public override void SetTopic()
        {
            lesson.Topic = "Fractions";
        }
    }

    public class Director
    {
        public Lesson Build(LessonBuilder builder)
        {
            builder.SetSubject();
            builder.SetTopic();
            return builder.GetLesson();
        }
    }
}