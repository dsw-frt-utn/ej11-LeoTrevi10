using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave
public class CasoDictionary
{
    public static Dictionary<int, Alumno> Alumnos = new Dictionary<int, Alumno>();
    public static void AgregarAlumno(int legajo, Alumno alumno)
    {
        if (!Alumnos.ContainsKey(legajo))
        {
            Alumnos.Add(legajo, alumno);
        }
    }
    public static Alumno? BuscarAlumno(int legajo)
    {
        if (Alumnos.ContainsKey(legajo))
        {
            return Alumnos[legajo];
        }
        return null;
    }

    public static Dictionary<int, Alumno> ObtenerDiccionario()
    {
        return Alumnos;
    }

    public static void EliminarAlumno(int legajo)
    {
        if (Alumnos.ContainsKey(legajo))
        {
            Alumnos.Remove(legajo);
        }
    }
}


