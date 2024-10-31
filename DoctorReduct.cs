using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
public class DoctorEditModel {

    public string Name { get; set; }

    public string Email { get; set; }

    public DateTime Birthday { get; set; }

    public string Gender { get; set; }

    public string Phone { get; set; }
}