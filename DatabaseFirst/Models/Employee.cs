using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Databasefirst.Models;

[Table("Employee", Schema = "HR")]
[Index("Salary", Name = "UQ__Employee__04261B89FE9B9DB7", IsUnique = true)]
public partial class Employee
{
    [Key]
    public int EmpNo { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string EmpFname { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string EmpLname { get; set; } = null!;

    public int? DeptNo { get; set; }

    public int? Salary { get; set; }

    [ForeignKey("DeptNo")]
    [InverseProperty("Employees")]
    public virtual Department? DeptNoNavigation { get; set; }
}
