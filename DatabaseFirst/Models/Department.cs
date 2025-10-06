using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Databasefirst.Models;

[Table("Department", Schema = "Company")]
public partial class Department
{
    [Key]
    public int DeptNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeptName { get; set; }

    [StringLength(5)]
    public string? Location { get; set; }

    [InverseProperty("DeptNoNavigation")]
    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
