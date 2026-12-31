namespace _33Demo_CollectionFilters_and_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Emp> allEmps = new List<Emp>() {
                new Emp(){Id = 11, Name = "Ramesh", Address="Pune" },
                new Emp(){Id = 12, Name = "Suresh", Address="Patna" },
                new Emp(){Id = 13, Name = "Jignesh", Address="Puri" },
                new Emp(){Id = 14, Name = "Prathamesh", Address="Mumbai" },
                new Emp(){Id = 15, Name = "Sarvesh", Address="Manali" },
                new Emp(){Id = 16, Name = "Ganesh", Address="Mandi" },
                new Emp(){Id = 17, Name = "Mahesh", Address="Kolhapur" },
                new Emp(){Id = 18, Name = "Dinesh", Address="Karad" },
                new Emp(){Id = 19, Name = "Dharmesh", Address="Solapur" },
                new Emp(){Id = 20, Name = "Nagesh", Address="Pune" },
                new Emp(){Id = 21, Name = "Bhavesh", Address="Panji" },
            };

            Console.WriteLine("Enter city name: ");
            string city = Console.ReadLine().ToLower();

            #region Old way to Filter the data
            //List<Emp> filterEmp = new List<Emp>();

            //// Adding Emp in filterEmp which is matching Address staring with so and so
            //foreach(Emp emp in allEmps)
            //{
            //    if (emp.Address.ToLower().StartsWith(city))
            //    {
            //        filterEmp.Add(emp);
            //    }
            //}

            //// Displaying the emp which are matching Address with startwith so and so 

            //foreach (Emp emp in filterEmp)
            //{
            //    emp.EmpDetails();
            //} 
            #endregion

            #region Filter the data using Predicate 
            //Predicate<Emp> predicate = (emp) => emp.Address.ToLower().StartsWith(city);

            //List<Emp> filteredEmp = new List<Emp>();

            //foreach (var emp in allEmps)
            //{
            //    if (predicate(emp))
            //    {
            //        filteredEmp.Add(emp);
            //    }
            //}
            //foreach (var e in filteredEmp)
            //{
            //    e.EmpDetails();
            //} 
            #endregion


            #region One Way Filter Using custom Method
            //Func<Emp,bool> predicate = (emp) => emp.Address.ToLower().StartsWith(city);

            //List<Emp> filteredEmp = allEmps.MyWhere(predicate).ToList();        

            //foreach (var e in filteredEmp)
            //{
            //    e.EmpDetails();
            //} 
            #endregion

            #region Second Way Filter Using Custom Mehtod
            //var filteredEmp2 = allEmps.MyWhere((emp) => emp.Address.ToLower().StartsWith(city));

            //foreach (var e in filteredEmp2)
            //{
            //    e.EmpDetails();
            //} 
            #endregion


            #region Third way Filter Using Custom Method
            //Func<Emp,bool> predicate = (emp) => emp.Address.ToLower().StartsWith(city);
            //var filteredEmp2 = allEmps.MyWhere(predicate).MySelect();

            //foreach( Emp emp in filteredEmp2)
            //{
            //    emp.EmpDetails();
            //} 
            #endregion

            #region int Filter Data 
            //int[] arr = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //var data = arr.Where(x => x % 2 == 0).ToList();

            //foreach (var item in data)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion


            //-------------------------------------------------------------------------------------------------

            #region LINQ :  Language Integrated Query ; With the help of this We get all Emp 

            //var result = (from emp in allEmps
            //              select emp);
            //foreach(var emp in result)
            //{
            //    emp.EmpDetails();
            //} 


            // Filter Data with Condition
            //var filterData = (from emp in allEmps
            //                  where emp.Address.ToLower().StartsWith(city)
            //                  select emp);

            //foreach(var emp in filterData)
            //{
            //    emp.EmpDetails();
            //}


            // Delayed Exceution / LAzy Loading of LINQ Queries

            //LINQ Query Declaration
            var fileteredEmpData = (from emp in allEmps
                                    where emp.Address.ToLower().StartsWith(city)
                                    select emp);  // Here Lazy Loading , So ID 22 data also getting

            allEmps.Add(new Emp() { Id = 22, Name = "RRRRR", Address = "Pune" });

            foreach (var emp in fileteredEmpData)
            {
                emp.EmpDetails();
            }

            //var fileteredEmpData = (from emp in allEmps
            //                        where emp.Address.ToLower().StartsWith(city)
            //                        select emp).ToList();  // Now Here, ID 22 ki data nhi milegi

            //allEmps.Add(new Emp() { Id = 22, Name = "RRRRR", Address = "Pune" });

            //// LINQ Query gets fired whenever you started using it
            //foreach (var emp in fileteredEmpData)
            //{
            //    emp.EmpDetails();
            //}

            #endregion

            //-------------------------------------------------------------------------------------------------

            Console.WriteLine("\n-------------------LINQ ----------------\n");

            #region LINQ With EMP Object : Variation 

            var result = (from emp in allEmps
                          where emp.Address.ToLower().StartsWith(city)
                          select emp);

            // This is Using a Class 
            var result1 = (from emp in allEmps
                           where emp.Address.ToLower().StartsWith(city)
                           select new Holder() { HName = emp.Name, HAddress = emp.Address });

            foreach (var emp in result1)
            {
                emp.EmpDetails();

            }

            // This is Annonymous Class
            var result2 = (from emp in allEmps
                           where emp.Address.ToLower().StartsWith(city)
                           select new { HName = emp.Name, HAddress = emp.Address });

            Console.WriteLine("\n-------------------LINQ Result2 ----------------\n");

            foreach (var emp in result2)
            {
                Console.WriteLine($"Name  {emp.HName}, Address : {emp.HAddress} ");
            }

            Console.WriteLine("\n-------------------LINQ  Result3----------------\n");

            var result3 = (from emp in allEmps
                           where emp.Address.ToLower().StartsWith(city)
                           select new { HId = emp.Id, HName = emp.Name, HAddress = emp.Address });



            foreach (var emp in result3)
            {
                Console.WriteLine($"Name  {emp.HName}, Address : {emp.HAddress} , ID : {emp.HId} ");
            }

            Console.WriteLine("\n-------------------LINQ  Result4----------------\n");

            var result4 = (from emp in allEmps
                           where emp.Address.ToLower().StartsWith(city)
                           select (emp.Name, emp.Address));

            foreach (var emp in result4)
            {
                Console.WriteLine($"Name : {emp.Name}, Address : {emp.Address}  ");

            }



            #endregion


            #region LINQ With Int DB Queries

            int[] arr = new int[] { 3, 2, 6, 9, 1, 5, 4, 10, 8, 7 };

            var intResult = (from num in arr

                             select num);

            var intResult1 = (from num in arr
                              where num > 5
                              orderby num descending
                              select num);

            foreach (var item in intResult1)
            {
                Console.WriteLine(item);
            }

            #endregion




        }
    }


    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public void EmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }

    }

    public static class MyClass
    {
        public static List<Emp> MySelect(this IEnumerable<Emp> arr)
        {

            List<Emp> list = new List<Emp>();

            foreach (Emp emp in arr)
            {
                list.Add(emp);
            }

            return list;
        }

        public static IEnumerable<Emp> MyWhere(this IEnumerable<Emp> arr, Func<Emp, bool> predicat)
        {
            List<Emp> filteredEmpData = new List<Emp>();
            foreach (Emp emp in arr)
            {
                if (predicat(emp))
                {
                    filteredEmpData.Add(emp);
                }
            }

            return filteredEmpData;
        }

    }


    // POCO CLASS
    public class Holder
    {
        public string HName { get; set; }
        public string HAddress { get; set; }
        public void EmpDetails()
        {
            Console.WriteLine($"Name: {HName}, Address: {HAddress}");
        }
    }
}
