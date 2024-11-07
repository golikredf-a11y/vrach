using System.ComponentModel.DataAnnotations;


public class RevocationFillter 
{
    public string Request {get;set;} ="";

    public int Page {get;set;} = 1;

    public int Size {get; set;} =5;
}