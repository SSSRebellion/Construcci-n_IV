// Clase derivada: Telefono
public class Telefono : Producto, IReportable
{
    private string _sistemaOperativo;
    private int _camaraMP;
    
    public Telefono(int id, string nombre, double precio, int stock, string sistemaOperativo, int camaraMP)
        : base(id, nombre, precio, stock)
    {
        _sistemaOperativo = sistemaOperativo;
        _camaraMP = camaraMP;
    }
    
    public string SistemaOperativo { get => _sistemaOperativo; set => _sistemaOperativo = value; }
    public int CamaraMP { get => _camaraMP; set => _camaraMP = value; }
    
    // Descuento del 5% si camaraMP >= 50
    public override double CalcularPrecioFinal()
    {
        return CamaraMP >= 50 ? Precio * 0.95 : Precio;
    }
    
    public override void MostrarInfo()
    {
        base.MostrarInfo();
        Console.WriteLine($"   Tipo: Teléfono | Sistema Operativo: {SistemaOperativo} | Cámara: {CamaraMP}MP");
        string descuento = CamaraMP >= 50 ? "5% descuento" : "sin descuento";
        Console.WriteLine($"   Precio final ({descuento}): ${CalcularPrecioFinal():F2}");
    }

    public string GenerarReporte()
    {
        string descuento = CamaraMP >= 50 ? "5% descuento aplicado" : "sin descuento";
        return $"[Teléfono] ID: {Id} | Nombre: {Nombre} | SO: {SistemaOperativo} | Cámara: {CamaraMP}MP | Precio final: ${CalcularPrecioFinal():F2} ({descuento}) | Stock: {Stock}";
    }
}
