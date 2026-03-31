namespace SchoolPatterns.Creational
{
    public abstract class Teacher
    {
        public abstract ISubject CreateSubject();
    }

    public class MathTeacher : Teacher
    {
        public override ISubject CreateSubject()
        {
            return new Math();
        }
    }

    public class HistoryTeacher : Teacher
    {
        public override ISubject CreateSubject()
        {
            return new History();
        }
    }
}