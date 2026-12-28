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
using EmailSendings;
using StackExchange.Redis;
using Microsoft.AspNetCore.Authorization; 


namespace MyApi.MapControllers 
{

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]

public class PatientsController : ControllerBase
{
    private readonly ApplicationContext _context;


    private readonly PatientService _patientService;
    public PatientsController(ApplicationContext context, PatientService patientService)
    {
        _patientService = patientService;

        _context = context;
    }


/// <summary>
/// Create a new Patient
/// </summary>
/// <response code="200">Patient was registered</response>
/// <response code="400">Invalid arguments</response>
/// <response code="401">Unauthorized</response>
/// <response code="500">InternalServerError</response>

[HttpPost]
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[Authorize] 

public async Task<IActionResult> CreatePatient(PatientCreateModel model)
{

    if (!User.Identity.IsAuthenticated)
    {
        return Unauthorized(new { status = "error", message = "Unauthorized access" });
    }

    if (model == null)
    {
        return BadRequest(new { status = "error", message = "Patient data cannot be null" });
    }

    if (string.IsNullOrWhiteSpace(model.Name) )
    {
        return BadRequest(new { status = "error", message = "Invalid arguments: Name and Birthday are required" });
    }

    PatientModel patient = new PatientModel();
    patient.Add(model.Name, model.Birthday, model.Gender);

    try
    {
        await _context.Patients.AddAsync(patient);
        await _context.SaveChangesAsync();
        return Ok(patient);
    }
    
    catch (DbUpdateException dbEx)
    {
        return StatusCode(500, new { status = "error", message = "Database error: " + dbEx.Message });
    }
    catch (Exception ex)
    {
        return StatusCode(500, new { status = "error", message = "An unexpected error occurred: " + ex.Message });
    }
    
}


private Guid? GetDoctorIdFromToken()
{
    var doctorIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
    if (doctorIdClaim == null)
    {
        return null;
    }
    
    return Guid.Parse(doctorIdClaim.Value);
}

private List<PatientModelWithInspection> GetFilteredPatients(PatientPagedListModel patients, Guid? doctorId, PatientFilterParameters filterParameters)
{
    var  patientsWithInspections = new List<PatientModelWithInspection>();
    if (filterParameters.OnlyMine && filterParameters.ScheduledVisits) 
    {
        patientsWithInspections = _patientService.
                
                
                
            GetPatientsWithDoctorAndNewVisit(patients.Patients, doctorId.Value, filterParameters.Conclusions);
    } 
    else if (filterParameters.OnlyMine) 
    {
        patientsWithInspections = _patientService.GetPatientsWithDoctor(patients.Patients, doctorId.Value, filterParameters.Conclusions);
    } 

    else if (filterParameters.ScheduledVisits) 
    {
        patientsWithInspections = _patientService.GetPatientsWithNewtVisit(patients.Patients, filterParameters.Conclusions);
    } 
    Console.WriteLine(patientsWithInspections.Count());
    
    return patientsWithInspections;
}

private List<PatientModelWithInspection> SortPatients(List<PatientModelWithInspection> patientsWithInspections, PatientSorting sorting)
{
    switch (sorting)
    {
        case PatientSorting.NameAsc:
            patientsWithInspections = patientsWithInspections.OrderBy(p => p.Name).ToList();
            break;

        case PatientSorting.NameDesc:
            patientsWithInspections = patientsWithInspections.OrderByDescending(p => p.Name).ToList();
            break;

        case PatientSorting.CreateAsc:
            patientsWithInspections = patientsWithInspections.OrderBy(p => p.CreateTime).ToList();
            break;

        case PatientSorting.CreateDesc:
            patientsWithInspections = patientsWithInspections.OrderByDescending(p => p.CreateTime).ToList();
            break;

        case PatientSorting.InspectionAsc:
            patientsWithInspections = patientsWithInspections.OrderBy(p => p.Date).ToList();
            break;

        case PatientSorting.InspectionDesc:
            patientsWithInspections = patientsWithInspections.OrderByDescending(p => p.Date).ToList();
            break;

        default:
            break;
    }

    return patientsWithInspections;
}

private bool IsPaginationValid(List<PatientModelWithInspection> patientsWithInspections, PaginationParameters pagination)
{
    return !(pagination.Size <= 0 || pagination.Page <= 0 || pagination.Page > 1.0 * (1.0 * (patientsWithInspections.Count() + pagination.Size - 1) / pagination.Size));
}

private PatientPagedListModel CreatePatientsPagedList(List<PatientModelWithInspection> patientsWithInspections, PaginationParameters pagination)
{
    var result = new PatientPagedListModel();

    result.Pagination.AddCount(patientsWithInspections.Count());

    patientsWithInspections = patientsWithInspections
        .Skip((pagination.Page - 1) * pagination.Size)
        .Take(pagination.Size)
        .ToList();

    foreach (var patient in patientsWithInspections)
    {
        result.Patients.Add(new PatientModel
        {
            Id = patient.Id,
            Name = patient.Name,
            CreateTime = patient.CreateTime,
            Gender = patient.Gender,
            Birthday = patient.Birthday,
        });
    }

    result.Pagination.Add(pagination.Size, pagination.Page);

    return result;
}

/// <summary>
/// Get patients list
/// </summary>
/// <response code="200">Patients paged list retrieved</response>
/// <response code="400">Invalid arguments for filtration/pagination/sorting</response>
/// <response code="401">Unauthorized</response>
/// <response code="500">InternalServerError</response>
[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
[HttpGet]
[Authorize]

public ActionResult<List<PatientPagedListModel>> GetPatients([FromQuery] PatientFilterParameters filterParameters)
{


    var patients = new PatientPagedListModel();

    if (!string.IsNullOrEmpty(filterParameters.Name))
    {
        patients = _patientService.GetPatientsWithName(filterParameters);
    }

    var doctorId = GetDoctorIdFromToken();

    if (doctorId == null)
    {
        return BadRequest(new { message = "Invalid doctor" });
    }


    var patientsWithInspections = GetFilteredPatients(patients, doctorId, filterParameters);
    Console.WriteLine(patientsWithInspections.Count());


    patientsWithInspections = SortPatients(patientsWithInspections, filterParameters.Sorting);

    if (!IsPaginationValid(patientsWithInspections, filterParameters))
    {
        return BadRequest(new { status = "error", message = "Invalid arguments" });
    }

    var result = CreatePatientsPagedList(patientsWithInspections, filterParameters);
    try
    {
        return Ok(patients);
    }
    catch (Exception e)
    {
        return StatusCode(500, new ResponseModel { Status = "error", Message = e.Message });
    }



}





    

    
    
    

    

[ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [HttpGet("{id}")]
        [Authorize] 

    public async Task<ActionResult<PatientModel>> GetPatient(Guid id) 
{
    if (!User .Identity.IsAuthenticated)
    {
        return Unauthorized(new { status = "error", message = "Unauthorized access" });
    }
    var patient = await _context.Patients.FirstOrDefaultAsync(d => d.Id == id); 
    if (patient == null)
    {
        return BadRequest(new { message = "Invalid Id" });
    }
    try
    {
        return Ok(patient);
    }
    catch
    {
        return StatusCode(500, new ResponseModel { Status = "error", Message = "JWT key not found" });
    }
}
    

   

}



[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class DoctorController : ControllerBase
{
    private readonly ApplicationContext _context;
    private const int TokenExpirationMinutes = 30;
    private readonly ITokenRevocationService _tokenRevocationService;

    public DoctorController(ApplicationContext context, ITokenRevocationService tokenRevocationService)
    {
        _context = context;
        _tokenRevocationService = tokenRevocationService;
    }

    
    


    
    
    

    
    

        /// <summary>
        /// Get User profile
        /// </summary>
        [ProducesResponseType(StatusCodes.Status200OK)]
[ProducesResponseType(StatusCodes.Status400BadRequest)]
[ProducesResponseType(StatusCodes.Status401Unauthorized)]
[ProducesResponseType(StatusCodes.Status500InternalServerError)]
      [HttpGet("profile")]
           [Authorize] 

    public async Task<IActionResult> GetProfile()
    {
        if (!User.Identity.IsAuthenticated)
    {
        return Unauthorized(new { status = "error", message = "Unauthorized access" });
    }
    var doctorIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
    
    if (doctorIdClaim == null)
    {
        return BadRequest(new { message = "Invalid token" });
    }

    var doctorId = Guid.Parse(doctorIdClaim.Value);

    var doctor = await _context.Doctors.FindAsync(doctorId);

    if (doctor == null)
    {
        return NotFound(new { message = "Doctor not found" });
    }


    try {
        return Ok(new
        {
            profile = doctor,
        });
    }
    catch(Exception e)
     {
        Console.Error.WriteLine($"Error registering doctor: {e}");

        return StatusCode(500, new ResponseModel { Status = "error", Message = e.Message }); 

    }
}
    
    /// <summary>
    /// Edit user Profile
    /// </summary>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [HttpPut("profile")]
    [Authorize]

    public async Task<IActionResult> UpdateProfile([FromBody] DoctorEditModel updatedProfile)
        {
        if (!User.Identity.IsAuthenticated)
        {
        return Unauthorized(new { status = "error", message = "Unauthorized access" });
        }
        var doctorIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
    
        if (doctorIdClaim == null)
        {
            return BadRequest(new { message = "Invalid token" });
        }

        var doctorId = Guid.Parse(doctorIdClaim.Value);


        var doctor = await _context.Doctors.FindAsync(doctorId);

        if (doctor == null)
        {
            return NotFound(new { message = "Doctor not found" });
        }

        doctor.Update(updatedProfile);
            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { status = "success", message = "Profile updated successfully" });
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message }); 
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message }); 
            }
        }
}


    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    public class DictionaryController : ControllerBase
    {
        private readonly ApplicationContext _context;

        private readonly ITokenRevocationService _tokenRevocationService;

        public DictionaryController(ApplicationContext context, ITokenRevocationService tokenRevocationService)
        {
            _context = context;
            //  _configuration = configuration;
            _tokenRevocationService = tokenRevocationService;
        }



        /// <summary>
        /// Get root ICD-10 elements
        /// </summary>
        /// 

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("icd10/roots")]
        public ActionResult<Icd10RecordModel> GetRecords()
        {
            if (_context.Records.Count() == 0)
            {
                JsonReader jsonReader = new JsonReader(_context);
                jsonReader.AddRecordsToDatabase();
            }

            var rootRecords = _context.Records.Where(r => r.ID_PARENT == null).ToList();

            if (rootRecords.Count == 0)
            {
                return BadRequest("Requesrs error");
            }

            try
            {
                return Ok(rootRecords);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message });
            }
            catch (Exception ex)
            {

                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message });
            }

        }

        /// <summary>
        /// Search for diagnoses on ICD - 10 dictionary
        /// </summary>
        /// 

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("icd10")]
        public ActionResult<Icd10SearchModel> GetRecordsList([FromQuery] RevocationFillter revocationFillter)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(new { status = "error", message = "Invalid arguments" });
            }

            if (_context.Records.Count() == 0)
            {
                JsonReader jsonReader = new JsonReader(_context);
                jsonReader.AddRecordsToDatabase();
            }

            var req = new List<Icd10RecordModel>();


            if (revocationFillter.Request == null)
            {
                return BadRequest("Request parameter is required");
            }
            else if (!string.IsNullOrEmpty(revocationFillter.Request))
            {
                string searchTerm = revocationFillter.Request.ToLower();
                req = _context.Records.Where(r => r.REC_CODE.Contains(searchTerm) ||
                             r.MKB_CODE.Contains(searchTerm) ||
                             r.MKB_NAME.Contains(searchTerm)).ToList();
            }
            else
            {
                req = _context.Records.ToList();
            }

            if (req.Count == 0)
            {
                return BadRequest("Nothing found");
            }

            Icd10SearchModel icd10SearchModel = new Icd10SearchModel();
            icd10SearchModel.Pagination.Count = req.Count();

            int totalPages = (int)Math.Ceiling((double)req.Count() / revocationFillter.Size);
            //Console.WriteLine(totalPages, revocationFillter.Page, revocationFillter.Size);

            if (revocationFillter.Size <= 0 || revocationFillter.Page <= 0 || revocationFillter.Page > totalPages)
            {
                return BadRequest(new { status = "error", message = "Invalid arguments: Page and Size are required" });
            }

            req = GetPaginatedItems(req,  revocationFillter);

            icd10SearchModel.Pagination.Add(revocationFillter.Size, revocationFillter.Page);
            icd10SearchModel.Add(req);


            try
            {
                return Ok(icd10SearchModel);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message });
            }
            catch (Exception ex)
            {

                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message });
            }

        }

        private List<T> GetPaginatedItems<T>(List<T> items, PaginationParameters pagination)
        {
            return items.Skip((pagination.Page - 1) * pagination.Size).Take(pagination.Size).ToList();
        }
        /// <summary>
        /// Get specialities list
        /// </summary>
        /// 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("speciality")]
        public ActionResult<SpecialitiesPagedListModel> GetSpecialitiess([FromQuery] SpecialityFillter specialityFillter)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { status = "error", message = "Invalid arguments" });
            }


            List<SpecialityModel> req = new List<SpecialityModel>();

            if (specialityFillter.Name == null)
            {
                return BadRequest("Request parameter is required");
            }
            else if (!string.IsNullOrEmpty(specialityFillter.Name))
            {

                string searchTerm = specialityFillter.Name;
                req = _context.Spacialities.Where(r => r.Name.Contains(searchTerm)).ToList();
            }
            else
            {
                req = _context.Spacialities.ToList();
            }

            if (req.Count == 0)
            {
                return BadRequest("Nothing found");
            }

            SpecialitiesPagedListModel specialitiesPagedListModel = new SpecialitiesPagedListModel();


            if (specialityFillter.Size <= 0 || specialityFillter.Page <= 0 || specialityFillter.Page > 1.0 * (1.0 * (req.Count() + specialityFillter.Size - 1) / specialityFillter.Size))
            {
                return BadRequest(new { status = "error", message = "Invalid arguments: Page and Size are required" });
            }
            specialitiesPagedListModel.Pagination.AddCount(req.Count);

            req = GetPaginatedItems(req, specialityFillter);



            specialitiesPagedListModel.Add(req);
            specialitiesPagedListModel.Pagination.Add(specialityFillter.Size, specialityFillter.Page);

            try
            {
                return Ok(specialitiesPagedListModel);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message });
            }
            catch (Exception ex)
            {

                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message });
            }

        }
    }

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]
public class InspectionsController : ControllerBase
{
    private readonly ApplicationContext _context;


    public InspectionsController(ApplicationContext context, ITokenRevocationService tokenRevocationService)
    {
        _context = context;
      //  _configuration = configuration;
    }



/// <summary>
    /// Get full iformation about specified inspection
    /// </summary>
    /// 

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
      [HttpGet("{id}")]
           [Authorize] 
    public  async Task <ActionResult < InspectionModel > > GetInspection(Guid id) 
{
    
        var inspectionModel = await _context.Inspections
        .Include(i => i.Diagnoses) 
        .Include(i => i.Patient)    
        .Include(i => i.Doctor)     
        .Include(i => i.Consultations) 
        .FirstOrDefaultAsync(d => d.Id == id);
        
        if (inspectionModel == null) 
        {
            return BadRequest(new { message = "Invalid Id" });
        }

        try 
        {
            return Ok(inspectionModel);
        }
            catch 
        {
            return StatusCode(500, new ResponseModel { Status = "error", Message = "JWT key not found" }); 
        }
}

/// <summary>
    /// Edit concrete inspection
    /// </summary>
    /// 

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
      [HttpPut("{id}")]
           [Authorize] 
    public async  Task<IActionResult>  PutInspection(Guid id, [FromBody] InspectionEditModel inspectionEditModel ) 
{
    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }

var inspectionModel = await _context.Inspections
        .Include(i => i.Diagnoses) 
        .Include(i => i.Patient)    
        .Include(i => i.Doctor)     
        .Include(i => i.Consultations) 
        .FirstOrDefaultAsync(d => d.Id == id);
                
        if (inspectionModel == null) 
        {
            return BadRequest(new { message = "Invalid Id" });
        }

        for (int i = 0 ; i < inspectionEditModel.Diagnoses.Count(); i++) 
           {

           var Icdrecord = await _context.Records.FirstOrDefaultAsync(d => d.Id == inspectionEditModel.Diagnoses[i].icdDiagnosisId);

           if (Icdrecord == null ) 
           {
                return BadRequest(new { message = "Invalid icdDiagnosisId" });
           }

            DiagnosisModel diagnosis = new DiagnosisModel();
            
            diagnosis.Add(Icdrecord, inspectionEditModel.Diagnoses[i] );

            inspectionModel.Diagnoses.Add(diagnosis);

           }
            Console.WriteLine(inspectionModel.Complaints);
            inspectionModel.Update(inspectionEditModel);
            Console.WriteLine(inspectionModel.Complaints);

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { status = "success", message = "Insp updated successfully" });
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message }); 
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, new ResponseModel { Status = "error", Message = ex.Message }); 
            }
        }


        /// <summary>
    /// Get the chain of medical inspections starting from the root inspection
    /// 

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
      [HttpGet("{id}/chain")]
           [Authorize] 
    public async Task< ActionResult < InspectionModel > > GetInspectionChain(Guid id) 
    {
    if (!User.Identity.IsAuthenticated)
    {
        return Unauthorized(new { status = "error", message = "Unauthorized access" });
    }

        var inspectionModel =  await _context.Inspections
        .Include(i => i.Diagnoses) 
        .Include(i => i.Patient)    
        .Include(i => i.Doctor)     
        .Include(i => i.Consultations)
        .FirstOrDefaultAsync(d => d.Id == id && (d.PreviousInspectionId == null));
        
        if (inspectionModel == null) 
        {
            return BadRequest(new { message = "Invalid Id" });
        }

        List <InspectionPreviewModel> inspectionPreviewModels = new List<InspectionPreviewModel>();
        
        Queue <InspectionModel> inspectionQueue = new Queue<InspectionModel>();
        
        inspectionQueue.Enqueue(inspectionModel);

        while (inspectionQueue.Count > 0)
        {
            var inspection = inspectionQueue.Dequeue();
            
            var childInspections = _context.Inspections
            .Include(i => i.Diagnoses) 
            .Include(i => i.Patient)    
            .Include(i => i.Doctor)     
            .Include(i => i.Consultations)
            .Where(i => i.PreviousInspectionId == inspection.Id).ToList();


            if (inspectionPreviewModels.Count() > 0 || inspection.PreviousInspectionId == inspectionModel.Id)
            {
                var mainDiagnosis = inspection.Diagnoses.FirstOrDefault(d => d.Type == DiagnosisType.Main);
                

                if (mainDiagnosis != null) 
                {
                    bool Chain = true;
                    bool Nested = false; 

                if (childInspections.Count() > 0) 
                {
                    Chain = false;
                    Nested = true;
                }
                InspectionPreviewModel inspectionPreviewModel = new InspectionPreviewModel(inspection, mainDiagnosis, Chain, Nested );
                inspectionPreviewModels.Add(inspectionPreviewModel);
                }
            }


            foreach (var child in childInspections)
            {
                inspectionQueue.Enqueue(child);
            }

        }

        try 
        {
            return Ok(inspectionPreviewModels);
        }
            catch 
        {
            return StatusCode(500, new ResponseModel { Status = "error", Message = "JWT key not found" }); 
        }
    }
    
    private async Task<(PatientModel? Patient, DoctorModel? Doctor, string? ErrorMessage)> GetPatientAndDoctor(Guid id)
    {
        var patient = await _context.Patients
            .FirstOrDefaultAsync(d => d.Id == id);

        if (patient == null)
            return (null, null, "Invalid Patient");

        var doctorIdClaim =
            HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);

        if (doctorIdClaim == null)
            return (null, null, "Invalid token");

        var doctorId = Guid.Parse(doctorIdClaim.Value);

        var doctor = await _context.Doctors.FindAsync(doctorId);

        if (doctor == null)
            return (null, null, "Invalid Doctor");

        return (patient, doctor, null);
    }

    private InspectionModel CreateInspectionModel(InspectionCreateModel inspection, DoctorModel doctor, PatientModel patient)
    {
        var inspectionData = new InspectionData
        {
            Date = inspection.Date,
            Anamnesis = inspection.Anamnesis,
            Complaints = inspection.Complaints,
            Treatment = inspection.Treatment,
            Conclusion = inspection.Conclusion,
            NextVisitTime = inspection.NextVisitTime,
            DeathDate = inspection.DeathDate
        };

        InspectionModel inspectionModel = new InspectionModel();

        inspectionModel.Add(inspectionData, doctor, patient);

        Console.WriteLine(inspectionModel.Doctor.Id);
        
        return inspectionModel;
    }
    
    private async Task<string?> SetPreviosInspection(InspectionCreateModel inspection, InspectionModel inspectionModel)
    {
        var previousInspection = await _context.Inspections.Include(i => i.Diagnoses)
            .Include(i => i.Patient)  
            .Include(i => i.Doctor)
            .Include(i => i.Consultations)
            .FirstOrDefaultAsync(i => i.Id == inspection.PreviousInspectionId);

        if (previousInspection != null)
        {
            if (previousInspection.BaseInspectionId == null)
            {
                inspectionModel.AddId(
                    inspectionModel.PreviousInspectionId);
            }
            else
            {
                inspectionModel.AddId(
                    previousInspection.BaseInspectionId);
            }

            inspectionModel.AddPrevious(
                inspectionModel.PreviousInspectionId);
        }
        else if (previousInspection == null && !String.IsNullOrEmpty(inspectionModel.PreviousInspectionId.ToString()))
        {
            return "Invalid PreviousInspectionId";
        }

        return null;
    }
    
    
    private async Task<string?> AddDiagnosesToInspection(InspectionCreateModel inspection, InspectionModel inspectionModel)
    {
        foreach (var diagnosis in inspection.Diagnoses)
        {
        
            var icdRecord = await _context.Records.FindAsync(diagnosis.icdDiagnosisId);
        
            if (icdRecord == null)
            {
            
                return  $"Invalid icdDiagnosisId {diagnosis.icdDiagnosisId}";
            
            }
            DiagnosisModel diagnosisModel = new DiagnosisModel();
        
            diagnosisModel.Add(icdRecord, diagnosis);
            _context.Diagnoses.Add(diagnosisModel);
        
            inspectionModel.Diagnoses.Add(diagnosisModel);
        
        }
        return null;
    }
    
    private async Task<string?> AddConsultationsToInspection(InspectionCreateModel inspection, InspectionModel inspectionModel, DoctorModel doctor)
    {
        foreach (var consultation in inspection.Consultations)
        {
            var speciality = await _context.Spacialities.FindAsync(consultation.SpecialityId);

            if (speciality == null)
            {
                return "Speciality invalid";
            }

            var inspectionCommentModel = new InspectionCommentModel();
            inspectionCommentModel.Add(consultation.Comment, doctor);

            CommentModel commentModel = new CommentModel();
            commentModel.Add(inspectionCommentModel);

            _context.Comments.Add(commentModel);

            var inspectionConsultationModel = new InspectionConsultationModel();

            inspectionConsultationModel.Add(speciality, inspectionModel.Id, inspectionCommentModel);

            inspectionConsultationModel.AddComments();

            inspectionModel.Consultations.Add(inspectionConsultationModel);

            ConsultationModel consultationModel = new ConsultationModel();

            consultationModel.Add(inspectionConsultationModel);
            consultationModel.Comments.Add(commentModel);

            _context.Consultations.Add(consultationModel);
        }

        return null;
    }
    
    
    private async Task<ActionResult<Guid>> SaveInspection(InspectionModel inspectionModel)
    {
        try
        {
            await _context.Inspections.AddAsync(inspectionModel);
            await _context.SaveChangesAsync();

            return Ok(inspectionModel.Id);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new ResponseModel
            {
                Status = "error",
                Message = ex.Message
            });
        }
    }
    
    /// <summary>
    /// Create inspection for specifed patient
    /// </summary>
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]

    [HttpPost("~/api/Patients/{id}/inspections")]
    [HttpPost("~/api/Patients/{id}/inspections")]
    [Authorize]
    public async Task<ActionResult<Guid>> CreateInspection(Guid id, [FromBody] InspectionCreateModel inspection)
    {

        var (patient, doctor, errorMessage) = await GetPatientAndDoctor(id);
       
        if (patient == null)
            return BadRequest(new { errorMessage });
        if (doctor == null)
            return BadRequest(new { errorMessage });
       
        var inspectionModel = CreateInspectionModel(inspection, doctor, patient);
       
        var previosInspectionError = await SetPreviosInspection(inspection, inspectionModel);
       
        if (previosInspectionError != null)
            return BadRequest(new {message = previosInspectionError });
       
        var diagnosisError = await AddDiagnosesToInspection(inspection, inspectionModel);
       
        if (diagnosisError != null)
            return BadRequest(new {message = diagnosisError});
       
        var consultationError = await AddConsultationsToInspection(inspection, inspectionModel, doctor);
       
        if (consultationError != null)
            return BadRequest(new {message = consultationError});
       
        return await SaveInspection(inspectionModel);
       

    }
    
     [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]   
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    [HttpGet("{id}/inspections/search")]
         [Authorize] 
    public async Task<ActionResult<List<InspectionShortModel>>> GetShortInspection(  Guid id, [FromQuery] string Request ) 
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new { status = "error", message = "Invalid arguments" });
        }

        var patient = await _context.Patients.FirstOrDefaultAsync(d => d.Id == id);
    
        if (patient == null)
        {
            return BadRequest(new { message = "Invalid Id" });
        }

        var diagnoses = await _context.Diagnoses
            .Where(d => d.Name.Contains(Request) || d.Code.Contains(Request))
            .ToListAsync();

        if (!diagnoses.Any())
        {
            return BadRequest(new { message = "Invalid Diagnosis" });
        }

        var diagnosisIds = diagnoses.Select(d => d.Id).ToList();

        var inspections = await _context.Inspections
            .Include(i => i.Diagnoses) 
            .Include(i => i.Patient)    
            .Include(i => i.Doctor)     
            .Include(i => i.Consultations)
            .Where(i => i.Patient.Id == patient.Id && i.Diagnoses.Any(d => diagnosisIds.Contains(d.Id)))
            .ToListAsync();

        if (!inspections.Any())
        {
            return NotFound(new { message = "No inspections found for the specified diagnosis" });
        }

        var inspectionShortModels = inspections.Select(i => new InspectionShortModel
        {
            Id = i.Id,
            CreateTime = i.CreateTime,
            Date = i.Date,
            Diagnosis = i.Diagnoses.FirstOrDefault(d => diagnosisIds.Contains(d.Id))
        }).ToList();

        try {

            return Ok(inspectionShortModels); 
    
        }
        catch (Exception e)
        {
            Console.Error.WriteLine($"Error registering doctor: {e}");
            return StatusCode(500, new ResponseModel { Status = "error", Message = e.Message }); 
        }
    }



}

[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]

public class ConsultationController : ControllerBase
{
    private readonly ApplicationContext _context;


    public ConsultationController(ApplicationContext context)
    {

        _context = context;
    }

/// <summary>
    /// Get concrete consultation
    /// </summary>
    /// 

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
      [HttpGet("{id}")]
           [Authorize] 

        public async Task < ActionResult < ConsultationModel >> GetCons(Guid id )  {
            
        if (!User.Identity.IsAuthenticated)
        {
            return Unauthorized(new { status = "error", message = "Unauthorized access" });
        }   
        
        var Cons =  await _context.Consultations
        .Include(i => i.Comments)
        .FirstOrDefaultAsync(d => d.Id == id );

        if (Cons == null) 
        {
            return BadRequest (new { message = "Invalid Id or Consultation didnt find" });
        }
            
        try 
        {
            return Ok(Cons);

        }
        catch 
        {
            return StatusCode(500, new ResponseModel { Status = "error", Message = "JWT key not found" }); 
        }
        
        }




    /// <summary>
    /// Edit comment
    /// </summary>
    /// 

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
      [HttpPut("comment/{id}")]
           [Authorize] 

        public async Task < ActionResult > PutCons(Guid id , [FromBody] InspectionCommentCreateModel inspectionCommentCreateModel)  
        {
            
        if (!User.Identity.IsAuthenticated)
        {
            return Unauthorized(new { status = "error", message = "Unauthorized access" });
        }   
        
        var Com =  await _context.Comments.FirstOrDefaultAsync(d => d.Id == id );


        if (Com == null) 
        {
            return BadRequest (new { message = "Invalid Id or Comment didnt find" });
        }

        Com.Update(inspectionCommentCreateModel.Content);

        try 
        {
            await _context.SaveChangesAsync();
            return Ok(200);

        }
        catch 
        {
            return StatusCode(500, new ResponseModel { Status = "error", Message = "JWT key not found" }); 
        }
        }



/// <summary>
    /// Add comment to concrete consultation 
    /// </summary>
    /// 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
      [HttpPost("{id}/comment")]
           [Authorize] 

        public async Task < ActionResult < CommentModel > > PostCons(Guid id , [FromBody] CommentCreateModel commentCreateModel)  
        {
            
        if (!User.Identity.IsAuthenticated)
        {
            return Unauthorized(new { status = "error", message = "Unauthorized access" });
        }   
        
        var Cons =  await _context.Consultations
                .Include(i => i.Comments)
.FirstOrDefaultAsync(d => d.Id == id );


        if (Cons == null) 
        {
            return BadRequest (new { message = "Invalid Id or Consultation didnt find" });
        }
            
        bool exists = await _context.Comments
        .AnyAsync(c => c.Id == commentCreateModel.ParentId);

        if (!exists) 
        {
            return BadRequest (new { message = "Invalid ParentId" });
        }

        CommentModel commentModel = new CommentModel();
        
        var doctorIdClaim = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier);
            
            if (doctorIdClaim == null)
            {
                return BadRequest(new { message = "Invalid token" });
            }

            var doctorId = Guid.Parse(doctorIdClaim.Value);

            var doctor = await _context.Doctors.FindAsync(doctorId);

            if (doctor == null) 
            {
                
                return BadRequest(new { message = "Invalid doctor" });

            }

            commentModel.AddCom(commentCreateModel, doctor);

            
        try 
        {
            Cons.Comments.Add(commentModel);
            _context.Comments.Add(commentModel);
            await _context.SaveChangesAsync();
            return Ok(commentModel.Id);

        }
        catch 
        {
            return StatusCode(500, new ResponseModel { Status = "error", Message = "JWT key not found" }); 
        }
        }



}


    [Route("api/Doctor")]
    [ApiController]
    [Produces("application/json")]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationContext _context;
        private const int TokenExpirationMinutes = 30;
        private readonly ITokenRevocationService _tokenRevocationService;

        public AuthController(ApplicationContext context, ITokenRevocationService tokenRevocationService)
        {
            _context = context;
            _tokenRevocationService = tokenRevocationService;
        }

        
        /// <summary>
        /// Register new user
        /// </summary>
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("register")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateDoctor([FromBody] DoctorRegisterModel doctorR) 
        {
            DoctorModel doctor = new DoctorModel();
            if (!ModelState.IsValid) 
            {
                return BadRequest(new { status = "error", message = "Invalid arguments" });
            }


        
        
            doctor.Add(doctorR.Name, doctorR.Birthday, doctorR.Email, doctorR.Gender, doctorR.Phone);
            doctor.AddP(doctorR.Password);
      

            bool isEmailUnique = _context.Doctors.Any(d => d.Email == doctor.Email);

            if (isEmailUnique) 
            {
                return BadRequest(new { status = "error", message = "Email is already exists" });
            }

            bool isSpeciality = _context.Spacialities.Any(d => d.Id == doctorR.Speciality);

            if (!isSpeciality) 
            {
                return BadRequest(new { status = "error", message = "Speciality isnt" });
            }

            try
            {
                await _context.Doctors.AddAsync(doctor);

                int r = await _context.SaveChangesAsync();

            
                var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY");

                if (string.IsNullOrEmpty(jwtKey))
                {
                    throw new InvalidOperationException("JWT_KEY не установлен в переменных окружения.");
                }

                var tokenString = GenerateJwtToken(
                    doctor,
                    DateTime.UtcNow.AddHours(1),
                    jwtKey
                );

                return Ok(new { Token = tokenString }); 
            }
            catch (Exception e)
            {
                Console.Error.WriteLine($"Error registering doctor: {e}");
                return StatusCode(500, new ResponseModel { Status = "error", Message = e.Message }); 
            }
        }
        
        private string GenerateJwtToken(DoctorModel doctor, DateTime expiration, string jwtKey)
        {
            var key = Encoding.ASCII.GetBytes(jwtKey);

            var tokenHandler = new JwtSecurityTokenHandler();

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, doctor.Id.ToString()),
                    new Claim(ClaimTypes.Email, doctor.Email.Value),
                }),
                Expires = expiration,
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                )
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        
        
        /// <summary>
        /// Log in to the sysytem
        /// </summary> 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("login")]
        [AllowAnonymous]
        
        public async Task<IActionResult> LoginDoctor([FromBody] LoginCredentialsModel doctorLogin)
        {
            if (!ModelState.IsValid) 
            {
                return BadRequest(new { status = "error", message = "Invalid arguments" });
            }


            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Email == doctorLogin.Email);
        

            if (doctor == null || !BCrypt.Net.BCrypt.Verify(doctorLogin.Password, doctor.PasswordH))
            {
                return Unauthorized(new { status = "error", message = "Invalid email or password" });
            }

            var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY");

            if (string.IsNullOrEmpty(jwtKey))
            {
                return StatusCode(500, new { status = "error", message = "JWT key not found" });
            }

            var TokenString = GenerateJwtToken(
                doctor,
                DateTime.UtcNow.AddMinutes(TokenExpirationMinutes),
                jwtKey
            );
            try 
            {
                return Ok(new
                {
                    status = "success",
                    message = "Doctor logged in successfully",
                    Token = TokenString,
                });
            }
            catch(Exception e){
                Console.Error.WriteLine($"Error loggin doctor: {e}");

                return StatusCode(500, new ResponseModel { Status = "error", Message = e.Message }); 
            }
        }
        
        /// <summary>
        /// Log out sysytem user
        /// </summary>
        /// 
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpPost("logout")]
        [Authorize]
        public IActionResult LogoutDoctor()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Unauthorized(new { status = "error", message = "Unauthorized access" });
            }
            var token = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
    
            if (string.IsNullOrEmpty(token))
            {
                return BadRequest(new { message = "Token is required" });
            }

            if (!_tokenRevocationService.RevokeToken(token))
            {
                return BadRequest(new { message = "Token has already been revoked" });
            }

            return Ok(new { message = "Logout successful" });

        }
    }
}






