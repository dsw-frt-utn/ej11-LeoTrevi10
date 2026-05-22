using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;


internal class Ejemplos
{
    //Agregar 3 alumnos a la lista
    //Listar por consola los alumnos
    //Buscar por nombre un alumno que exista y mostrar por consola
    //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
    //Eliminar un alumno y listar por consola los alumnos
    //Eliminar el primer elemento de la lista y listar por consola los alumnos
    public static void EjemploList()
    {
        Alumno al1 = new Alumno(101, "Juan Perez", 8.5);
        Alumno al2 = new Alumno(102, "Maria Rodriguez", 9.2);
        Alumno al3 = new Alumno(103, "Lucas Gomez", 6.8);

        CasoList.AgregarAlumno(al1);
        CasoList.AgregarAlumno(al2);
        CasoList.AgregarAlumno(al3);
        CasoList.MostrarAlumnos();
        CasoList.BuscarAlumno("Maria Rodriguez");
        CasoList.BuscarAlumno("Ana Lopez");
        CasoList.EliminarAlumno(al2);
        CasoList.MostrarAlumnos();
        CasoList.EliminarEnPosicion(0);
        CasoList.MostrarAlumnos();

    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {

    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {

    }
}
