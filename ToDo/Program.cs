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




