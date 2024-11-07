public class PageInfoModel 
{
    public int Size {get; set;} 
    public int Count {get; set; }    

    public int Current {get; set; }  
    public void Add( int size, int current) 
    {
        Size = size;
        Current = current;
    }  
    public void AddCount(int count) {        
        Count = count;

    }
    
}