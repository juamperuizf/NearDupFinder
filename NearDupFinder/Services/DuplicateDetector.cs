using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Repository.Interfaces; 
using Domain;

namespace Services;

public class DuplicateDetector
{
    
    private readonly ICatalogueList _catalogueRepository;

    public DuplicateDetector(ICatalogueList catalogueRepository)
    {
        ValidateRepository(catalogueRepository);
        _catalogueRepository = catalogueRepository;
    }
    private static void ValidateRepository(ICatalogueList repository)
    {
        if (repository == null)
        {
            throw new ArgumentException("El repositorio no puede ser nulo");
        }
    }


    public string Normalizate(string input) // Paso 1
    {
        string ret = input.ToLower(); //toda en minuscula
        ret = ret.Normalize(NormalizationForm.FormD); // cambiar a un formato que separa el tilde de la letra

        var sb = new StringBuilder();
        foreach (char c in ret)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            {
                // si el tipo del char es diferente a el tipo de char que pertenece el tilde
                if (!char.IsAsciiLetterOrDigit(c))
                {
                    // si el char no es ni un numero ni un digito entonces reemplazalo con un espacio
                    sb.Append(" ");
                }
                else
                {
                    sb.Append(c);
                }
            }
        }

        ret = sb.ToString().Normalize(NormalizationForm.FormC); //volvemos a la forma normal

        ret = Regex.Replace(ret, @"\s+", " ").Trim(); // saca los espacios en los extremos y los repetidos

        return ret;
    }

    public List<string> Tokenize(string input) // paso 2
    {
        return input
            .Split(' ') // separar por espacios (sabemos que no quedan tokens vacios porque fue normalizado)
            .Where(token => token.Length > 1) // Filtramos tokens de un caracter
            .ToList();
    }

    public double CalculateJaccard(List<string> tokensA, List<string> tokensB) // calcular jaccard de dos textos Paso 3
    {
        double inter = tokensA.Intersect(tokensB).Count();
        double union = tokensA.Union(tokensB).Count();
        if (union == 0)
            return 0;
        return inter / union;

    }

    public bool ExistsBrand(string brand) // A IMPLEMENTAR
    {
        return true;
    }

    public int CalculateBrandEq(string brandA, string brandB) // calcular si dos marcas existen y son iguales
    {
        string brand1 = Normalizate(brandA);
        string brand2 = Normalizate(brandB);
        if (ExistsBrand(brand1) && ExistsBrand(brand2))
        {
            if (brand1 == brand2)
            {
                return 1;
            }
        }

        return 0; // no existe una o no son iguales

    }

    public bool ExistsModel(string model) // A IMPLEMENTAR
    {
        return true;
    }

    public int CalculateModelEq(string modelA, string modelB) // calcular si dos modelos existen y son iguales
    {
        string model1 = Normalizate(modelA);
        string model2 = Normalizate(modelB);
        if (ExistsModel(model1) && ExistsModel(model2))
        {
            if (model1 == model2)
            {
                return 1;
            }
        }

        return 0; // no existe una o no son iguales

    }

    public double CalculateScore(double scoreTitle, double scoreDescription, double scoreBrand,
        double scoreModel) //Paso 4
    {
        return scoreTitle * 0.45 + scoreDescription * 0.35 + scoreBrand * 0.1 + scoreModel * 0.1;
    }

    public List<string> SharedTokens(List<string> tokensA, List<string> tokensB)
    {
        List<string> vacio = new List<string>();
        if (tokensA == vacio || tokensB == vacio)
        {
            return vacio;
        }

        return tokensA.Intersect(tokensB).ToList();
    }

    public string CalculatePairInfoType(double score)
    {
        if (score < 0.6)
        {
            return "NO DUPLICADO";
        }
        else if (score >= 0.75)
        {
            return "DUPLICADO SUGERIDO";
        }
        else
        {
            return "POSIBLE DUPLICADO";
        }

    }

    private void ValidatePairInfoNull(PairInfo pairInfo)
    {
        if (pairInfo == null)
        {
            throw new ArgumentException("El pairInfo no puede ser nulo");
        }
    }
    public void AddPairInfo(Catalogue catalogue, PairInfo pairInfo)
    {
       ValidatePairInfoNull(pairInfo);
       Item item = SearchPairInfo(catalogue, id);
       if ( item == null)
       {
           throw new ArgumentException("No existe un item con el ID especificado");
       }
        catalogue.AddPairInfo(pairInfo);
    }
    
    
    
    public PairInfo CreatePairInfo(Item itemA, Item itemB) 
    {

        
         int idA = itemA.Id;
         int idB = itemB.Id;
         
         if (itemA.Catalogue != itemB.Catalogue){
          throw new ArgumentException ("Los items son de diferente catalogo");
         }

         //TITLE
         string titleA = itemA.Title;
         string titleB = itemB.Title;
         titleA = Normalizate(titleA);
         titleB = Normalizate(titleB);
         List<string> tokensTitleA = Tokenize(titleA);
         List<string> tokensTitleB = Tokenize(titleB);
         double jaccardTitle = CalculateJaccard(tokensTitleA, tokensTitleB);
         List<string> sharedTokensTitle = SharedTokens(tokensTitleA, tokensTitleB);

         //DESCRIPTION
         string descriptionA = itemA.Description;
         string descriptionB = itemB.Description;
         descriptionA = Normalizate(descriptionA);
         descriptionB = Normalizate(descriptionB);
         List<string> tokensDescriptionA = Tokenize(descriptionA);
         List<string> tokensDescriptionB = Tokenize(descriptionB);
         double jaccardDescription = CalculateJaccard(tokensDescriptionA, tokensDescriptionB);
         List<string> sharedTokensDescription = SharedTokens(tokensDescriptionA, tokensDescriptionB);

         // BRAND
         string brandA = itemA.Brand;
         string brandB = itemB.Brand;
         double brandEq = CalculateBrandEq(brandA, brandB);

         // MODEL
         string modelA = itemA.Brand;
         string modelB = itemB.Brand;
         double modelEq = CalculateModelEq(modelA, modelB);

        //SCORE
        double score = CalculateScore(jaccardTitle, jaccardDescription, brandEq,  modelEq );
        //TYPE
        string type = CalculatePairInfoType(score);


       //PairInfo
        PairInfo pi = new PairInfo
        (
            idA,
            idB,
            jaccardTitle,
            jaccardDescription,
            brandEq,
            modelEq,
            score,
            tokensTitleA,
            tokensTitleB,
            sharedTokensTitle,
            tokensDescriptionA,
            tokensDescriptionB,
            sharedTokensDescription,
            type
        );
        
        

        return pi;

    } 
 
    
    
    
}