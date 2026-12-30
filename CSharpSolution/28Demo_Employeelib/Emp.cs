// Here 1 DLL FIle used : 27Demo_TableAttribute 

using _27Demo_TableAttribute;

namespace _28Demo_Employeelib
{
    [Table(TableName ="Empp")]
    public class Emp
    {
        
        private int _Id;
        private string _Name;
        private string _Address;

        [Column(ColumnName ="idd",ColumnType ="int")]
        public int Id
        {
            get { return _Id; }
            set { _Id = value; }
        }
        [Column(ColumnName = "namee", ColumnType = "varchar(50)")]
        public string Name
        {
            get { return _Name; }
            set { _Name = value; }
        }
        [Column(ColumnName = "addd", ColumnType = "varchar(20)")]

        public string Address
        {
            get { return _Address; }
            set { _Address = value; }
        }

    }
}
