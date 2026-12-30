// This dll file is being used in 25Demo_EmpLib and 26Demo_CustomAttributeUsed

namespace _24Demo_CompanyAttributeLib
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CompanyAttribute : Attribute
    {
        private string _CompanyName;
        public string CompanyName
        {
            get { return _CompanyName; }
            set { _CompanyName = value; }
        }

    }

    [AttributeUsage(AttributeTargets.Property)]
    public class DeveloperAttribute : Attribute
    {
        private string _DeveloperName;

        public string DeveloperName
        {
            get { return _DeveloperName; }
            set { _DeveloperName = value; }
        }

    }
}
