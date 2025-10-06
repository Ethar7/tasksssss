using System;
using System.Collections.Generic;
using Databasefirst.Models;
using Microsoft.EntityFrameworkCore;

namespace Databasefirst.Data;

public partial class IKEACompanyContext : DbContext
{
    public IKEACompanyContext()
    {
    }

    public IKEACompanyContext(DbContextOptions<IKEACompanyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Department1> Departments1 { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=IKEA_Company;User Id=sa;Password=Ethar2025@#;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.DeptNo).HasName("PK__Departme__0148CAAE2CE4D0FE");

            entity.Property(e => e.DeptNo).ValueGeneratedNever();
            entity.Property(e => e.Location).IsFixedLength();
        });

        modelBuilder.Entity<Department1>(entity =>
        {
            entity.HasKey(e => e.DeptNo).HasName("PK__Departme__0148CAAE2CE4D0FE");

            entity.Property(e => e.DeptNo).ValueGeneratedNever();
            entity.Property(e => e.Location).IsFixedLength();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.EmpNo).HasName("PK__Employee__AF2D66D3C238CD0C");

            entity.Property(e => e.EmpNo).ValueGeneratedNever();

            entity.HasOne(d => d.DeptNoNavigation).WithMany(p => p.Employees).HasConstraintName("c1");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectNo).HasName("PK__Project__761A861F5AEB493D");

            entity.ToTable("Project", "HR", tb =>
                {
                    tb.HasTrigger("Audit_Bud_Project");
                    tb.HasTrigger("BudgetNew");
                    tb.HasTrigger("tri1");
                });
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
