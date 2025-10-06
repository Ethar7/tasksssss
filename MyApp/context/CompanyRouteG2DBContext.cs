using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;


namespace InhertanceMapping.Context
{
    internal class CompanyRouteG2DBContext : DbContext
    {
        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     // optionsBuilder.UseSqlServer(
        //     // "Server=.;Database=CompanyDb;User Id=sa; Password=Ethar2025@#;TrustServerCertificate=True");
        // }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder
                .UseSqlServer("Server=.;Database=CompanyDb;User Id=sa;Password=Ethar2025@#;TrustServerCertificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelbuilder)
        {
            #region TPH
            // modelbuilder.Entity<FullTimeEmployee>()
            // .HasBaseType<Employee>();
            // modelbuilder.Entity<PartTimeEmployee>()
            // .HasBaseType<Employee>();

            // modelbuilder.Entity<Employee>()
            // // 2sm col descriminator
            // .HasDiscriminator<string>("EmployeeType")
            // //3ndi kema 7asa bfull hykon da 2sm k emptype
            // .HasValue<FullTimeEmployee>("FTE")
            // .HasValue<PartTimeEmployee>("PTE");
            #endregion

            #region TPT

            modelbuilder.Entity<FullTimeEmployee>().ToTable("FullTimeEmployee");
            modelbuilder.Entity<PartTimeEmployee>().ToTable("PartTimeEmployee");

            #endregion

        }


        #region 1 Table Per Concreate Type [TPCT]
        // public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }

        // public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }

        #endregion

        #region 2 Table Per Hierachy [TPH]

        //hna t3tbr zy wa7da bs lma hnegi n3ml migration hyb2a f wa7d bs m4 f 3
        // public DbSet<Employee> employees { get; set; }
        // //discreminator h7dd part or full
        // public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }

        // public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }

        #endregion

        #region 3 Table Per Type {TPT}

        public DbSet<Employee> employees { get; set; }

        public DbSet<FullTimeEmployee> FullTimeEmployees { get; set; }

        public DbSet<PartTimeEmployee> PartTimeEmployees { get; set; }

        #endregion

    }
    
}