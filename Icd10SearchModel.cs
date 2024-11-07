public class Icd10SearchModel 
{
    public List <Icd10RecordModel> Records {get;set;} = new List<Icd10RecordModel>();
    public PageInfoModel Pagination {get;set;} = new PageInfoModel();

    public void Add(List <Icd10RecordModel> req) {
        Records = req;
    }
}