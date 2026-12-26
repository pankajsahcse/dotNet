
//// Customer Requirement - Hme German and Spanish Bhi chahiye NotePad me
//namespace Notepad
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            Notepad notepad1 = new Notepad(null);

//            notepad1.Cut();
//            notepad1.Copy();
//            notepad1.Paste();
//            notepad1.DoSpellCheck();

//            Console.WriteLine("----------------");

//            Notepad notepad2 = new Notepad("gr");
//            notepad2.DoSpellCheck();

//            Console.WriteLine("----------------");

//            Notepad notepad3 = new Notepad("sp");
//            notepad3.DoSpellCheck();
//        }
//    }

//    public class Notepad
//    {
//        private string _lang;

//        public Notepad(string lang)
//        {
//            _lang = lang;
//        }
//        public void Cut()
//        {
//            Console.WriteLine("Cut operation performed!");
//        }

//        public void Copy()
//        {
//            Console.WriteLine("Copy operation performed!");
//        }

//        public void Paste()
//        {
//            Console.WriteLine("Paste operation performed!");
//        }

//        public void DoSpellCheck()
//        {
//            if (_lang == null || _lang == "en")
//            {
//                Console.WriteLine("English Spell Checking done!");
//            }
//            else if (_lang == "gr")
//            {
//                Console.WriteLine("German Spell Checking done!");
//            }
//            else if (_lang == "sp")
//            {
//                Console.WriteLine("Spanish Spell Checking done!");
//            }
//            else
//            {
//                Console.WriteLine("Language not supported!");
//            }
//        }
//    }
//}
