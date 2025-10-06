using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Databasefirst.Models;

[Table("Department")]
public partial class Department1
{
    [Key]
    public int DeptNo { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeptName { get; set; }

    [StringLength(5)]
    public string? Location { get; set; }
}
