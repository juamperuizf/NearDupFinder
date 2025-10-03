namespace Domain;

public class PairInfoList
{
    
    private List<PairInfo> _pairs;
    
    public List<PairInfo> Pairs { get; set; }
    
    public PairInfoList()
    {
        this.Pairs = new List<PairInfo>();
    }
}