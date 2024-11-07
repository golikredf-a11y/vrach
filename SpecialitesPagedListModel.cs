public class SpecialitiesPagedListModel 
{
    public List <SpecialityModel> Specialities {get;set;} = new List<SpecialityModel>();
    public PageInfoModel Pagination {get; set;} = new PageInfoModel();

    public void Add( List < SpecialityModel > req) {
        Specialities = req;
    }
}