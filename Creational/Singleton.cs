namespace SchoolPatterns.Creational
{
    public class School
    {
        private static School instance;

        public bool IsOpen { get; private set; }

        private School(bool isOpen)
        {
            IsOpen = isOpen;
        }

        public static School GetInstance(bool isOpen)
        {
            if (instance == null)
                instance = new School(isOpen);

            return instance;
        }
    }
}