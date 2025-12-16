using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentManagementSystem.DataModels;

public class Student
{
    public int Studentid { get; set; }

    [Required(ErrorMessage = "กรุณากรอกชื่อ")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "กรุณากรอกสาขา")]
    public string Major { get; set; } = string.Empty;

    [Range(0, 4)]
    public decimal? Gpa { get; set; }

    public string? Passwordhash { get; set; }

    public DateTime Createdat { get; set; } = DateTime.Now;
}
