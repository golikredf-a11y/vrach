using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.Annotations;

public class InspectionShortModel {
    [Required]
    public Guid Id {get; set;}
    [Required]
    public DateTime CreateTime {get; set;}
    [Required]
    public DateTime Date {get; set;}
    [Required]
    public DiagnosisModel Diagnosis {get; set;}
}