using System;

namespace SchoolPatterns.Structural
{
    public interface IExam
    {
        void TakeExam();
    }

    public class RealExam : IExam
    {
        public void TakeExam() => Console.WriteLine("Taking real exam...");
    }

    public class ExamProxy : IExam
    {
        private RealExam realExam;
        private string student;
        public ExamProxy(string student) => this.student = student;
        public void TakeExam()
        {
            Console.WriteLine($"Proxy checking access for {student}");
            if (student != "Ivan")
                Console.WriteLine("Access denied!");
            else
            {
                realExam = new RealExam();
                realExam.TakeExam();
            }
        }
    }

    public class ProxyDemo
    {
        public static void Run()
        {
            Console.WriteLine("--> Proxy Pattern Demo");
            IExam exam1 = new ExamProxy("Ivan");
            IExam exam2 = new ExamProxy("Oleg");
            exam1.TakeExam();
            exam2.TakeExam();
        }
    }
}