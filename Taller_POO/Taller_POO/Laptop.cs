// Clase derivada: Laptop
public class Laptop : Producto, IReportable
{
    private string _marcaGPU;
    private int _ramGB;
    
    public Laptop(int id, string nombre, double precio, int stock, string marcaGPU, int ramGB)
        : base(id, nombre, precio, stock)
    {
        _marcaGPU = marcaGPU;
        _ramGB = ramGB;
    }
    
    public string MarcaGPU { get => _marcaGPU; set => _marcaGPU = value; }
    public int RamGB { get => _ramGB; set => _ramGB = value; }
    
    // Descuento del 8% si ramGB >= 16
    public override double CalcularPrecioFinal()
    {
        return RamGB >= 16 ? Precio * 0.92 : Precio;
    }
    
    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"   Tipo: Laptop | Marca GPU: {MarcaGPU} | RAM: {RamGB}GB");
        string descuento = RamGB >= 16 ? "8% descuento" : "sin descuento";
        Console.WriteLine($"   Precio final ({descuento}): ${CalcularPrecioFinal():F2}");
    }

    public string GenerarReporte()
    {
        string descuento = RamGB >= 16 ? "8% descuento aplicado" : "sin descuento";
        return $"[Laptop] ID: {Id} | Nombre: {Nombre} | GPU: {MarcaGPU} | RAM: {RamGB}GB | Precio final: ${CalcularPrecioFinal():F2} ({descuento}) | Stock: {Stock}";
    }
}
