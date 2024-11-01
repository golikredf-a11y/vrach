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



public class PatientPagedListModel 
{
    public List <PatientModel> Patients {get; set; }

    public PageInfoModel pageInfoModel {get; set;}
    
    public PatientPagedListModel () 
    {
        Patients = new List<PatientModel>();
    } 
}

public class PatientService
{
    private readonly ApplicationContext _context;

    public PatientService(ApplicationContext context)
    {
        _context = context;
    }

    public PatientPagedListModel GetPatients(string Name)
    {
        var model = new PatientPagedListModel
        {
            Patients = _context.Patients
            .Where(p => p.Name.Equals(Name, StringComparison.OrdinalIgnoreCase)) 
            .ToList()
        };
        model.pageInfoModel.Size = model.Patients.Count();


        return model;
    }
}
