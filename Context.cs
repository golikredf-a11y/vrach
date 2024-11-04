using System.Numerics;
using System.Runtime.InteropServices;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System;
public class ApplicationContext : DbContext
{
    public DbSet<PatientModel> Patients { get; set; }
    public DbSet<DoctorModel> Doctors { get; set; }

    public DbSet<InspectionModel> Inspections {get;set;}
    public DbSet<BlackToken> BlackTokens { get; set; }
 
    public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }
}