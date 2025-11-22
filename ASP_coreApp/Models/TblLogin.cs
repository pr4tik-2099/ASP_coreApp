using System;
using System.Collections.Generic;

namespace ASP_coreApp.Models;

public partial class TblLogin
{
    public int Id { get; set; }

    public string? Username { get; set; }

    public string? Password { get; set; }

    public string? EmployeeName { get; set; }

    public string? Designation { get; set; }

    public string? Role { get; set; }
}
