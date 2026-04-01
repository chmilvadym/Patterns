using System;

namespace SchoolPatterns.Structural
{
    public class LessonSystem
    {
        public void StartLesson() => Console.WriteLine("Lesson started.");
    }

    public class HomeworkSystem
    {
        public void AssignHomework() => Console.WriteLine("Homework assigned.");
    }

    public class GradeSystem
    {
        public void ShowGrades() => Console.WriteLine("Grades shown.");
    }

    public class SchoolFacade
    {
        private LessonSystem lesson = new LessonSystem();
        private HomeworkSystem homework = new HomeworkSystem();
        private GradeSystem grade = new GradeSystem();

        public void RunSchoolDay()
        {
            lesson.StartLesson();
            homework.AssignHomework();
            grade.ShowGrades();
        }
    }

    public class FacadeDemo
    {
        public static void Run()
        {
            Console.WriteLine("--> Facade Pattern Demo");
            SchoolFacade school = new SchoolFacade();
            school.RunSchoolDay();
        }
    }
}