class Repuesto
{

	private string Nombre;

	public string nombre
	{
		get { return Nombre; }
		set { Nombre = value; }
	}

	private string Marca;

	public string marca
	{
		get { return Marca; }
		set { Marca = value; }
	}
	private double PrecioVenta;
	public double precio
	{
		get { return PrecioVenta; }
		set { PrecioVenta = value; }
	}
	private int Cantidad;

	public int cantidad
	{
		get { return Cantidad; }
		set { Cantidad = value; }
	}

	private string Tipo;

	public string tipo
	{
		get { return Tipo; }
		set { Tipo = value; }
	}


	private string AreaEstanteria;

	public string estanteria
	{
		get { return AreaEstanteria; }
		set { AreaEstanteria = value; }
	}

	private string CodigoRepuesto;

	public string codigorepuesto
	{
		get { return CodigoRepuesto; }
		set { CodigoRepuesto = value; }
	}

	private double PrecioCosto;

	public double Costo
	{
		get { return PrecioCosto; }
		set { PrecioCosto = value; }
	}
	private double PorcentajeGanacia;

	public double ganancia
	{
		get { return PorcentajeGanacia; }
		set { PorcentajeGanacia = value; }
	}

	public Repuesto(string nombre,  string marca, double precio, int cantidad,string tipo, string estanteria, string codigorepuesto, double costo,double ganancia)
    {
        this.Nombre = nombre;
        this.Marca = marca;
        this.PrecioVenta = precio;
        this.Cantidad = cantidad;
        this.Tipo = tipo;
        this.AreaEstanteria = estanteria;
        this.CodigoRepuesto = codigorepuesto;
		this.PrecioCosto = costo; 
        this.PorcentajeGanacia = ganancia;

    }

}

class GestionInventario
{

}
class Program
{
	
	static void Main()
	{
		int opcion = 0;
		do
		{

		} while (opcion != 0);

	}
}