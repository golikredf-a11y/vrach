public class InspectionPagedListModel 
{
    public PageInfoModel Pagination {get; set;} = new PageInfoModel ();

    public List <InspectionPreviewModel> Inspections {get; set;} = new List<InspectionPreviewModel>();

}