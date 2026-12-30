// This dll file is using in : 28Demo_Employeelib and 29Demo_ORMTableAttributeUsage

namespace _27Demo_TableAttribute
{
    [AttributeUsage(AttributeTargets.Class)]
    public class TableAttribute : Attribute
    {
        private string _TableName;

        public string TableName
        {
            get { return _TableName; }
            set { _TableName = value; }
        }
    }

    [AttributeUsage(AttributeTargets.Property)]
    public class ColumnAttribute : Attribute
    {
        private string _ColumnNAme;
        private string _ColumnType;

        public string ColumnType
        {
            get { return _ColumnType; }
            set { _ColumnType = value; }
        }


        public string ColumnName
        {
            get { return _ColumnNAme; }
            set { _ColumnNAme = value; }
        }
    }

}
