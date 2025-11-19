namespace Domain;

    public class GeneralItemValidator : IItemValidator
    {
        public void Validate(Item item)
        {
           
            ValidateRequired(item.Title, "Title cant be empty.");
            ValidateMaxLength(item.Title, 120, "Title cant have more than 120 characters.");
            ValidateRequired(item.Description, "Description cant be empty.");
            ValidateMaxLength(item.Description, 400, "Description cant have more than 400 characters.");
            ValidateOptionalLength(item.Brand, 60, "Brand cant have more than 60 characters.");
            ValidateOptionalLength(item.Model, 60, "Model cant have more than 60 characters.");
            ValidateOptionalLength(item.Category, 40, "Category cant have more than 40 characters.");
            ValidatePrice(item.Price, 1, "Price cant be lower than 1.");
            ValidateStock(item.Stock, 0, "Stock cant be lower than 0.");
            ValidateStockUmbral(item.StockUmbral, 0, "Stock umbral cant be lower than 0.");
        }
        
        
        private static void ValidateRequired(string? value, string message)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException(message);
        }

        private static void ValidateMaxLength(string value, int maxLength, string message)
        {
            if (value.Length > maxLength)
                throw new ArgumentException(message);
        }

        private static void ValidateOptionalLength(string? value, int maxLength, string message)
        {
            if (!string.IsNullOrEmpty(value) && value.Length > maxLength)
                throw new ArgumentException(message);
        }
    
        private static void ValidatePrice(double value, double minPrice, string message)
        {
            if (value < minPrice)
                throw new ArgumentException(message);
        }
    
        private static void ValidateStock(int value, int minStock, string message)
        {
            if (value < minStock)
                throw new ArgumentException(message);
        }
        private static void ValidateStockUmbral(int? value, int minStock, string message)
        {
            if (value < minStock)
                throw new ArgumentException(message);
        }

        
        
    }