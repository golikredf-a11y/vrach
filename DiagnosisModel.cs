using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

public class DiagnosisModel 
{

    [Required]
    public Guid Id {get;set;}

    [StringLength(int.MaxValue, MinimumLength = 1)]
    [Required]

    public string Code {get; set;}
    
    [Required]
    [StringLength(int.MaxValue, MinimumLength = 1)]

    public string Name {get; set;}
    
    public string Description {get; set;}

    [Required]

    public DiagnosisType Type { get; set;}

    [Required]

    public DateTime CreateTime {get; set;}

    public void Add(Icd10RecordModel rec, DiagnosisCreateModel diagnosisCreateModel) 
    {
        Id = Guid.NewGuid();
        Name = rec.MKB_NAME;
        Description = diagnosisCreateModel.Description;
        CreateTime = DateTime.UtcNow;
        Code = rec.MKB_CODE;
        Type = diagnosisCreateModel.Type;
    }
}