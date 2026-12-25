using System.ComponentModel.DataAnnotations;
using EmailSendings;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.Annotations;


public class PatientFilterParameters : PaginationParameters
{

    
    public string Name { get; set; } ="";
    
    public List <Conclusion?> Conclusions { get; set; }
            
    public PatientSorting Sorting { get; set; }
    public bool ScheduledVisits { get; set; } = false;
    public bool OnlyMine { get; set; } = false;
    
    

}