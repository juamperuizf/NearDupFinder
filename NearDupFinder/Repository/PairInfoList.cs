namespace Repository;
using Domain;

public class PairInfoList
{
    // si se elimina un item, todos sus pares deberian ser eliminados de la lista.
    // si se cambia el catalogo del item supongo que tambien.
    // relacion catalogo PairInfoList es un atributo de catalogo la pairInfoList? o cada pair info list tiene un
    // atributo catalogo que en ese caso deberiamos o no crear una lista de lista de pairInfoList con su catalogo
    
    
    private List<PairInfo> _pairs;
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