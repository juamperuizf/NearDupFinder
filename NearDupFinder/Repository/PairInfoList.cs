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
        
        _pairs.Add(pi);
        
        //Agregar de forma descendiente por score
        //en caso de empate el que tenga menor id va primero
/*
        int index = 0;
        while (index < _pairs.Count &&
               (_pairs[index].Score > pi.Score ||
                (_pairs[index].Score == pi.Score && _pairs[index].Id < pi.Id)))
        {
        //if(_pairs[index].Id < pi.Id){
         //throw new ArgumentException("El par ya fue agregado a la lista");
        //}
            index++;
        }
        _pairs.Insert(index, pi);
        */
    }
    
    
    public PairInfoList()
    {
        this.Pairs = new List<PairInfo>();
    }
}