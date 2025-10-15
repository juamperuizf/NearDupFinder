namespace Domain;

public class Detection
{

    private Item _item1;
    private Item _item2;
    private DateTime _end;
    private string _brand;
    private string _model;
    private string _category;
    

    public Detection()
    {
        ChangeBrand = false;
        ChangeModel =  false;
        ChangeCategory = false;
    }

    public int Item1 { get; set; }
    public int Item2 { get; set; }
    
    public DateTimeOffset End { get; set; }
    
    public string Brand { get; set; }
    
    public string Model { get; set; }
    
    public string Category { get; set; }
    
    public bool ChangeBrand { get; set; }
    public bool ChangeModel { get; set; }
    public bool ChangeCategory { get; set; }


public void EndDetection(int itemA, int itemB)
{
        Item1 = itemA;
        Item2 = itemB;
        End = DateTimeOffset.UtcNow;
    }

}