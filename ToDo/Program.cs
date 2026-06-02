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

while (true)
{
	Console.WriteLine();
	Console.WriteLine("--- Menú Principal ---");
	Console.WriteLine("1) Crear N tareas aleatorias");
	Console.WriteLine("2) Mover tarea pendiente a realizada");
	Console.WriteLine("3) Buscar tareas pendientes por descripción");
	Console.WriteLine("4) Mostrar listado de todas las tareas");
	Console.WriteLine("5) Listar sólo pendientes");
	Console.WriteLine("6) Listar sólo realizadas");
	Console.WriteLine("0) Salir");
	Console.Write("Seleccione una opción: ");

	var opcion = Console.ReadLine();
	Console.WriteLine();

	switch (opcion)
	{
		case "1":
			Console.Write($"Ingrese la cantidad de tareas a generar (por defecto {cantidadTareas}): ");
			var inputN = Console.ReadLine();
			if (!int.TryParse(inputN, out int n) || n <= 0) n = cantidadTareas;
			GenerarTareasAleatorias(n);
			break;

		case "2":
			Console.Write("Ingrese el ID de la tarea a marcar como realizada: ");
			var idStr = Console.ReadLine();
			if (int.TryParse(idStr, out int id)) MoverTareaARealizada(id);
			else Console.WriteLine("ID inválido.");
			break;

		case "3":
			Console.Write("Ingrese texto a buscar en la descripción: ");
			var termino = Console.ReadLine() ?? string.Empty;
			BuscarTareasPendientesPorDescripcion(termino);
			break;

		case "4":
			MostrarTodasLasTareas();
			break;

		case "5":
			Console.WriteLine("--- Tareas Pendientes ---");
			if (tareasPendientes.Any()) MostrarTareas(tareasPendientes);
			else Console.WriteLine("(ninguna)");
			break;

		case "6":
			Console.WriteLine("--- Tareas Realizadas ---");
			if (tareasRealizadas.Any()) MostrarTareas(tareasRealizadas);
			else Console.WriteLine("(ninguna)");
			break;

		case "0":
			return;

		default:
			Console.WriteLine("Opción no válida. Intente de nuevo.");
			break;
	}
}




