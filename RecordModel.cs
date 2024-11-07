using Microsoft.Identity.Client;
using Newtonsoft.Json; 
using System.Collections.Generic;
using System.IO;

public class Icd10RecordModel 
{

    [JsonProperty("Id")]

    public int Id {get;set;}
    [JsonProperty("REC_CODE")]

    public string REC_CODE {get;set;}
        [JsonProperty("MKB_CODE")]

  public string MKB_CODE {get; set;}
      [JsonProperty("MKB_NAME")]

  public string MKB_NAME {get;set;}

      [JsonProperty("ID_PARENT")]

  public string? ID_PARENT {get ; set;}

    [JsonProperty("ACTUAL")]

    public int Actual { get; set; }

        [JsonProperty("DATE")]

    public string? Date {get;set;}

}


public class JsonReader
{

    public static List<Icd10RecordModel> GetList () 
    {
         
        List<Icd10RecordModel> Records = new List<Icd10RecordModel>();
        try
        {
            string jsonData = File.ReadAllText("/Users/vaceslav/EmailRep/1.2.643.5.1.13.13.11.1005_2.27 2.json");
            var jsonDataParsed = JsonConvert.DeserializeObject<RootObject>(jsonData); 

            if (jsonDataParsed?.records != null)
            {
                Records = jsonDataParsed.records;
            }
            else
            {
                Console.WriteLine("Раздел 'records' не найден в JSON.");
            }

        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"file is not valid.");
        }
        
        return Records; 

    } 

    public static List <Icd10RecordModel> GetParents() 
    {
        return GetList().Where(r => string.IsNullOrEmpty(r.ID_PARENT)).ToList();
    }

    // public static Icd10RecordModel FindRecordById(int id)
    // {
    //     List<Icd10RecordModel> records = GetList();
    //     return records.FirstOrDefault(r => r.Id == id); 
    // }
    private readonly ApplicationContext _context; 

    public JsonReader(ApplicationContext context)
    {
        _context = context;
        
    }

    public void AddRecordsToDatabase() 
    {
        List<Icd10RecordModel> recordsToAdd = new List<Icd10RecordModel>();
        try
        {
            string jsonData = File.ReadAllText("/Users/vaceslav/EmailRep/1.2.643.5.1.13.13.11.1005_2.27 2.json");
            var jsonDataParsed = JsonConvert.DeserializeObject<RootObject>(jsonData);

            if (jsonDataParsed?.records != null)
            {
                foreach (var record in jsonDataParsed.records)
                {
                    if (_context.Records.Any(r => r.REC_CODE == record.REC_CODE) == false)
                    {
                        recordsToAdd.Add(record);
                    }
                }
                _context.Records.AddRange(recordsToAdd);
                _context.SaveChanges();
            }
            else
            {
                Console.WriteLine("Раздел 'records' не найден в JSON.");
            }

        }
        catch (FileNotFoundException)
        {
            Console.WriteLine($"file is not valid.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка добавления данных в базу данных: {ex.Message}");
        }
    }
}


public class RootObject
{
    public List<Icd10RecordModel> records { get; set; }
}