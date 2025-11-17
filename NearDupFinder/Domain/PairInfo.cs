namespace Domain;

public class PairInfo
{
    public int Id { get; set; } 

    public int IdA { get; private set; }
    public int IdB { get; private set; }
    
    public double JaccardTitle { get; private set; }
    public double JaccardDescription { get; private set; }
    public double BrandSimilarity { get; private set; }
    public double ModelSimilarity { get; private set; }
    public double Score { get; private set; }
    
    public List<string>? TokensTitleA { get; }
    public List<string>? TokensTitleB { get; }
    public List<string>? TokensTitleShared { get; }
    
    public List<string>? TokensDescriptionA { get; }
    public List<string>? TokensDescriptionB { get; }
    public List<string>? TokensDescriptionShared { get; }
    
    public string? Type { get; }
    private int _catalogueId; 
    public int CatalogueId 
    {
        get => _catalogueId;
        set => _catalogueId = value;
    }
    
    public PairInfo(
        int idA, 
        int idB,
        double jaccardTitle, 
        double jaccardDescription, 
        double brandSimilarity, 
        double modelSimilarity, 
        double score, 
        List<string>  tokensTitleA, 
        List<string> tokensTitleB, 
        List<string> tokensTitleShared, 
        List<string> tokensDescriptionA,
        List<string> tokensDescriptionB, 
        List<string> tokensDescriptionShared, 
        string type)
    {

        IdA = idA;
        IdB = idB;
        
        JaccardTitle = jaccardTitle;
        JaccardDescription = jaccardDescription;
        BrandSimilarity = brandSimilarity;
        ModelSimilarity = modelSimilarity;
        Score = score;
        
        TokensTitleA = tokensTitleA;
        TokensTitleB = tokensTitleB;
        TokensTitleShared = tokensTitleShared;
        TokensDescriptionA = tokensDescriptionA;
        TokensDescriptionB = tokensDescriptionB;
        TokensDescriptionShared = tokensDescriptionShared;
        
        Type = type;
    }
    
    public PairInfo(int idA, int idB)
    {
        IdA = idA;
        IdB = idB;

        TokensTitleA = new List<string>();
        TokensTitleB = new List<string>();
        TokensTitleShared = new List<string>();
        TokensDescriptionA = new List<string>();
        TokensDescriptionB = new List<string>();
        TokensDescriptionShared = new List<string>();
    }
    
    public PairInfo() : this(0, 0) { }
}