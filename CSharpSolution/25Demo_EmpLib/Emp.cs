// In this lib I have Used : 24Demo_CompanyAttributeLib

using _24Demo_CompanyAttributeLib;

namespace _25Demo_EmpLib
    
{
    
    [Company(CompanyName ="NYC")]
    public class Emp
    {
        
        private int _Id;
        private string _Name;
        private string _Address;

        [Developer(DeveloperName ="Rutuja")]
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }

        [Developer(DeveloperName ="Adheesh")]
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }

        [Developer(DeveloperName ="Kunal")]
        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }


    }
}
