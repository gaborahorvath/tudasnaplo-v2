using System;
using System.Collections.Generic;
using System.Text;

namespace tudasnaplo.Models;

public class StudentNote
{
    public int Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}

