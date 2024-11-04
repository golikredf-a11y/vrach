public class PageInfoModel 
{
    public int Size {get; set;}
    public int Count {get; set; } = 0;   

    public int Current {get; set; }  
    public void AddCount() 
    {
        Count++;
    }  
    public void SizeU (int size) 
    {
        size = size;
    }
    public void CurrU (int current) 
    {
        Current = current;
    }
}