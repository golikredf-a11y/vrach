namespace EmailSendings;

public class InspectionData
{
    public DateTime Date { get; set; }
    public string Anamnesis { get; set; }
    public string Complaints { get; set; }
    public string Treatment { get; set; }
    public Conclusion Conclusion { get; set; }
    public DateTime NextVisitTime { get; set; }
    public DateTime DeathDate { get; set; }
}