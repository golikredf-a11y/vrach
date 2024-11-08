using System.ComponentModel.DataAnnotations;
using Microsoft.Identity.Client;

public class InspectionPreviewModel 
{
    [Required]
    public Guid Id {get; set;}

     [Required]
    public DateTime Date {get; set; }
   
    [Required]
    public DateTime CreateTime {get; set;}

    public Guid? PreviousId {get; set;}

   [Required]
    public Conclusion ?Conclusion {get; set;}
      
   [Required]
    public DiagnosisModel Diagnoses {get ; set; }

    [StringLength(int.MaxValue, MinimumLength = 1)]
    public string Patient {get; set;} 

    [StringLength(int.MaxValue, MinimumLength = 1)]

    public string Doctor {get;set;} 
    
    [Required]
    public Guid PatientId {get; set;} 

    [Required]
    public Guid DoctorId {get;set;}

    public bool HasNested {get; set;}
    public bool HasChain {get; set;}

    public void Has (bool one, bool two) 
    {
        HasChain = one;
        HasNested = two;
    }
    public InspectionPreviewModel (InspectionModel inspection, DiagnosisModel mainDiagnosis, bool Chain, bool Nested ) {
         Id = inspection.Id;
        PreviousId = inspection.PreviousInspectionId;
        Diagnoses = mainDiagnosis;
        Date =  inspection.Date.ToUniversalTime();
        CreateTime = inspection.CreateTime.ToUniversalTime();
        Conclusion = inspection.Conclusion;
        Patient = inspection.Patient.Name;
         PatientId = inspection.Patient.Id;
        Doctor = inspection.Doctor.Name;
         DoctorId = inspection.Doctor.Id;
        HasChain = Chain; 
        HasNested = Nested;
    }

}