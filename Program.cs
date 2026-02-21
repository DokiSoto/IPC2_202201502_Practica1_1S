
using IPC2Practica1;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static List<MAterialBiblioteca> libros = new List<MAterialBiblioteca>();
    static void Main(string[] args)
    {

        int opcion;
        int opcion2;

        do
        {

            Console.WriteLine("\n--- Sistems Biblioteca ");
            Console.WriteLine("1. Registrar Libro");
            Console.WriteLine("2. gestionar Iformacion");
            Console.WriteLine("3. Salir");

            opcion = int.Parse(Console.ReadLine());

            if (opcion == 0)
            {
                Console.WriteLine("aqui no hay nada xd");
            }
            switch (opcion)
            {
                case 1:

                    do
                    {
                        Console.WriteLine("1. registrar libro fisico");
                        Console.WriteLine("2. registrar libro digital");
                        Console.WriteLine("3. regresar");

                        opcion2 = int.Parse(Console.ReadLine());

                        switch (opcion2)
                        {
                            case 1:
                                RegistrarFisico();
                                break;
                            case 2:
                                RegistrarDigital();
                                break;

                        }

                    } while (opcion2 != 3);
                    break;



                case 2:
                    int opcion3;

                    do
                    {
                        Console.WriteLine("GESTION DE LIBROS");
                        Console.WriteLine("1. Mostrar Libros");
                        Console.WriteLine("2. Prestar Libro");
                        Console.WriteLine("3. Devolver Libro");
                        Console.WriteLine("4. Regresar");

                        opcion3 = int.Parse(Console.ReadLine());

                        switch (opcion3)
                        {
                            case 1:
                                MOstrarLibros();
                                break;
                            case 2:
                                Prestar();
                                break;
                            case 3:
                                devolver();
                                break;
                        }
                    }while(opcion3 != 4);
                    break;

            }
        } while (opcion != 3); {
            Console.WriteLine("ADIOS");
        }
        ;
           
    }
    public static void RegistrarDigital()
    {
        Console.WriteLine("TITULO: ");
        string titulo = Console.ReadLine();
        Console.WriteLine("AUTOR: ");
        string autor = Console.ReadLine();
        Console.WriteLine("PESP (MB): ");
        double peso = double.Parse(Console.ReadLine());

        libros.Add(new LibroDigital(titulo, autor, peso));
    }

    public static void RegistrarFisico()
    {
        Console.WriteLine("TITULO: ");
        string titulo = Console.ReadLine();
        Console.WriteLine("AUTOR: ");
        string autor = Console.ReadLine();
        Console.WriteLine("NUMERO EJEMPLR");
        int numero = int.Parse(Console.ReadLine());

        libros.Add(new LibroFisico(titulo, autor, numero));
    }

    public static void Prestar()
    {
        MOstrarLibros();
        Console.WriteLine("Seleccione un libro para prestar");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index >= 0 && index < libros.Count)
        {
            libros[index].prestar();
        }
        else
        {
            Console.WriteLine("Opción inválida.");
        }

    }

    public static void devolver()
    {
        MOstrarLibros();

        Console.WriteLine("Seleccione número de libro a devolver:");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index >= 0 && index < libros.Count)
        {
            libros[index].devolver();
        }
        else
        {
            Console.WriteLine("Opción inválida.");
        }

    }

    public static void MOstrarLibros()
    {
        if (libros.Count == 0)
        {
            Console.WriteLine("No hay libros registrados.");
            return;
        }

        for (int i = 0; i < libros.Count; i++)
        {
            Console.WriteLine("\nLibro #" + (i + 1));
            libros[i].Mostrarinformacion();
        }

    }
}
