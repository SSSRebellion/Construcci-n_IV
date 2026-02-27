
public class Accesorio : Producto, IReportable
{
    private string _categoria;
    private bool _esGaming;
    
    public Accesorio(int id, string nombre, double precio, int stock, string categoria, bool esGaming)
        : base(id, nombre, precio, stock)
    {
        _categoria = categoria;
        _esGaming = esGaming;
    }
    
    public string Categoria { get => _categoria; set => _categoria = value; }
    public bool EsGaming { get => _esGaming; set => _esGaming = value; }
    
    // Descuento del 12% si esGaming es true
    public override double CalcularPrecioFinal()
    {
        return EsGaming ? Precio * 0.88 : Precio;
    }
    
    public override void MostrarInfo()
    {
        base.MostrarInfo();
        string gaming = EsGaming ? "Sí" : "No";
        Console.WriteLine($"   Tipo: Accesorio | Categoría: {Categoria} | Gaming: {gaming}");
        string descuento = EsGaming ? "12% descuento" : "sin descuento";
        Console.WriteLine($"   Precio final ({descuento}): ${CalcularPrecioFinal():F2}");
    }

    public string GenerarReporte()
    {
        string gaming = EsGaming ? "Sí" : "No";
        string descuento = EsGaming ? "12% descuento aplicado" : "sin descuento";
        return $"[Accesorio] ID: {Id} | Nombre: {Nombre} | Categoría: {Categoria} | Gaming: {gaming} | Precio final: ${CalcularPrecioFinal():F2} ({descuento}) | Stock: {Stock}";
    }
}
