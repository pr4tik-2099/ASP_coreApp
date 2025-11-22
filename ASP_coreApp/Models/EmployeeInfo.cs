using System;
using System.Collections.Generic;

namespace ASP_coreApp.Models;

public partial class EmployeeInfo
{
    public string EName { get; set; } = null!;

    public short EId { get; set; }

    public string EJobRole { get; set; } = null!;

    public int? ESalary { get; set; }

    public int? EPhnum { get; set; }
}
