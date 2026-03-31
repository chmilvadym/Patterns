using System;
using System.Threading;
using SchoolPatterns.Creational;

namespace SchoolPatterns
{
    class Program
    {
        static void PrintSlow(string text, int delay = 20)
        {
            foreach (char c in text)
            {
                Console.Write(c);
                Thread.Sleep(delay);
            }
            Console.WriteLine();
        }

        static void Pause(int ms = 700)
        {
            Thread.Sleep(ms);
        }

        static void Main(string[] args)
        {
            PrintSlow("Is school open? (yes/no): ");
            string answer = Console.ReadLine().ToLower();

            bool isOpen = answer == "yes";
            var school = School.GetInstance(isOpen);

            Pause();

            if (!school.IsOpen)
            {
                PrintSlow("School is closed...");
                Pause();
                PrintSlow("Go home.");
                return;
            }

            PrintSlow("School is open!");
            Pause();

            PrintSlow("Walking into school...");
            Pause();

            PrintSlow("Choose subject (math/history): ");
            string subjectChoice = Console.ReadLine().ToLower();

            Pause();

            var subject = SubjectFactory.Create(subjectChoice);

            if (subject == null)
            {
                PrintSlow("Unknown subject.");
                return;
            }

            PrintSlow("Going to classroom...");
            Pause();

            subject.Study();

            Pause();

            // Factory Method
            PrintSlow("Teacher prepares the lesson...");
            Pause();

            Teacher teacher = subjectChoice == "math"
                ? new MathTeacher()
                : new HistoryTeacher();

            var subjFromTeacher = teacher.CreateSubject();
            subjFromTeacher.Study();

            Pause();

            // Abstract Factory
            PrintSlow("Preparing classroom...");
            Pause();

            ISchoolFactory factory = subjectChoice == "math"
                ? new MathFactory()
                : new HistoryFactory();

            var s = factory.CreateSubject();
            var c = factory.CreateClassroom();

            s.Study();
            Pause();
            c.Show();

            Pause();

            // Builder
            PrintSlow("Building lesson...");
            Pause();

            var director = new Director();
            var lesson = director.Build(new MathLessonBuilder());
            lesson.Show();

            Pause();

            // Prototype
            PrintSlow("Students are coming...");
            Pause();

            var student1 = new Student { Name = "Ivan" };
            var student2 = student1.Clone();
            student2.Name = "Oleg";

            student1.Show();
            Pause();
            student2.Show();

            Pause();

            PrintSlow("School day finished.");
        }
    }
}