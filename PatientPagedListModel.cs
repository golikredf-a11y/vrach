using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

using System.Security.Claims; 
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using BCrypt.Net;
using StackExchange.Redis;
using MyApi.MapControllers;
using System.Reflection.Metadata.Ecma335;
using System.Data;



public class PatientPagedListModel 
{
    public List <PatientModel> Patients {get; set; }

    public PageInfoModel Pagination {get; set;} = new PageInfoModel();
    
    public PatientPagedListModel () 
    {
        Patients = new List<PatientModel>();
        Pagination.Count = 0;
    } 
    
}

public class PatientService
{
    private readonly ApplicationContext _context;

    public PatientService(ApplicationContext context)
    {
        _context = context;
    }

    public PatientPagedListModel GetPatientsWithName(PatientFilterParameters filterParameters)
    {
    var model = new PatientPagedListModel
    {
        Patients = _context.Patients
            .Where(p => p.Name.Contains(filterParameters.Name)) 
            .ToList()
    };

    return model;
    }

   public List <PatientModelWithInspection> GetPatientsWithDoctor(List<PatientModel> patients, Guid Id, List<Conclusion?> Conclusions)
{
    var Inspections = _context.Inspections.ToList();
    List<PatientModelWithInspection> PatientsNew = new List<PatientModelWithInspection>();
    
    foreach (InspectionModel inspection in Inspections)
    {
        foreach (PatientModel patient in patients)
        {
            if (patient.Id == inspection.Patient.Id && inspection.Doctor.Id == Id)
            {
                if (Conclusions == null)
                {
                    PatientsNew.Add(new PatientModelWithInspection
                    {
                        Id = patient.Id,
                        Name = patient.Name, 
                        Date = inspection.Date ,
                        CreateTime = patient.CreateTime,
                        Gender = patient.Gender,
                        Birthday = patient.Birthday
                    });                }
                else
                {
                    foreach (Conclusion? conc in Conclusions)
                    {
                        if (inspection.Conclusion == conc)
                        {
                        PatientsNew.Add(new PatientModelWithInspection
                        {
                        Id = patient.Id,
                        Name = patient.Name, 
                        Date = inspection.Date ,
                        CreateTime = patient.CreateTime,
                        Gender = patient.Gender,
                        Birthday = patient.Birthday
                        });   
                    }
                    }
                }
            }
        }
    }


    return PatientsNew;
}

    public List <PatientModelWithInspection> GetPatientsWithNewtVisit(List <PatientModel> patients, List <Conclusion?> Conclusions)
    {
        var Inspections = _context.Inspections.ToList();
        List <PatientModelWithInspection> PatientsNew = new List<PatientModelWithInspection>();
        
       foreach (InspectionModel inspection in Inspections) 
       {
            foreach (PatientModel patient in patients) 
            {
                
                if (patient.Id == inspection.Patient.Id && inspection.Date > DateTime.Now ) 
                {
                    if (Conclusions == null) 
                    {
                        PatientsNew.Add(new PatientModelWithInspection
                        {
                            Id = patient.Id,
                            Name = patient.Name, 
                            Date = inspection.Date ,
                            CreateTime = patient.CreateTime,
                            Gender = patient.Gender,
                            Birthday = patient.Birthday
                        });                       }
                    else 
                    {
                    foreach (Conclusion? conc in Conclusions ) 
                    {
                        if (inspection.Conclusion == conc)
                        {
                            PatientsNew.Add(new PatientModelWithInspection
                        {
                            Id = patient.Id,
                            Name = patient.Name, 
                            Date = inspection.Date ,
                            CreateTime = patient.CreateTime,
                            Gender = patient.Gender,
                            Birthday = patient.Birthday
                        });                           }
                    }
                    }
                }
            }
       }

    return PatientsNew;
    }

    public  List <PatientModelWithInspection> GetPatientsWithDoctorAndNewVisit(List <PatientModel> patients, Guid Id, List <Conclusion?>  Conclusions)
    {
        
        var Inspections = _context.Inspections.ToList();
        List <PatientModelWithInspection> PatientsNew = new List<PatientModelWithInspection>();

       foreach (InspectionModel inspection in Inspections) 
       {
            foreach (PatientModel patient in patients) 
            {
                
                if (patient.Id == inspection.Patient.Id && inspection.Doctor.Id == Id  && inspection.Date > DateTime.Now) 
                {
                    if (Conclusions == null) 
                    {
                        PatientsNew.Add(new PatientModelWithInspection
                        {
                            Id = patient.Id,
                            Name = patient.Name, 
                            Date = inspection.Date ,
                            CreateTime = patient.CreateTime,
                            Gender = patient.Gender,
                            Birthday = patient.Birthday
                        });                               }

                    foreach (Conclusion? conc in Conclusions ) 
                    {
                        if (inspection.Conclusion == conc)
                        {
                        PatientsNew.Add(new PatientModelWithInspection
                        {
                            Id = patient.Id,
                            Name = patient.Name, 
                            Date = inspection.Date ,
                            CreateTime = patient.CreateTime,
                            Gender = patient.Gender,
                            Birthday = patient.Birthday
                        });                                   }
                    }
                }
            }
        }

    return PatientsNew;

    }
    
}
