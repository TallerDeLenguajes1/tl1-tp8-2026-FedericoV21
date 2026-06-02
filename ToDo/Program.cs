using Administracion;
using System.Linq;

const int cantidadTareas = 10;
List<Tarea> tareasPendientes = new List<Tarea>();
List<Tarea> tareasRealizadas = new List<Tarea>();

int siguienteID = 1;

void GenerarTareasAleatorias(int n)
{
	var rnd = new Random();
	string[] acciones = { "Comprar", "Estudiar", "Llamar", "Entregar", "Revisar", "Escribir", "Leer", "Organizar", "Pagar", "Planificar" };
	string[] objetos = { "informe", "tarea", "email", "proyecto", "documento", "libro", "reunión", "lista", "presentación", "archivo" };

	for (int i = 0; i < n; i++)
	{
		string descripcion = $"{acciones[rnd.Next(acciones.Length)]} {objetos[rnd.Next(objetos.Length)]}";
		int duracion = rnd.Next(10, 101);
		var t = new Tarea(siguienteID++, descripcion, duracion);
		tareasPendientes.Add(t);
	}

	Console.WriteLine($"Se generaron {n} tareas aleatorias.");
}


void MoverTareaARealizada(int id)
{
	var tarea = tareasPendientes.FirstOrDefault(t => t.TareaID == id);
	if (tarea == null)
	{
		Console.WriteLine($"No se encontró la tarea pendiente con ID {id}.");
		return;
	}

	tareasPendientes.Remove(tarea);
	tareasRealizadas.Add(tarea);
	Console.WriteLine($"Tarea {id} marcada como realizada.");
}


void MostrarTareas(List<Tarea> lista)
{
	foreach (var t in lista)
	{
		Console.WriteLine(t.ToString());
	}
}

void BuscarTareasPendientesPorDescripcion(string termino)
{
	var encontrados = tareasPendientes.Where(t => t.Descripcion.Contains(termino, StringComparison.OrdinalIgnoreCase)).ToList();
	if (!encontrados.Any())
	{
		Console.WriteLine("No se encontraron tareas pendientes con esa descripción.");
		return;
	}

	Console.WriteLine("Tareas pendientes encontradas:");
	MostrarTareas(encontrados);
}


void MostrarTodasLasTareas()
{
	Console.WriteLine("\n--- Tareas Pendientes ---");
	if (tareasPendientes.Any()) MostrarTareas(tareasPendientes);
	else Console.WriteLine("(ninguna)");

	Console.WriteLine("\n--- Tareas Realizadas ---");
	if (tareasRealizadas.Any()) MostrarTareas(tareasRealizadas);
	else Console.WriteLine("(ninguna)");
}
