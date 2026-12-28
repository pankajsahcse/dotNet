namespace _11Demo_MultiCastDelegates
{
    public delegate void MyEventHandler();
    internal class Program
    {
        static void Main(string[] args)
        {
            AnnualFunction obj = new AnnualFunction();
            MyEventHandler dele = new MyEventHandler(obj.Welcome); // one way to call
            //dele.Invoke();

            Console.WriteLine("Is Special Guest here: true/false");
            bool isHere = Convert.ToBoolean(Console.ReadLine());

            // Multicast Delegates
            dele += new MyEventHandler(obj.Host); // 2nd way to 
            dele += obj.Guest; // 3rd way to 
            
         
            if(isHere)
            {
                // += operator : Coupling operator
                dele += obj.SpecialGuest;
            }
            else
            {
                // -= operator :  Decoupling operator
                dele -= obj.SpecialGuest;
            }


            dele += obj.DancePerformances;
            dele += obj.DinnerParty;
            dele += obj.GoodBye;
            dele += obj.Packup;

            // Invoking all Element Sequentially at a single time
            dele();
            

        }
    }

    public class AnnualFunction
    {
        public void Welcome()
        {
            Console.WriteLine("Welcome Everyone !");
        }
        public void Host()
        {
            Console.WriteLine("This is the event details.. lets continue..");
        }
        public void Guest()
        {
            Console.WriteLine("Guest: Blah blah blah ...");
        }
        public void SpecialGuest()
        {
            Console.WriteLine("SpecialGuest: Blah blah blah ...");
        }
        public void DancePerformances()
        {
            Console.WriteLine("Dance dance dance ...");
        }
        public void DinnerParty()
        {
            Console.WriteLine("Chalo khalo bhai khana...");
        }
        public void GoodBye()
        {
            Console.WriteLine("Hogaya...Chalo ghar jao...");
        }
        public void Packup()
        {
            Console.WriteLine("finally!!!!!");
        }
    }
}
