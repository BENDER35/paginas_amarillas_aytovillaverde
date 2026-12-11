using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace PaginasAmarillasAytoVillaverde
{
    // Clase para representar un registro de contacto
    public class Contacto
    {
        public string Nombre { get; set; } = "";
        public string Puesto { get; set; } = "";
        public string Telefono { get; set; } = "";
        public string Email { get; set; } = "";
        public string Area { get; set; } = "";
    }

    // Clase para gestionar la base de datos de contactos
    public class PaginasAmarillas
    {
        private readonly string _archivoDatos;
        private List<Contacto> _contactos;

        public PaginasAmarillas(string directorio)
        {
            _archivoDatos = Path.Combine(directorio, "datos_contacto.json");
            CargarDatos();
        }

        private void CargarDatos()
        {
            if (File.Exists(_archivoDatos))
            {
                var json = File.ReadAllText(_archivoDatos);
                _contactos = JsonSerializer.Deserialize<List<Contacto>>(json) ?? new List<Contacto>();
            }
            else
            {
                _contactos = new List<Contacto>();
                Console.WriteLine("Archivo de datos no encontrado, creando base de datos vacía.");
            }
        }

        public void GuardarDatos()
        {
            var json = JsonSerializer.Serialize(_contactos, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_archivoDatos, json);
            Console.WriteLine("Datos guardados correctamente.");
        }

        public void AgregarContacto(Contacto contacto)
        {
            _contactos.Add(contacto);
            GuardarDatos();
            Console.WriteLine($"Contacto agregado: {contacto.Nombre} - {contacto.Puesto}");
        }

        public List<Contacto> BuscarPorArea(string area)
        {
            return _contactos.FindAll(c => c.Area.Equals(area, StringComparison.OrdinalIgnoreCase));
        }

        public List<Contacto> BuscarPorNombre(string nombre)
        {
            return _contactos.FindAll(c => c.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));
        }

        public List<Contacto> ListarTodos()
        {
            return _contactos;
        }
    }

    class Program
    {
        static int Main(string[] args)
        {
            Console.WriteLine("=== Paginas Amarillas del Ayuntamiento de Villaverde ===");
            Console.WriteLine("Script de búsqueda de datos de contacto y personas de referencia.");
            Console.WriteLine();

            // Directorio de datos (en Windows usa %APPDATA%, en Linux usa ~/.config)
            string directorioDatos;
            #if WINDOWS
            directorioDatos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PaginasAmarillasAytoVillaverde");
            #else
            directorioDatos = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".config", "paginas_amarillas_aytovillaverde");
            #endif
            
            Directory.CreateDirectory(directorioDatos);

            var app = new PaginasAmarillas(directorioDatos);

            // Modo interactivo simple
            while (true)
            {
                Console.WriteLine("\nOpciones:");
                Console.WriteLine("1. Agregar contacto");
                Console.WriteLine("2. Buscar por área");
                Console.WriteLine("3. Buscar por nombre");
                Console.WriteLine("4. Listar todos");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                string? input = Console.ReadLine();
                if (!int.TryParse(input, out int opcion))
                {
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        AgregarContacto(app);
                        break;
                    case 2:
                        Console.Write("Introduzca el área: ");
                        string? area = Console.ReadLine();
                        var resultados = app.BuscarPorArea(area ?? "");
                        MostrarResultados(resultados);
                        break;
                    case 3:
                        Console.Write("Introduzca el nombre: ");
                        string? nombre = Console.ReadLine();
                        var resultados2 = app.BuscarPorNombre(nombre ?? "");
                        MostrarResultados(resultados2);
                        break;
                    case 4:
                        var todos = app.ListarTodos();
                        MostrarResultados(todos);
                        break;
                    case 5:
                        Console.WriteLine("Saliendo...");
                        return 0;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }
            }
        }

        static void AgregarContacto(PaginasAmarillas app)
        {
            Console.Write("Nombre: ");
            string? nombre = Console.ReadLine();
            Console.Write("Puesto: ");
            string? puesto = Console.ReadLine();
            Console.Write("Teléfono: ");
            string? telefono = Console.ReadLine();
            Console.Write("Email: ");
            string? email = Console.ReadLine();
            Console.Write("Área: ");
            string? area = Console.ReadLine();

            var contacto = new Contacto
            {
                Nombre = nombre ?? "",
                Puesto = puesto ?? "",
                Telefono = telefono ?? "",
                Email = email ?? "",
                Area = area ?? ""
            };

            app.AgregarContacto(contacto);
        }

        static void MostrarResultados(List<Contacto> contactos)
        {
            if (contactos.Count == 0)
            {
                Console.WriteLine("No se encontraron contactos.");
                return;
            }

            Console.WriteLine($"\nSe encontraron {contactos.Count} contacto(s):");
            Console.WriteLine(new string('-', 60));
            foreach (var c in contactos)
            {
                Console.WriteLine($"Nombre: {c.Nombre}");
                Console.WriteLine($"Puesto: {c.Puesto}");
                Console.WriteLine($"Teléfono: {c.Telefono}");
                Console.WriteLine($"Email: {c.Email}");
                Console.WriteLine($"Área: {c.Area}");
                Console.WriteLine(new string('-', 60));
            }
        }
    }
}