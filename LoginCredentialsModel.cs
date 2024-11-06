using System.ComponentModel.DataAnnotations;
using Swashbuckle.AspNetCore.SwaggerGen;
using Swashbuckle.AspNetCore.Annotations;

public class LoginCredentialsModel 
{
    [Required]
    public string Password { get; set; }
        
    [Required]
    [EmailAddress]
    public string Email { get; set; }
}