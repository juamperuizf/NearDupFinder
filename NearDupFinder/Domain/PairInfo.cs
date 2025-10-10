namespace Domain;

public class PairInfo
{
    private int _idA;
    private int _idB;
    private double _jaccardTitle;
    private double _jaccardDescription;
    private double _brandEq;
    private double _modelEq;
    private double _score;
    private List<string> _tokensTitleA;
    private List<string> _tokensTitleB;
    private List<string> _tokensTitleShared;
    private List<double> _tokensDescriptionA;
    private List<double> _tokensDescriptionB;
    private List<double> _tokensDescriptionShared;
    private string _type;

    public int IdA { get; set; }
    public int IdB { get; set; }
    public double JaccardTitle { get; set; }
    public double JaccardDescription { get; set; }
    public double BrandEq { get; set; }
    public double ModelEq { get; set; }
    public double Score { get; set; }
    
    public List<string> TokensTitleA { get; set; }
    public List<string> TokensTitleB { get; set; }
    public List<string> TokensTitleShared { get; set; }
    public List<string> TokensDescriptionA { get; set; }
    public List<string> TokensDescriptionB { get; set; }
    public List<string> TokensDescriptionShared { get; set; }
    public string Type { get; set; }
    
    public PairInfo(int idA, int idB, double jaccardTitle, double jaccardDescription, double brandEq, double modelEq, double score, 
        List<string>  tokensTitleA, List<string> tokensTitleB, List<string> tokensTitleShared, List<string> tokensDescriptionA,
        List<string> tokensDescriptionB, List<string> tokensDescriptionShared, string type)
    
    {

        this.IdA = idA;
        this.IdB = idB;
        this.JaccardTitle = jaccardTitle;
        this.JaccardDescription = jaccardDescription;
        this.BrandEq = brandEq;
        this.ModelEq = modelEq;
        this.Score = score;
        this.TokensTitleA = tokensTitleA;
        this.TokensTitleB = tokensTitleB;
        this.TokensTitleShared = tokensTitleShared;
        this.TokensDescriptionA = tokensDescriptionA;
        this.TokensDescriptionB = tokensDescriptionB;
        this.TokensDescriptionShared = tokensDescriptionShared;
        this.TokensDescriptionShared = tokensDescriptionShared;
        this.Type = type;


    }
    public PairInfo()
    {

    }
    
    public PairInfo(int idA, int idB)
    {
        this.IdA = idA;
        this.IdB = idB;
    }
}