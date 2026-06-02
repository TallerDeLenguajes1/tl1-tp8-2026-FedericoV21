namespace Administracion
{
    public class Tarea
    {
        int tareaID = 0;
        string descripcion = string.Empty;
        int duracion = 10;

        public Tarea()
        {
        }

        public Tarea(int tareaID, string descripcion, int duracion)
        {
            TareaID = tareaID;
            Descripcion = descripcion;
            Duracion = duracion;
        }

        public int TareaID { get => tareaID; set => tareaID = value; }
        public string Descripcion { get => descripcion; set => descripcion = value; }
        public int Duracion
        {
            get => duracion;
            set
            {
                if (value >= 10 && value <= 100)
                {
                    duracion = value;
                }
                else
                {
                    duracion = 10;
                }
            }
        }

        public override string ToString() => $"Tarea {TareaID}: {Descripcion} ({Duracion} min)";
    }
}