using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.Annotations;


public class PatientFilterParameters
{

    
    public string Name { get; set; }
    

    public List<string> Conclusions { get; set; } = new List<string>();
        
        
    public string Sorting { get; set; }
    public bool ScheduledVisits { get; set; } = false;
    public bool OnlyMine { get; set; } = false;
    public int Page { get; set; } = 1;
    public int Size { get; set; } = 5;
    

}