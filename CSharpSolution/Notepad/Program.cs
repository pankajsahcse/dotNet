
// Customer Requirement - Hme German and Spanish Bhi chahiye NotePad me - copy2 
// Now user want to add Hindi support and French, japanes then else me modify krna parega :- Open/Closed Principle ka violation hai.
// Jo ki SOLID Principle ki O ki Rule Se Solve hoga : 
namespace Notepad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ISpellCheck english = new EnglishSpellChecker();
            Notepad notepad1 = new Notepad(english);

            notepad1.Cut();
            notepad1.Copy();
            notepad1.Paste();
            notepad1.DoSpellCheck();

            Console.WriteLine("----------------");

            ISpellCheck german = new GermanSpellChecker();
            Notepad notepad2 = new Notepad(german);
            notepad2.DoSpellCheck();

            Console.WriteLine("----------------");

            ISpellCheck spanish = new SpanishSpellChecker();
            Notepad notepad3 = new Notepad(spanish);
            notepad3.DoSpellCheck();

            Console.WriteLine("----------------");

            ISpellCheck hindiChecker = new HindiSpellChecker();

            Notepad hindiNotepad = new Notepad(hindiChecker);

            hindiNotepad.Cut();
            hindiNotepad.Copy();
            hindiNotepad.Paste();
            hindiNotepad.DoSpellCheck();

            Console.WriteLine("----------------");

            ISpellCheck klingonChecker = new KlingonSpellChecker();

            Notepad klingonNotepad = new Notepad(klingonChecker);

            klingonNotepad.DoSpellCheck();
        }
    }

    public interface ISpellCheck
    {
        void SpellCheck();
    }

    public class Notepad
    {
        private ISpellCheck _checker;

        public Notepad(ISpellCheck checker)
        {
            _checker = checker;
        }
        public void Cut()
        {
            Console.WriteLine("Cut operation performed!");
        }

        public void Copy()
        {
            Console.WriteLine("Copy operation performed!");
        }

        public void Paste()
        {
            Console.WriteLine("Paste operation performed!");
        }

        public void DoSpellCheck()
        {
            _checker.SpellCheck();
        }
    }

    public class EnglishSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("English Spell Checking done!");
        }
    }

    public class GermanSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("German Spell Checking done!");
        }
    }

    public class SpanishSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Spanish Spell Checking done!");
        }
    }

    public class HindiSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Hindi Spell Checking done!");
        }
    }

    public class KlingonSpellChecker : ISpellCheck
    {
        public void SpellCheck()
        {
            Console.WriteLine("Klingon Spell Checking done!");
        }
    }
}
