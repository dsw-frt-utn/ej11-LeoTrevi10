using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList
{
    public static List<Alumno> Alumnos = new List<Alumno>();

    public static void AgregarAlumno(Alumno alumno)
    {
        if (alumno is not null)
        {
            Alumnos.Add(alumno);
        }
    }

    public static List<Alumno> ObtenerLista()
    {
        return Alumnos;
    }
    public static void BuscarAlumno(string nombre)
    {
        Alumno? busqueda = Alumnos.Find(al => al.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

        if (busqueda != null)
        {
            Console.WriteLine($"\n\nAlumno encontrado!\n{busqueda}");
        }
        else
        {
            Console.WriteLine($"\n\nEl alumno {nombre.ToUpper()} no existe");
        }
    }

    public static void EliminarAlumno(Alumno alumno)
    {
        if (Alumnos.Contains(alumno))
        {
            Alumnos.Remove(alumno);
            Console.WriteLine("\n\nAlumno eliminado con éxito");
        }
        else
        {
            Console.WriteLine("\n\nAlumno no encontrado");
        }
    }

    public static void EliminarEnPosicion (int index)
    {
        if (index >= 0 && index < Alumnos.Count)
        {
            Alumnos.RemoveAt(index);
            Console.WriteLine("\n\nAlumno eliminado con éxito");
        }
        else
        {
            Console.WriteLine($"\n\nNo existe un alumno en la posición {index}");
        }
    }

    public static void MostrarAlumnos()
    {
        Console.WriteLine("\n\n=== Alumnos ===");
        foreach (var a in ObtenerLista())
        {
            Console.WriteLine(a.ToString());
        }
    }

}
