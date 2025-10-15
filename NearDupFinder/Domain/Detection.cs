namespace Domain;

public class Detection
{

    private Item _item1;
    private Item _item2;
    private DateTime _end;
    

    public Detection()
    {
    }

    public int Item1 { get; set; }
    public int Item2 { get; set; }
    
    public DateTimeOffset End { get; set; }


public void EndDetection(int itemA, int itemB)
{
        Item1 = itemA;
        Item2 = itemB;
        End = DateTimeOffset.UtcNow;
    } 
}