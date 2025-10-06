using System;
using Databasefirst.Data;     
using Microsoft.EntityFrameworkCore;

namespace DatabaseFirstApproach
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Database First With Commands

            /*
                1. Download Packages

                    - EntityFrameworkCore.SqlServer
                    - EntityFrameworkCore.Tools
                    - EntityFrameworkCore.Proxies

                    dotnet add package Microsoft.EntityFrameworkCore.SqlServer
                    dotnet add package Microsoft.EntityFrameworkCore.Tools
                    dotnet add package Microsoft.EntityFrameworkCore.Proxies
                    --tables Table1 Table2 Table3 \

            
                2. Use Database 'IKEA_Company' => Scaffold => Package Manager Console

                    A) Scaffold-DbContext
                        -Connection
                            -provider
                                -Context
                                    -ContextDir
                                        -outputDir => Models Output
                                            -tables

                dotnet ef dbcontext scaffold "Server=.;Database=IKEA_Company;User Id=sa;Password=Ethar2025@#;TrustServerCertificate=True;" 
                Microsoft.EntityFrameworkCore.SqlServer --context "IKEACompanyContext" --context-dir "Data" --output-dir "Models" --use-database-names --force 
                --table Department --table Employee --table Project
                   
            */
            // Get All Progects Names
            // open connection


            // using IKEACompanyContext dbContext = new IKEACompanyContext();

            // var Result = dbContext.Projects.ToList();

            // foreach (var Projects in Result)
            // {
            //     Console.WriteLine(Projects.ProjectName);
            // }

            #endregion

            #region Database First With EF Core Power Tools

            // windows only de zy l command bs b gui w 27na klo terminal

            #endregion

            #region Run Sql Queries VIA Applications 

            using IKEACompanyContext dbContext = new IKEACompanyContext();


            #region SELECT

            // string ProjectName = "SD";

            // var result = dbContext.Projects
            //     .FromSqlRaw("SELECT * FROM HR.Project WHERE ProjectName = {0}", ProjectName);


            // //$
            // var result = dbContext.Projects
            //     .FromSqlInterpolated($"SELECT * FROM HR.Project WHERE ProjectName = {ProjectName}");

            // foreach (var item in result)
            // {
            //     Console.WriteLine(item.ProjectName);
            // }

            #endregion

            #region  Update Delete
            // var Result = dbContext.Database.ExecuteSqlRaw("Update HR.Project set ProjectName = 'MECA' where ProjectNo = 1");
            // int ProjectNo = 1;


            // var Result = dbContext.Database.ExecuteSqlInterpolated($"Update HR.Project set ProjectName = 'MECA' where ProjectNo = {ProjectNo}");
            // Console.WriteLine(Result);


            // int ProjectNo = 1;

            // var Result = dbContext.Database.ExecuteSqlInterpolated($"delete from HR.Project where ProjectNo = {ProjectNo}");

            // Console.WriteLine(Result);

            #endregion

            #endregion


            #region StoredProc



            // Create it via EF Core migration

            // In your project terminal:


            // dotnet ef migrations add CreateStoredProc

            // Then open the generated migration file and modify `Up()` like this


            // protected override void Up(MigrationBuilder migrationBuilder)
            // {
            //     migrationBuilder.Sql(@"
            //         CREATE PROCEDURE GetHighSalaryEmployees
            //             @MinSalary DECIMAL(10,2)
            //         AS
            //         BEGIN
            //             SELECT EmpFname, Salary, DeptNo
            //             FROM HR.Employee
            //             WHERE Salary > @MinSalary
            //         END
            //     ");
            // }

            // protected override void Down(MigrationBuilder migrationBuilder)
            // {
            //     migrationBuilder.Sql("DROP PROCEDURE GetHighSalaryEmployees");
            // }

            // Then run:


            // dotnet ef database update



            #endregion

        }
    }
}