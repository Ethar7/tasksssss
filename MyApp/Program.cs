using System;
using InhertanceMapping.Context;
using Microsoft.EntityFrameworkCore;

namespace InhertanceMapping
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using CompanyRouteG2DBContext dBContext = new CompanyRouteG2DBContext();


            // open connection with sql

            #region Inheretence Mapping


            #region 1. Table per Concreate Type [TPCT]

            // FullTimeEmployee ftEmp = new FullTimeEmployee()
            // {
            //     Name = "Ahmed",
            //     Age = 24,
            //     Salary = 5000,
            //     StartDate = DateTime.Now,
            //     Address = "Cairo"
            // };

            // PartTimeEmployee ptEmp = new PartTimeEmployee()
            // {
            //     Name = "Aya",
            //     Age = 24,
            //     Address = "Tanta",
            //     CountOfHours = 70,
            //     HourRate = 200
            // };

            // dBContext.Add(ftEmp);
            // dBContext.Add(ptEmp);
            // dBContext.SaveChanges();

            // var FTE = (from fte in dBContext.FullTimeEmployees
            //            select fte).FirstOrDefault();

            // var PTE = (from pte in dBContext.PartTimeEmployees
            //            select pte).FirstOrDefault();

            // Console.WriteLine(FTE.Name);
            // Console.WriteLine(PTE.Name);

            #endregion


            #region 2. Table per Hierachy [TPH] - Default For Ef core

            // FullTimeEmployee ftEmp = new FullTimeEmployee()
            // {
            //     Name = "Ahmed",
            //     Age = 24,
            //     Salary = 5000,
            //     StartDate = DateTime.Now,
            //     Address = "Cairo"
            // };

            // PartTimeEmployee ptEmp = new PartTimeEmployee()
            // {
            //     Name = "Aya",
            //     Age = 24,
            //     Address = "Tanta",
            //     CountOfHours = 70,
            //     HourRate = 200
            // };

            // dBContext.Add(ftEmp);
            // dBContext.Add(ptEmp);
            // dBContext.SaveChanges();


            // var Emps = from E in dBContext.employees
            //            select E;

            // foreach (var item in Emps.OfType<PartTimeEmployee>())
            //     Console.WriteLine(item.Name);
            #endregion


            #region 3. Table Per Type [TPT]

            //  FullTimeEmployee ftEmp = new FullTimeEmployee()
            // {
            //     Name = "Ahmed",
            //     Age = 24,
            //     Salary = 5000,
            //     StartDate = DateTime.Now,
            //     Address = "Cairo"
            // };

            // PartTimeEmployee ptEmp = new PartTimeEmployee()
            // {
            //     Name = "Aya",
            //     Age = 24,
            //     Address = "Tanta",
            //     CountOfHours = 70,
            //     HourRate = 200
            // };

            // dBContext.Add(ftEmp);
            // dBContext.Add(ptEmp);
            // dBContext.SaveChanges();


            // var Emps = (from E in dBContext.employees
            //            select E).ToList();
            // if (Emps is not null)
            // {
            //     foreach (var E in Emps)
            //             Console.WriteLine(E.Name);

            // }
            #endregion

            
            #endregion
        }
    }

}