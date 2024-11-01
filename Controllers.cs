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
public async Task<IActionResult> CreatePatient(PatientCreateModel patientC)
{
    // Проверка авторизации (например, если требуется аутентификация)
    if (!User .Identity.IsAuthenticated)
    {
        return Unauthorized(new { status = "error", message = "Unauthorized access" });
    }

    // Проверка входных данных
    if (patientC == null)
    {
        return BadRequest(new { status = "error", message = "Patient data cannot be null" });
    }

    if (string.IsNullOrWhiteSpace(patientC.Name) || patientC.Birthday == null)
    {
        return BadRequest(new { status = "error", message = "Invalid arguments: Name and Birthday are required" });
    }

    // Создание нового пациента
    PatientModel patient = new PatientModel
    {
        Id = Guid.NewGuid(),
        Birthday = patientC.Birthday,
        Gender = patientC.Gender,
        Name = patientC.Name // Исправлено: здесь должно быть patientC.Name, а не patientC.Gender
    };

    try
    {
        // Добавление пациента в контекст
        await _context.Patients.AddAsync(patient);
        await _context.SaveChangesAsync();
        return Ok(patient.Id);
    }
    catch (DbUpdateException dbEx)
    {
        // Обработка ошибок базы данных
        return StatusCode(500, new { status = "error", message = "Database error: " + dbEx.Message });
    }
    catch (Exception ex)
    {
        // Обработка других ошибок
        return StatusCode(500, new { status = "error", message = "An unexpected error occurred: " + ex.Message });
    }
}



/// <summary>
/// Get patients list
/// </summary>
    [HttpGet]
    public ActionResult<List<PatientPagedListModel > > GetPatients([FromQuery] PatientFilterParameters filterParameters)
    {
        
        var patients = _patientService.GetPatients(filterParameters.Name);
        return Ok(patients);
    }

/// <summary>
/// Create inspection for specifed patient
/// </summary>
    [HttpPost("{id}/inspections")]

    public async Task <IActionResult> AddInsp(Guid id, [FromBody] InspectionCreateModel inspection) 
    {
        var patient = await _context.Patients.FirstOrDefaultAsync(d => d.Id == id);

        InspectionModel inspectionModel = new InspectionModel();
        
        if (patient != null) 
        {
            inspectionModel.Date = inspection.Date;
            inspectionModel.Anamnesis = inspection.Anamnesis;
            inspectionModel.Complaints = inspection.Complaints;
            inspectionModel.Treatment = inspection.Treatment;
            inspectionModel.Conclusion = inspection.Conclusion;
            inspectionModel.NextVisitTime = inspection.NextVisitTime;
            inspectionModel.DeathDate = inspection.DeathDate;
            inspectionModel.PreviousInspectionId = inspection.PreviousInspectionId;
            inspectionModel.Consultations = inspection.Consultations;
            inspectionModel.Diagnoses = inspection.Diagnoses;
            inspectionModel.Id = Guid.NewGuid();
            inspectionModel.CreateTime = DateTime.Now;
            inspectionModel.Patient = patient;
            inspectionModel.BaseInspectionId = Guid.NewGuid();

        }
        try 
        {
        
            await _context.Inspections.AddAsync(inspectionModel);
            await _context.SaveChangesAsync(); 
            return Ok(inspectionModel.Id); 
        }
        catch (Exception ex) 
        {
            return StatusCode(500, new { status = "error", message = ex.Message }); 
        }









    }

}


[Route("api/[controller]")]
[ApiController]
[Produces("application/json")]

public class DoctorController : ControllerBase
{
    private readonly ApplicationContext _context;
    private readonly IConfiguration _configuration; 
    private readonly IConnectionMultiplexer _redis;

    public DoctorController(ApplicationContext context, IConfiguration configuration, IConnectionMultiplexer redis)
    {
        _redis = redis;
        _context = context;
        _configuration = configuration;
    }
    /// <summary>
    /// Register new user
    /// </summary>
    [HttpPost("register")]
        public async Task <IActionResult> CreateDoctor( [FromBody] DoctorRegisterModel doctorR) 
        {
            DoctorModel doctor = new DoctorModel();
            if (doctorR.Name == null || doctorR.Password.Length < 6 || doctorR.Email.Length < 1) 
            {
                return BadRequest(new { status = "error", message = "Invalid arguments" });
            }
             
            doctor.Id = Guid.NewGuid();
            doctor.Name = doctorR.Name;
            string salt = BCrypt.Net.BCrypt.GenerateSalt();
            doctor.PasswordH = BCrypt.Net.BCrypt.HashPassword(doctorR.Password, salt);;
            doctor.Birthday = doctorR.Birthday;
            doctor.Gender = doctorR.Gender;
            doctor.Phone = doctorR.Phone;
            doctor.Email = doctorR.Email;
            doctor.Speciality = Guid.NewGuid();


            await _context.Doctors.AddAsync(doctor);

            try
        {
            await _context.SaveChangesAsync();

            var tokenHandler = new JwtSecurityTokenHandler();

            var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY");
            
            if (string.IsNullOrEmpty(jwtKey))
            {
                return StatusCode(500, new { status = "error", message = "JWT key not found" }); 
            }

            var key = Encoding.ASCII.GetBytes(jwtKey);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, doctor.Id.ToString()), 
                }),

                Expires = DateTime.UtcNow.AddDays(365), 
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            var refreshToken = Guid.NewGuid().ToString();
            var db = _redis.GetDatabase();
            await db.StringSetAsync(refreshToken, doctor.Id.ToString(), TimeSpan.FromDays(365)); 
            
            return Ok(new TokenResponseModel { Token = tokenString, RefreshToken = refreshToken }); // Return both tokens
        }

        catch (Exception e)
        {
            Console.Error.WriteLine($"Error registering doctor: {e}");
            return StatusCode(500, new ResponseModel { Status = "error", Message = "An unexpected error occurred." });
        }

        }
    
    /// <summary>
    /// Log in to the sysytem
    /// </summary> 
  [HttpPost("login")]
    public async Task<IActionResult> LoginDoctor([FromBody] LoginCredentialsModel doctorLogin)
    {
        if (string.IsNullOrEmpty(doctorLogin.Email) || string.IsNullOrEmpty(doctorLogin.Password))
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

        bool isValidPassword = BCrypt.Net.BCrypt.Verify(doctorLogin.Password, doctor.PasswordH);

        if (!isValidPassword)
        {
            return Unauthorized(new { status = "error", message = "Invalid email or password" });
        }
        
        var key = Encoding.ASCII.GetBytes(jwtKey);
        var tokenHandler = new JwtSecurityTokenHandler();
        var accessTokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new Claim[]
            {
                new Claim(ClaimTypes.NameIdentifier, doctor.Id.ToString()),
            }),
            Expires = DateTime.UtcNow.AddMinutes(30), 
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var accessToken = tokenHandler.CreateToken(accessTokenDescriptor);
        var accessTokenString = tokenHandler.WriteToken(accessToken);


        var refreshToken = Guid.NewGuid().ToString();
        var db = _redis.GetDatabase();
        await db.StringSetAsync(refreshToken, doctor.Id.ToString(), TimeSpan.FromDays(365)); 


        return Ok(new
        {
            status = "success",
            message = "Doctor logged in successfully",
            accessToken = accessTokenString,
            refreshToken = refreshToken
        });
    }
    /// <summary>
    /// Log out sysytem user
    /// </summary>
    [HttpPost("logout")]
    public async Task<IActionResult> LogoutDoctor([FromHeader(Name = "Authorization")] string refreshToken)
    {
        if (string.IsNullOrEmpty(refreshToken))
        {
            return BadRequest(new { status = "error", message = "Refresh token is missing" });
        }

        var db = _redis.GetDatabase();
        await db.KeyDeleteAsync(refreshToken);

        return Ok(new { status = "success", message = "Doctor logged out successfully" });
    }

        /// <summary>
        /// Get User profile
        /// </summary>
        [HttpGet("profile")]
    public async Task<IActionResult> GetProfile([FromHeader(Name = "Authorization")] string accessToken)
    {
         try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(_configuration["JWT_KEY"])),
                ValidateIssuer = false, 
                ValidateAudience = false, 
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero 
            };

            SecurityToken validatedToken;
            var principal = tokenHandler.ValidateToken(accessToken, tokenValidationParameters, out validatedToken);

            var doctorIdString = principal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(doctorIdString))
            {
                return Unauthorized(new { status = "error", message = "Invalid token" });
            }

            Guid doctorId;
            if (!Guid.TryParse(doctorIdString, out doctorId))
            {
                return BadRequest(new { status = "error", message = "Invalid doctor ID in token" });
            }

             var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == doctorId);
            if (doctor == null)
            {
                return NotFound(new { status = "error", message = "Doctor not found" });
            }

            return Ok(new
            {
                status = "success",
                doctor.Name,
                doctor.Email,
                doctor.Phone,
                doctor.Birthday,
                doctor.Gender 
            });

        }
        catch (SecurityTokenExpiredException)
        {
            return Unauthorized(new { status = "error", message = "Access token expired" });
        }
        catch (SecurityTokenException)
        {
            return Unauthorized(new { status = "error", message = "Invalid access token" });
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { status = "error", message = "Internal server error" });
        }
    }
        
    

    /// <summary>
    /// Edit user Profile
    /// </summary>
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] DoctorEditModel updatedProfile)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); 
            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.Id == Guid.Parse(userId)); 
            if (doctor == null)
            {
                return NotFound();
            }

            doctor.Name = updatedProfile.Name;
            doctor.Email = updatedProfile.Email; 
            doctor.Birthday = updatedProfile.Birthday;
            doctor.Gender = updatedProfile.Gender;
            doctor.Phone = updatedProfile.Phone;


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { status = "success", message = "Profile updated successfully" });
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(500, new { status = "error", message = "Database error: " + ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = "Internal Server Error: " + ex.Message });
            }
        }
}
}



