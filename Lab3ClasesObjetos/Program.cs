namespace Lab3ClasesObjetos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // === TEST SIN ENCAPSULAMIENTO (SIN PRIVATE) ===
            /*
            Producto producto1 = new Producto();
            Producto producto2 = new Producto();
            Producto producto3 = new Producto();

            producto1.nombre = "AMD Ryzen 5 7600X";
            producto1.precio = 180.00;
            producto1.stock = 4;

            producto2.nombre = "Intel Core i5-12400f";
            producto2.precio = 170.00;
            producto2.stock = 5;

            producto3.nombre = "AMD Ryzen 9 5950X";
            producto3.precio = 350.00;
            producto3.stock = 2;

            while (true)
            {
                Console.WriteLine($"""
                              Seleccione un producto para obtener información:
                              1. {producto1.nombre}
                              2. {producto2.nombre}
                              3. {producto3.nombre}
                              4. Salir
                              -> Ingrese el número del producto...
                              """);
                int opcion = SolicitarEntero();
                switch (opcion)
                {
                    case 1: producto1.MostrarInformacion(); break;
                    case 2: producto2.MostrarInformacion(); break;
                    case 3: producto3.MostrarInformacion(); break;
                    case 4: return;
                    default: MostrarError("Opción inválida. Inténtelo nuevamente."); break;
                }
            }
            */

            // === UTILIZANDO ENCAPSULAMIENTO, PROGRAMA COMPLETO ===
            const string PIN = "1234";
            int userOption = 0, adminOption = 0;
            double budget;
            bool isUser = true, canAccessAdminMode = false;
            bool isRunning = true;

            // Declaración de productos default
            Product baseProduct1 = new Product("AMD Ryzen 5 7600X", 180.00, 4);
            Product baseProduct2 = new Product("Intel Core i5-12400f", 170.00, 5);
            Product baseProduct3 = new Product("AMD Ryzen 9 5950X", 350.00, 2);

            // Situación inicial. Pregunta si es usuario o administrador.
            Console.WriteLine("=== TIENDA DE CPU's ===");
            Console.WriteLine("¿Es usted un usuario o un administrador?");
            Console.WriteLine("-> Escriba U si es un usuario o A si es un administrador...");
            isUser = RequestIfIsUser();

            do
            {
                // Entra al bloque si es usuario, de lo contrario modo admin.
                if (isUser)
                {
                    Console.WriteLine("\n--- Modo usuario ---");
                    // Pide el presupuesto del usuario (para hacer la compra).
                    Console.WriteLine("-> Ingrese su presupuesto...");
                    budget = RequestBudget();
                    Console.WriteLine("");
                    do
                    {
                        // Imprime el menú principal del usuario.
                        ShowUserMenu();
                        userOption = RequestInt();
                        // Switch según la opción escogida.
                        switch (userOption)
                        {
                            case 1: ShowProducts(); break;                              // Mostrar productos.
                            case 2: BuyProduct(ref budget); break;                      // Comprar producto.
                            case 3:                 
                                isUser = false;                                         // Desactiva modo usuario.
                                break;
                            case 4:
                                isRunning = false;                                      // Salir del programa.
                                break;
                            default: ShowError("¡Ingrese una opción válida!"); break;   // Opción inválida.
                        }
                    } while (userOption != 3 && isRunning);   // Repetir hasta que sea diferente de la opción 3. y 4.
                }
                else
                {
                    Console.WriteLine("\n--- Modo administrador ---");
                    // Si ya logró acceder una vez, no lo vuelve a validar.
                    if (!canAccessAdminMode)
                    {
                        // Pide que ingrese un PIN.
                        Console.WriteLine("-> Ingrese la contraseña...");
                        canAccessAdminMode = ValidatePIN(PIN);
                        // Si el método devuelve false (no pudo acceder) entonces lo devuelve al modo usuario.
                        if (!canAccessAdminMode)
                        {
                            Console.WriteLine("No pudo ingresar. Redirigiendo a modo Usuario.\n");
                            isUser = true;
                            continue;
                        }
                        ShowMessageWithColor("Acceso validado durante toda esta sesión.\n", ConsoleColor.Green);
                    }

                    do
                    {
                        // Mostrar menú principal del administrador y pedir opción a realizar.
                        ShowAdminMenu();
                        adminOption = RequestInt();

                        // Switch según la opción ingresada.
                        switch (adminOption)
                        {
                            case 1: AddProducts(); break;                               // Añadir productos.
                            case 2: EditProducts(); break;                              // Editar productos.
                            case 3: DeleteProducts(); break;                            // Eliminar productos.
                            case 4:
                                isUser = true;                                          // Activa modo usuario.
                                break;
                            case 5:
                                isRunning = false;                                      // Salir del programa.
                                break;
                            default: ShowError("¡Ingrese una opción válida!"); break;   // Opción inválida.
                        }
                    } while (adminOption != 4 && isRunning);     // Repetir hasta que sea diferente de la opción 4. y 5.
                }

            } while (isRunning); // Repetir hasta que el usuario no escoja 4. y hasta que el admin no escoja 5.

            // Despedida.
            ShowMessageWithColor("\n\n=== GRACIAS POR UTILIZAR ===", ConsoleColor.Cyan);

        }
        static void ShowUserMenu()
        {
            Console.WriteLine($"""
             === TIENDA DE CPU's ===
             1. Ver productos
             2. Comprar producto
             3. Cambiar a modo Administrador
             4. Salir
             =======================
             -> Ingrese el número de la opción...
             """);
        }
        static void ShowAdminMenu()
        {
            Console.WriteLine($"""
             === TIENDA DE CPU's ===
             1. Agregar productos
             2. Editar productos
             3. Eliminar productos
             4. Cambiar a modo Usuario
             5. Salir
             =======================
             -> Ingrese el número de la opción...
             """);
        }
        static void ShowProducts()
        {
            string confirmation;
            int selectedProduct;
            while (true)
            {
                Console.WriteLine("\n\n=== PRODUCTOS ===");

                // Lista de productos.
                Product.ShowRegisteredProducts();

                // Opción para regresar.
                Console.WriteLine($"{Product.GetProductsAmount() + 1}. Regresar");

                // Pide el número del producto.
                Console.WriteLine("-> Ingrese el número del producto del cual quiera saber más...");
                selectedProduct = RequestInt();

                // Return si el número ingresado es el de la opción para regresar.
                if (selectedProduct == Product.GetProductsAmount() + 1)
                    break;

                // Llama el método para mostrar la información del producto.
                Product.ShowProductInformation(selectedProduct);

                // Pregunta si desea buscar otro producto.
                Console.WriteLine("¿Desea buscar otro producto? (Y = SÍ, N = NO)");
                confirmation = RequestString();

                // Break si lo ingresado es diferente de 'Y'.
                if (!EvaluateConfirmation(confirmation))
                    break;
            }
            Console.WriteLine("===================\n\n");
        }
        static void BuyProduct(ref double budget)
        {
            int selectedProduct;
            Console.WriteLine("\n\n=== COMPRAR PRODUCTO ===");

            // Lista de productos con precio.
            Product.ShowRegisteredProductsWithPrice(budget);

            // Opción para regresar.
            Console.WriteLine($"{Product.GetProductsAmount() + 1}. Regresar");

            // Muestra el presupuesto disponible.
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Presupuesto disponible: B/.{budget:0.00}");
            Console.ResetColor();

            // Pide el número del producto.
            Console.WriteLine("-> Ingrese el número del producto el cual quiera comprar...");
            selectedProduct = RequestInt();

            // Return si el número ingresado es el de la opción para regresar.
            if (selectedProduct != Product.GetProductsAmount() + 1)
                Product.BuyProduct(ref budget, selectedProduct);

            Console.WriteLine("==========================\n\n");
        }
        static void AddProducts()
        {
            string newProductName;
            double newProductPrice;
            int newProductStock;
            string confirmation;
            while (true)
            {
                Console.WriteLine("\n\n=== AGREGAR PRODUCTO ===");

                // Pide los datos del nuevo producto.
                Console.WriteLine("-> Ingrese el nombre del producto...");
                newProductName = RequestString();
                Console.WriteLine("-> Ingrese el precio del producto...");
                newProductPrice = RequestPrice();
                Console.WriteLine("-> Ingrese el stock del producto...");
                newProductStock = RequestStock();

                // Valida si los datos están correctos.
                ShowMessageWithColor($"Producto: {newProductName} | Precio: B/.{newProductPrice:0.00} | Stock: {newProductStock}", ConsoleColor.Cyan);
                Console.WriteLine("¿Estos datos están correctos? (Y = SÍ, N = NO)");
                confirmation = RequestString();

                // Entra al bloque si ingresó 'Y' (SÍ) y crea el nuevo producto.
                if (EvaluateConfirmation(confirmation))
                {
                    Product newProduct = new Product(newProductName, newProductPrice, newProductStock);
                    Console.WriteLine("¿Desea agregar otro producto? (Y = SÍ, N = NO)");
                }
                else
                {
                    Console.WriteLine("¿Volver a ingresar los datos? (Y = SÍ, N = NO)");
                }

                // Pregunta final para agregar o volver a ingresar datos. Si no, salir.
                confirmation = RequestString();
                if (!EvaluateConfirmation(confirmation)) { break; }
            }
            Console.WriteLine("========================\n\n");
        }
        static void EditProducts()
        {
            int selectedProduct, selectedOption;
            string newName;
            double newPrice;
            int newStock;
            string confirmation;
            while (true)
            {
                Console.WriteLine("\n\n=== PRODUCTOS ===");

                // Lista de productos.
                Product.ShowRegisteredProducts();

                // Opción para regresar.
                Console.WriteLine($"{Product.GetProductsAmount() + 1}. Regresar");

                // Pide el número del producto.
                Console.WriteLine("-> Ingrese el número del producto que desee editar...");
                selectedProduct = RequestInt();

                // Return si el número ingresado es el de la opción para regresar.
                if (selectedProduct == Product.GetProductsAmount() + 1)
                    break;

                // Muestra la información del producto.
                Product.ShowProductInformationToEdit(selectedProduct);
                
                // Obtiene el producto a editar.
                Product? productToEdit = Product.GetProduct(selectedProduct);
                // Si no es nulo...
                if (productToEdit != null)
                {
                    do
                    {
                        Console.WriteLine("-> Ingrese el número de lo que desee editar...");
                        selectedOption = RequestInt();

                        // Switch según lo que se quiera editar.
                        switch (selectedOption)
                        {
                            case 1:
                                Console.WriteLine("-> Ingrese el nuevo nombre...");
                                newName = RequestString();
                                productToEdit.Name = newName;
                                break;
                            case 2:
                                Console.WriteLine("-> Ingrese el nuevo precio...");
                                newPrice = RequestPrice();
                                productToEdit.Price = newPrice;
                                break;
                            case 3:
                                Console.WriteLine("-> Ingrese el nuevo stock...");
                                newStock = RequestStock();
                                productToEdit.Stock = newStock;
                                break;
                            case 4:
                                continue;
                            default:
                                ShowError("¡Ingrese una opción válida!");
                                break;
                        }
                        Product.ShowProductInformationToEdit(selectedProduct);
                    } while (selectedOption != 4);
                }

                // Pregunta si desea editar otro producto.
                Console.WriteLine("¿Desea editar otro producto? (Y = SÍ, N = NO)");
                confirmation = RequestString();

                // Break si lo ingresado es diferente de 'Y'
                if (!EvaluateConfirmation(confirmation))
                    break;
            }
            Console.WriteLine("===================\n\n");
        }
        static void DeleteProducts()
        {
            string confirmation;
            int selectedProduct;
            while (true)
            {
                Console.WriteLine("\n\n=== PRODUCTOS ===");

                // Lista de productos.
                Product.ShowRegisteredProducts();

                // Opción para regresar.
                Console.WriteLine($"{Product.GetProductsAmount() + 1}. Regresar");

                // Pide el número del producto.
                Console.WriteLine("-> Ingrese el número del producto el cual quiere eliminar...");
                selectedProduct = RequestInt();

                // Return si el número ingresado es el de la opción para regresar.
                if (selectedProduct == Product.GetProductsAmount() + 1)
                    break;

                // Obtiene el producto que se quiere eliminar.
                Product? productToDelete = Product.GetProduct(selectedProduct);
                // Si no es nulo
                if (productToDelete != null)
                {
                    // Confirmación de eliminación.
                    Console.WriteLine($"¿Está seguro que desea eliminar {productToDelete.Name}?");
                    Console.WriteLine("(Y = SÍ, N = NO)");
                    confirmation = RequestString();
                    
                    // Si ingresa Y entonces se elimina.
                    if (EvaluateConfirmation(confirmation))
                    {
                        Product.DeleteProduct(selectedProduct);
                        ShowMessageWithColor("Se ha eliminado el producto.", ConsoleColor.DarkRed);
                    }
                }
                else
                {
                    ShowError("No existe ese número de producto en nuestro registro.");
                }

                // Pregunta si desea eliminar otro producto.
                Console.WriteLine("¿Deseas eliminar otro producto? (Y = SÍ, N = NO)");
                confirmation = RequestString();

                // Break si lo ingresado es diferente de 'Y'
                if (!EvaluateConfirmation(confirmation))
                    break;
            }
            Console.WriteLine("===================\n\n");
        }

        // --- Helpers ---
        static bool RequestIfIsUser()
        {
            while (true)
            {
                char entry = RequestChar();
                if (char.ToUpper(entry) == 'U') return true;
                if (char.ToUpper(entry) == 'A') return false;
                ShowError("¡Ingrese U para Usuario y A para Administrador!");
            }
        }
        static double RequestBudget()
        {
            while (true)
            {
                double entry = RequestDouble();
                if (entry > 0) return entry;
                ShowError("¡Ingrese un presupuesto válido!");
            }
        }
        static bool ValidatePIN(string PIN)
        {
            while (true)
            {
                string entry = RequestString();
                if (entry.Equals(PIN)) return true;
                if (entry.Equals("0")) return false;
                ShowError("¡Ese no es el PIN! Si no lo conoce ingrese 0 para regresar.");
            }    
        }
        static double RequestPrice()
        {
            while (true)
            {
                double entry = RequestDouble();
                if (entry >= 0) return entry;
                ShowError("¡El precio no puede ser menor a cero!");
            }
        }
        static int RequestStock()
        {
            while (true)
            {
                int entry = RequestInt();
                if (entry >= 0) return entry;
                ShowError("¡El stock no puede ser menor a cero!");
            }
        }
        static int RequestInt()
        {
            while (true)
            {
                Console.Write("> ");
                if (int.TryParse(Console.ReadLine(), out int entry))
                    return entry;
                ShowError("¡Ingrese un número entero!");
            }
        }
        static double RequestDouble()
        {
            while (true)
            {
                Console.Write("> B/.");
                if (double.TryParse(Console.ReadLine(), out double entry))
                    return entry;
                ShowError("¡Ingrese un número válido!");
            }
        }
        static char RequestChar()
        {
            while (true)
            {
                Console.Write("> ");
                if (char.TryParse(Console.ReadLine(), out char entry))
                    return entry;
                ShowError("¡Ingrese un cáracter válido!");
            }
        }
        static string RequestString()
        {
            string? entry;
            while (true)
            {
                Console.Write("> ");
                entry = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(entry))
                    return entry;
                ShowError("¡Ingrese un texto válido (no vacío ni espacios)!");
            }
        }
        static bool EvaluateConfirmation(string entry)
        {
            return entry.Equals("Y", StringComparison.OrdinalIgnoreCase);
        }
        static void ShowError(string msg)
        {
            ShowMessageWithColor(msg, ConsoleColor.Red);
        }
        static void ShowMessageWithColor(string msg, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(msg);
            Console.ResetColor();
        }
    }
}