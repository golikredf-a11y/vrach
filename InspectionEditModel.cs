using System.ComponentModel.DataAnnotations;

public class InspectionEditModel 
{
    [Required]
[StringLength(5000, MinimumLength = 0)]
    public string Anamnesis {get;set;}  ="";

    [Required]

[StringLength(5000, MinimumLength = 0)]

public string Complaints {get;set;} ="";

    [Required]

[StringLength(5000, MinimumLength = 0)]

public string Treatment {get;set;} = "";

public DateTime? NextVisitDate {get;set;} 

public DateTime? DeathDate {get;set;}

[Required]
public List< DiagnosisCreateModel> Diagnoses {get;set;} = new List<DiagnosisCreateModel> (); 

  public bool IsValid()
    {
        if (Diagnoses == null || Diagnoses.Count == 0)
        {
            return false; 
        }
        return true;

    }
    
    [Required]
    public Conclusion Conclusion {get;set;} 

}