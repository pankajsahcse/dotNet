using System;
using System.Collections.Generic;
using System.Text;

namespace _35Demo_ConnectedArchitectureAdoNETLayer.Model
{
    public class Emp
    {
        // POCO Entity / Buissness Model Layer
        public int Id { get; set; }
        public string? Name { get; set; }

        public string Address { get; set; }

        public void EmpDetails()
        {
            Console.WriteLine($"Id: {Id}, Name: {Name}, Address: {Address}");
        }
    }
}
