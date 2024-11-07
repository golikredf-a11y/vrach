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

    public DbSet<Icd10RecordModel> Records {get; set;}
    
    public DbSet<InspectionConsultationModel> InspectionsConsultations{get;set;}

    public DbSet<InspectionCommentModel> InspectionCommentModels {get;set;}

    public DbSet<SpecialityModel> Spacialities {get;set;}

    public DbSet<DiagnosisModel> Diagnoses {get;set;}

 public bool TestConnection()
    {
        try
        {
            return Database.CanConnect(); 
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка подключения к базе данных: {ex.Message}");
            return false;
        }
    }
    public ApplicationContext(DbContextOptions<ApplicationContext> options) : base(options) { }
}