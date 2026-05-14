namespace Lab3ClasesObjetos
{
    internal class Product
    {
        /* public string nombre;
        public double precio;
        public int stock;
        public Producto() { } */

        // --- Parámetros ---
        private string name;
        private double price;
        private int stock;

        // Lista estática y privada de objetos de tipo Product.
        // "static" significa que la lista pertenece a la clase, no a una instancia específica.
        private static List<Product> products = new List<Product>();
        
        // --- Método Constructor ---
        public Product(string name, double price, int stock)
        {
            this.name = name;
            this.price = (price >= 0) ? Math.Round(price, 2) : 0;   // Valida que el precio ingresado sea mayor o igual a 0.
            this.stock = (stock >= 0) ? stock : 0;                  // Valida que el stock ingresado sea mayor o igual a 0.
            products.Add(this);                                     // Añade el objeto (this) a la lista de todos los productos.
        }

        // --- Métodos ---
        // Imprime todos los productos registrados en la lista.
        public static void ShowRegisteredProducts()
        {
            int i = 1;
            foreach (Product product in products)
            {
                if (product.stock == 0)
                    Console.ForegroundColor = ConsoleColor.Red;     // Si no hay stock, sale de color rojo.
                Console.WriteLine($"{i}. {product.name}");
                Console.ResetColor();
                i++;
            }
        }
        // Imprime todos los productos con precio registrados en la lista.
        public static void ShowRegisteredProductsWithPrice(double budget)
        {
            int i = 1;
            foreach (Product product in products)
            {
                if (product.stock == 0 || budget < product.price)
                    Console.ForegroundColor = ConsoleColor.Red;    // Si no hay stock o no le alcanza el presupuesto, sale de color rojo.
                Console.WriteLine($"{i}. {product.name} | B/.{product.price:0.00}");
                Console.ResetColor();
                i++;
            }
        }
        // Imprime la información entera de un producto en específico.
        public static void ShowProductInformation(int i)
        {
            // Obtiene el producto elegido en la casilla específica (Similar a un arreglo). Puede ser null.
            Product? selectedProduct = products.ElementAtOrDefault(i - 1);

            // Return si el producto es nulo
            if (selectedProduct == null)
            {
                ShowError("No existe ese número de producto en nuestro registro.");
                return;
            }

            // Imprime la información sobre el producto elegido
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"""
             ------------------------
             1. Nombre: {selectedProduct.name}
             2. Precio: B/.{selectedProduct.price:0.00}
             3. Stock: {selectedProduct.stock}
             ------------------------
             """);
            Console.ResetColor();
        }
        public static void ShowProductInformationToEdit(int i)
        {
            // Obtiene el producto elegido en la casilla específica (Similar a un arreglo). Puede ser null.
            Product? selectedProduct = products.ElementAtOrDefault(i - 1);

            // Return si el producto es nulo
            if (selectedProduct == null)
            {
                ShowError("No existe ese número de producto en nuestro registro.");
                return;
            }

            // Imprime la información sobre el producto elegido
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"""
             ------------------------
             1. Nombre: {selectedProduct.name}
             2. Precio: B/.{selectedProduct.price:0.00}
             3. Stock: {selectedProduct.stock}
             4. Salir
             Valor en stock: B/.{selectedProduct.CalculateInventoryValue():0.00}
             ------------------------
             """);
            Console.ResetColor();
        }
        // Método para cuando se va a comprar un producto
        public static void BuyProduct(ref double budget, int i)
        {
            // Obtiene el producto elegido en la casilla específica (Similar a un arreglo). Puede ser null.
            Product? selectedProduct = products.ElementAtOrDefault(i - 1);

            // Return si el producto es nulo
            if (selectedProduct == null)
            {
                ShowError("No existe ese número de producto en nuestro registro.");
                return;
            }
            // Return si el stock es menor o igual a cero
            if (selectedProduct.stock <= 0)
            {
                ShowError("Lo sentimos, no hay stock de este producto.");
                return;
            }
            // Return si el presupuesto es menor al precio del producto
            if (budget < selectedProduct.price)
            {
                ShowError("No cuenta con los fondos suficientes para este producto.");
                return;
            }

            // Disminuye en uno el stock
            selectedProduct.stock--;
            // Le cobra el precio correspondiente
            budget -= selectedProduct.price;
            // Mensaje de feedback
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Ha comprado un {selectedProduct.name}.");
            Console.WriteLine($"Presupuesto restante: B/.{budget:0.00}");
            Console.WriteLine($"¡Muchas gracias!");
            Console.ResetColor();
        }

        // --- Métodos getters y setters ---
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public double Price
        {
            get { return price; }
            set { price = (value >= 0) ? Math.Round(value, 2) : 0; }
        }
        public int Stock
        {
            get { return stock; }
            set { stock = (value >= 0) ? value : 0; }
        }
        public static Product? GetProduct(int i)
        {
            return products.ElementAtOrDefault(i - 1);
        }
        public static int GetProductsAmount()
        {
            return products.Count;
        }
        public static void DeleteProduct(int i)
        {
            // Obtiene el producto elegido en la casilla específica (Similar a un arreglo). Puede ser null.
            Product? selectedProduct = products.ElementAtOrDefault(i - 1);

            // Return si el producto es nulo
            if (selectedProduct == null)
            {
                ShowError("No existe ese número de producto en nuestro registro.");
                return;
            }

            products.Remove(selectedProduct);
        }

        // --- Helpers ---
        public double CalculateInventoryValue()
        {
            return price * stock;
        }
        static void ShowError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(msg);
            Console.ResetColor();
        }
    }
}