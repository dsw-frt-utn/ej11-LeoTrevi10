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
        CasoDictionary.AgregarAlumno(101, new Alumno(101, "Ana", 8.5));
        CasoDictionary.AgregarAlumno(102, new Alumno(102, "Juan", 7.0));
        CasoDictionary.AgregarAlumno(103, new Alumno(103, "María", 9.2));
        Console.WriteLine("=== Alumnos en el Diccionario ===");
        foreach (KeyValuePair<int, Alumno> item in CasoDictionary.ObtenerDiccionario())
        {
            Console.WriteLine(item.Value.ToString());
        }

        Console.WriteLine("\n=== Buscando Legajo 102 ===");
        Alumno? encontrado = CasoDictionary.BuscarAlumno(102);
        if (encontrado != null)
        {
            Console.WriteLine($"Alumno encontrado: {encontrado}");
        }

        Console.WriteLine("\n=== Buscando Legajo 999 ===");
        Alumno? noEncontrado = CasoDictionary.BuscarAlumno(999);
        if (noEncontrado == null)
        {
            Console.WriteLine("No existe");
        }

        Console.WriteLine("\n=== Eliminando Legajo 101 y listando de nuevo ===");
        CasoDictionary.EliminarAlumno(101);

        foreach (KeyValuePair<int, Alumno> item in CasoDictionary.ObtenerDiccionario())
        {
            Console.WriteLine(item.Value.ToString());
        }
    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        List<Libro> listaLibros = Libro.CrearLista();

        Console.WriteLine("=== 1. Primer Libro ===");
        Console.WriteLine(CasoLinq.GetPrimero(listaLibros)?.Titulo);

        Console.WriteLine("\n=== 2. Último Libro ===");
        Console.WriteLine(CasoLinq.GetUltimo(listaLibros)?.Titulo);

        Console.WriteLine("\n=== 3. Suma Total de Precios ===");
        Console.WriteLine(CasoLinq.GetTotalPrecios(listaLibros).ToString("C"));

        Console.WriteLine("\n=== 4. Promedio de Precios ===");
        Console.WriteLine(CasoLinq.GetPromedioPrecios(listaLibros).ToString("C"));

        Console.WriteLine("\n=== 5. Libros con Id > 15 ===");
        foreach (var libro in CasoLinq.GetListById(listaLibros))
        {
            Console.WriteLine($"Id: {libro.Id} - Título: {libro.Titulo}");
        }

        Console.WriteLine("\n=== 6. Títulos y Precios (formato moneda) ===");
        foreach (var texto in CasoLinq.GetLibros(listaLibros))
        {
            Console.WriteLine(texto);
        }

        Console.WriteLine("\n=== 7. Libro más caro ===");
        var masCaro = CasoLinq.GetMayorPrecio(listaLibros);
        Console.WriteLine($"Título: {masCaro?.Titulo} ({masCaro?.Precio:C})");

        Console.WriteLine("\n=== 8. Libro más barato ===");
        var masBarato = CasoLinq.GetMenorPrecio(listaLibros);
        Console.WriteLine($"Título: {masBarato?.Titulo} ({masBarato?.Precio:C})");

        Console.WriteLine("\n=== 9. Libros con precio MAYOR al promedio ===");
        foreach (var libro in CasoLinq.GetMayorPromedio(listaLibros))
        {
            Console.WriteLine($"Título: {libro.Titulo} ({libro.Precio:C})");
        }

        Console.WriteLine("\n=== 10. Libros ordenados (Z-A) ===");
        foreach (var libro in CasoLinq.GetLibrosOrdenadosDesc(listaLibros))
        {
            Console.WriteLine($"Título: {libro.Titulo}");
        }
    }
}
