namespace _12Demo_EventsAndDelegates
{
    // Creating a custom Delegates
    public delegate void MyResultHandler(int marks);
    internal class Program
    {
        static void Main(string[] args)
        {
            Student s = new Student();

            // Coupling events with the Delegates

            //s._Pass += s.Pass_Stud;
            //s._Fail += s.Fail_Stud;

            // button1.Click += new EventHandler(button1_Click);  // Other way to Coupling
            s._Pass += new MyResultHandler(s.Pass_Stud);
            s._Fail += new MyResultHandler(s.Fail_Stud);

            s._Pass += s.EmailResult;
            s._Fail += s.SMSResult;

            Console.WriteLine("Enter your marks:");
            s.Marks = Convert.ToInt32(Console.ReadLine());

            s.NotifyResult(s.Marks);

        }
    }

    public class Student
    {
        // Events: it should be decalred only within the classes.

        public event MyResultHandler _Pass;
        public event MyResultHandler _Fail;
        private int _Marks;

        public int Marks   // shortcut - propfull + tab
        {
            get { return _Marks; }
            
           
            set
            {
                _Marks = value;
              
            }
        }

        public void Pass_Stud(int marks)
        {
            Console.WriteLine($"Congratulations! you have passed with {marks} marks!!!");
        }
        public void Fail_Stud(int marks)
        {
            Console.WriteLine($"Congratulations! you have failed with {marks} marks!!!");
        }

        public void EmailResult(int marks)
        {
            Console.WriteLine($"Email sent : {marks}");
        }

        public void SMSResult (int marks)
        {
            Console.WriteLine($"SMS sent : {marks}");
        }


        public void NotifyResult(int marks)
        {
            if (marks > 40)
            {
                //_Pass(marks);
                //_Pass.Invoke(marks);
                _Pass?.Invoke(marks);
            }
            else
            {
                _Fail?.Invoke(marks);
            }
        }
    }
}
