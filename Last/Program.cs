using Last.DBContext;
using Last.Models;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace Last
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using Context dbcontext = new();
            #region Inheritance Mapping
            //FullTimeEmployee fullTimeEmployee = new FullTimeEmployee()
            //{
            //    Name = "Osama",
            //    Age = 22,
            //    Address = "Egypt",
            //    Salary = 15_000,
            //    StartDate = DateTime.Now
            //};
            //PartTimeEmployee partTimeEmployee = new PartTimeEmployee()
            //{
            //    Name = "Ahmed",
            //    Age = 21,
            //    Address = "Giza",
            //    HourRate = 100,
            //    CountOfHours = 30
            //};
            #region TPCC

            ////dbcontext.Set<FullTimeEmployee>().Add(fullTimeEmployee);
            ////dbcontext.Set<PartTimeEmployee>().Add(partTimeEmployee);
            ////dbcontext.SaveChanges();

            //var partTimeEmployees = from e in dbcontext.PartTimeEmployees
            //                        select e;
            //foreach (var item in partTimeEmployees)
            //{
            //    Console.WriteLine($"{item.Name} === {item.HourRate}");
            //}

            //var fullTimeEmployees = from e in dbcontext.FullTimeEmployees
            //                        select e;
            //foreach (var item in fullTimeEmployees)
            //{
            //    Console.WriteLine($"{item.Name} === {item.Salary}");
            //}
            #endregion
            #region TPH
            //dbcontext.Employees.Add(partTimeEmployee);
            //dbcontext.Employees.Add(fullTimeEmployee);
            //dbcontext.SaveChanges();

            //var employees = dbcontext.Employees.ToList();
            //if (employees?.Count > 0)
            //{
            //    foreach (var item in employees)
            //    {
            //        Console.WriteLine($"{item.Name} === {item.Age}");

            //    }

            //    foreach (var item in employees.OfType<FullTimeEmployee>())
            //    {
            //        Console.WriteLine($"{item.Name} === {item.Salary}");
            //    }
            //    foreach (var item in employees.OfType<PartTimeEmployee>())
            //    {
            //        Console.WriteLine($"{item.Name} === {item.HourRate}");
            //    }
            //}
            #endregion
            #region TPC OR TPT
            //dbcontext.PartTimeEmployees.Add(partTimeEmployee);
            //dbcontext.FullTimeEmployees.Add(fullTimeEmployee);
            //dbcontext.SaveChanges();
            //var employees = dbcontext.Employees.ToList();
            //if (employees?.Count > 0)
            //{
            //    foreach (var item in employees)
            //    {
            //        Console.WriteLine($"{item.Name} === {item.Age}");
            //    }
            //    foreach (var item in employees.OfType<FullTimeEmployee>())
            //    {
            //        Console.WriteLine($"{item.Name} === {item.Salary}");

            //    }
            //    foreach (var item in employees.OfType<PartTimeEmployee>())
            //    {
            //        Console.WriteLine($"{item.Name} === {item.HourRate}");
            //    }
            //}
            #endregion
            #endregion
            #region Local => No Request Go To Database check Local Memeory
            //var result = dbcontext.Employees.Local.Any(E => E.Age != null);//NO Database Request
            //Console.WriteLine(result);//False
            //result = dbcontext.Employees.Any(E => E.Age != null);//Database Request
            //Console.WriteLine(result);//True

            //var emp01 = dbcontext.Employees.FirstOrDefault();
            //if(emp01 != null)
            //{
            //    Console.WriteLine($"Age => {emp01.Age}");
            //}
            //var result = dbcontext.Employees.Local.Any(E => E.Age != null);
            //Console.WriteLine(result);//True

            #endregion

        }
    }
}
