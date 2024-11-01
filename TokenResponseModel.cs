using System.ComponentModel.DataAnnotations;

public class TokenResponseModel {

    [Required]
    [StringLength(int.MaxValue, MinimumLength = 1)]
    public string Token {get; set;}

    [Required]
    [StringLength(int.MaxValue, MinimumLength = 1)]
     public string RefreshToken { get; set; } 
}