// Clase para administrar la tienda
public class Tienda
{
    private List<Producto> _productos;
    private double _totalVentas;
    
    public Tienda()
    {
        _productos = new List<Producto>();
        _totalVentas = 0;
    }
    
    // Registrar un nuevo producto
    public void RegistrarProducto(Producto producto)
    {
        if (producto == null)
            throw new ArgumentNullException(nameof(producto));
        
        // Verificar si ya existe un producto con el mismo ID
        if (_productos.Any(p => p.Id == producto.Id))
        {
            throw new InvalidOperationException($"Ya existe un producto con ID {producto.Id}");
        }
        
        _productos.Add(producto);
        Console.WriteLine($"✓ Producto '{producto.Nombre}' registrado exitosamente.");
    }
    
    // Listar todo el inventario
    public void ListarInventario()
    {
        if (_productos.Count == 0)
        {
            Console.WriteLine("\n⚠ El inventario está vacío.");
            return;
        }
        
        Console.WriteLine("\n═══════════════════════════════════════════════════════════");
        Console.WriteLine("                    INVENTARIO DE PRODUCTOS");
        Console.WriteLine("═══════════════════════════════════════════════════════════\n");
        
        foreach (var producto in _productos)
        {
            producto.MostrarInfo();
            Console.WriteLine();
        }
        
        Console.WriteLine($"Total de productos en inventario: {_productos.Count}");
        Console.WriteLine("═══════════════════════════════════════════════════════════\n");
    }
    
    // Vender un producto (reducir stock y acumular ventas)
    public bool VenderProducto(int id, int cantidad = 1)
    {
        var producto = _productos.FirstOrDefault(p => p.Id == id);
        
        if (producto == null)
        {
            Console.WriteLine($"✗ No se encontró un producto con ID {id}.");
            return false;
        }
        
        if (producto.Stock < cantidad)
        {
            Console.WriteLine($"✗ Stock insuficiente. Disponible: {producto.Stock}, Solicitado: {cantidad}.");
            return false;
        }
        
        producto.Stock -= cantidad;
        double montoVenta = producto.CalcularPrecioFinal() * cantidad;
        _totalVentas += montoVenta;
        
        Console.WriteLine($"✓ Venta realizada: {cantidad}x {producto.Nombre} - Total: ${montoVenta:F2}");
        return true;
    }
    
    // Calcular el total de ventas acumulado
    public double CalcularTotalVentas()
    {
        return _totalVentas;
    }
    
    // Obtener producto por ID
    public Producto? ObtenerProducto(int id)
    {
        return _productos.FirstOrDefault(p => p.Id == id);
    }
    
    // Obtener el siguiente ID disponible para nuevos productos
    public int ObtenerSiguienteIdDisponible()
    {
        if (_productos.Count == 0) return 1;
        return _productos.Max(p => p.Id) + 1;
    }
    
    // Obtener cantidad total de productos
    public int CantidadProductos()
    {
        return _productos.Count;
    }
    
    // Calcular el valor total del inventario (precio final * stock de cada producto)
    public double CalcularValorInventario()
    {
        return _productos.Sum(p => p.CalcularPrecioFinal() * p.Stock);
    }

    // Generar reporte usando la interfaz IReportable para cada producto
    public void GenerarReporteTodos()
    {
        if (_productos.Count == 0)
        {
            Console.WriteLine("\n⚠ No hay productos para generar reporte.");
            return;
        }

        Console.WriteLine("\n═══════════════════════════════════════════════════════════");
        Console.WriteLine("                    REPORTE DE PRODUCTOS");
        Console.WriteLine("═══════════════════════════════════════════════════════════\n");

        foreach (var producto in _productos)
        {
            if (producto is IReportable reportable)
            {
                Console.WriteLine(reportable.GenerarReporte());
            }
            else
            {
                producto.MostrarInfo();
            }

            Console.WriteLine();
        }

        Console.WriteLine($"Valor total del inventario: ${CalcularValorInventario():F2}");
        Console.WriteLine($"Total de ventas realizadas: ${CalcularTotalVentas():F2}");
        Console.WriteLine("═══════════════════════════════════════════════════════════\n");
    }
}
