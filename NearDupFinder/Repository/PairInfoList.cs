namespace Repository;
using Domain;

public class PairInfoList
{
    
    private List<PairInfo> _pairs;
    // private Catalog _catalog;
    public List<PairInfo> Pairs 
    { 
        get => _pairs; 
        private set => _pairs = value; 
    }


    public void AddPair(PairInfo pi)
    {
        
        //Agregar de forma descendiente por score
        //en caso de empate el que tenga menor id va primero 

        int index = 0;
        while (index < _pairs.Count && (
               (_pairs[index].Score > pi.Score)||
               (_pairs[index].Score == pi.Score && (_pairs[index].IdA <= pi.IdA || _pairs[index].IdB < pi.IdB))))
        {
            
            
        if(_pairs[index].IdA == pi.IdA && _pairs[index].IdB == pi.IdB){
         throw new ArgumentException("El par ya fue agregado a la lista");
        }
            index++;
        }
        _pairs.Insert(index, pi);
    }
    
    
    public PairInfoList()
    {
        this.Pairs = new List<PairInfo>();
    }
}