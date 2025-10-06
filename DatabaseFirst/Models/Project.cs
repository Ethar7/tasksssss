using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Databasefirst.Models;

[Table("Project", Schema = "HR")]
public partial class Project
{
    [Key]
    [StringLength(10)]
    [Unicode(false)]
    public string ProjectNo { get; set; } = null!;

    [StringLength(5)]
    [Unicode(false)]
    public string ProjectName { get; set; } = null!;

    public int? Budget { get; set; }
}
