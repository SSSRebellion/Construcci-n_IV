// Programa principal
class Program
{
    static void Main(string[] args)
    {
        Tienda tienda = new Tienda();

        bool salir = false;
        while (!salir)
        {
            MostrarMenu();
            Console.Write("Seleccione una opción: ");
            string? opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    RegistrarLaptop(tienda);
                    break;
                case "2":
                    RegistrarTelefono(tienda);
                    break;
                case "3":
                    RegistrarAccesorio(tienda);
                    break;
                case "4":
                    tienda.ListarInventario();
                    break;
                case "5":
                    BuscarProductoPorId(tienda);
                    break;
                case "6":
                    Console.WriteLine($"\n💰 Valor total del inventario: ${tienda.CalcularValorInventario():F2}\n");
                    tienda.GenerarReporteTodos();
                    break;
                case "0":
                    salir = true;
                    Console.WriteLine("\n¡Hasta pronto!\n");
                    break;
                default:
                    Console.WriteLine("\n⚠ Opción no válida. Intente de nuevo.\n");
                    break;
            }

            if (!salir)
            {
                Console.WriteLine("Presione cualquier tecla para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    static void MostrarMenu()
    {
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine("           TIENDATECH - GESTIÓN DE INVENTARIO");
        Console.WriteLine("═══════════════════════════════════════════════════════════");
        Console.WriteLine("  1. Registrar Laptop");
        Console.WriteLine("  2. Registrar Teléfono");
        Console.WriteLine("  3. Registrar Accesorio");
        Console.WriteLine("  4. Listar todos los productos");
        Console.WriteLine("  5. Buscar producto por ID");
        Console.WriteLine("  6. Ver total del inventario ($)");
        Console.WriteLine("  0. Salir");
        Console.WriteLine("═══════════════════════════════════════════════════════════");
    }

    static void RegistrarLaptop(Tienda tienda)
    {
        Console.WriteLine("\n--- Registrar Laptop ---");
        int id = tienda.ObtenerSiguienteIdDisponible();
        Console.Write("Nombre: ");
        string? nombre = Console.ReadLine() ?? "";
        Console.Write("Precio base: ");
        if (!double.TryParse(Console.ReadLine(), out double precio) || precio <= 0) { Console.WriteLine("Precio inválido."); return; }
        Console.Write("Stock: ");
        if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0) { Console.WriteLine("Stock inválido."); return; }
        Console.Write("Marca GPU: ");
        string? marcaGPU = Console.ReadLine() ?? "";
        Console.Write("RAM (GB): ");
        if (!int.TryParse(Console.ReadLine(), out int ramGB) || ramGB <= 0) { Console.WriteLine("RAM inválida."); return; }

        try
        {
            tienda.RegistrarProducto(new Laptop(id, nombre, precio, stock, marcaGPU, ramGB));
        }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
    }

    static void RegistrarTelefono(Tienda tienda)
    {
        Console.WriteLine("\n--- Registrar Teléfono ---");
        int id = tienda.ObtenerSiguienteIdDisponible();
        Console.Write("Nombre: ");
        string? nombre = Console.ReadLine() ?? "";
        Console.Write("Precio base: ");
        if (!double.TryParse(Console.ReadLine(), out double precio) || precio <= 0) { Console.WriteLine("Precio inválido."); return; }
        Console.Write("Stock: ");
        if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0) { Console.WriteLine("Stock inválido."); return; }
        Console.Write("Sistema operativo: ");
        string? sistemaOperativo = Console.ReadLine() ?? "";
        Console.Write("Cámara (MP): ");
        if (!int.TryParse(Console.ReadLine(), out int camaraMP) || camaraMP <= 0) { Console.WriteLine("Cámara inválida."); return; }

        try
        {
            tienda.RegistrarProducto(new Telefono(id, nombre, precio, stock, sistemaOperativo, camaraMP));
        }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
    }

    static void RegistrarAccesorio(Tienda tienda)
    {
        Console.WriteLine("\n--- Registrar Accesorio ---");
        int id = tienda.ObtenerSiguienteIdDisponible();
        Console.Write("Nombre: ");
        string? nombre = Console.ReadLine() ?? "";
        Console.Write("Precio base: ");
        if (!double.TryParse(Console.ReadLine(), out double precio) || precio <= 0) { Console.WriteLine("Precio inválido."); return; }
        Console.Write("Stock: ");
        if (!int.TryParse(Console.ReadLine(), out int stock) || stock < 0) { Console.WriteLine("Stock inválido."); return; }
        Console.Write("Categoría: ");
        string? categoria = Console.ReadLine() ?? "";
        Console.Write("¿Es gaming? (s/n): ");
        bool esGaming = (Console.ReadLine()?.ToLower()) == "s";

        try
        {
            tienda.RegistrarProducto(new Accesorio(id, nombre, precio, stock, categoria, esGaming));
        }
        catch (Exception ex) { Console.WriteLine($"Error: {ex.Message}"); }
    }

    static void BuscarProductoPorId(Tienda tienda)
    {
        Console.Write("\nIngrese el ID del producto: ");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("ID inválido.");
            return;
        }

        var producto = tienda.ObtenerProducto(id);
        if (producto == null)
            Console.WriteLine($"\n✗ No se encontró un producto con ID {id}.\n");
        else
        {
            Console.WriteLine();
            producto.MostrarInfo();
            Console.WriteLine();
        }
    }
}
