using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
public class PatientCreateModel
{
    public string Gender  { get; set; }
    public string Name { get; set; }
    public string Birthday { get; set; }
}
