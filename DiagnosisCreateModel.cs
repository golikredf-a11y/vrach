using System.ComponentModel.DataAnnotations;


public class DiagnosisCreateModel 
{

    public Guid icdDiagnosisId {get;set;}

    [StringLength(5000, MinimumLength = 1)]

    public string Description {get; set;}

    public DiagnosisType Type { get; set;}
}