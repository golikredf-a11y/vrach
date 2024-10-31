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


namespace MyApi.MapControllers 
{

[Route("api/[controller]")]
[ApiController]

public class PatientsController : ControllerBase
{
    private readonly ApplicationContext _context;

    public PatientsController(ApplicationContext context)
    {
        _context = context;
    }


    [HttpPost]
    public async Task <IActionResult> CreatePatient(PatientModel patient)
    {
        
        if (patient.Birthday == null 
        || patient.Name == null ) 
        {
            return BadRequest(new { status = "error", message = "Invalid arguments" }); 
        }
        
            patient.Id = Guid.NewGuid();
            await _context.Patients.AddAsync(patient);
        
    
        try 
        {
            await _context.SaveChangesAsync(); 
            return Ok(patient.Id.ToString()); 
        }
        catch (Exception ex) 
        {
            return StatusCode(500, new { status = "error", message = ex.Message }); 
        }
    }

    [HttpGet]
    public ActionResult<List<PatientModel>> GetPatients()
    {
        return _context.Patients.ToList();
    }
}


[Route("api/[controller]")]
[ApiController]
public class DoctorController : ControllerBase
{
    private readonly ApplicationContext _context;
    private readonly IConfiguration _configuration; // Для хранения секретного ключа
    private readonly IConnectionMultiplexer _redis;

    public DoctorController(ApplicationContext context, IConfiguration configuration, IConnectionMultiplexer redis)
    {
        _redis = redis;
        _context = context;
        _configuration = configuration;
    }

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
            
            return Ok(new { status = "success", message = "Doctor registered successfully", token = tokenString });

        }

        catch (Exception e)
        {
            return StatusCode(500, new { status = "error", message = e.Message });
        }

        }
    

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

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile([FromHeader(Name = "Authorization")] string token)
    {
        foreach (DoctorModel doctor in  _context.Doctors)    
        {
            if (doctor != null )
            {
                var profile = new
                {
                id = doctor.Id,
                createTime = DateTime.UtcNow,
                name = doctor.Name,
                birthday = doctor.Birthday,
                gender = doctor.Gender.ToString(),
                email = doctor.Email,
                phone = doctor.Phone
                };

                return Ok(profile);
            } 
        }
        return Unauthorized(new { status = "error", message = "Invalid token" });
    }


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



