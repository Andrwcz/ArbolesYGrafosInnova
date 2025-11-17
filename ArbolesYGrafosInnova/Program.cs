using System;
using System.Collections.Generic;
using ArbolesYGrafosInnova.Estructuras;
using ArbolesYGrafosInnova.Algoritmos;

namespace ArbolesYGrafosInnova
{
    class Program
    {
        static ArbolGeneral arbol = null;
        static Grafo grafo = new Grafo();

        static void Main()
        {
            Console.Title = "Sistema Innovatec - Árboles y Grafos";
            MainMenu();
        }

        static void MainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("      SISTEMA DE INNOVATEC (Consola)    ");
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("1) Administrar Árbol Organizativo");
                Console.WriteLine("2) Administrar Grafo (Mapa de edificios)");
                Console.WriteLine("3) Calcular Ruta más corta");
                Console.WriteLine("0) Salir");
                Console.Write("Seleccione una opción: ");

                var k = Console.ReadLine();
                switch (k)
                {
                    case "1":
                        MenuArbol();
                        break;
                    case "2":
                        MenuGrafo();
                        break;
                    case "3":
                        MenuRuta();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opción inválida. Presiona Enter para continuar...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        #region Menu Arbol
        static void MenuArbol()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Árbol Organizativo ===");
                Console.WriteLine("1) Crear raíz (si no existe)");
                Console.WriteLine("2) Insertar área/empleado");
                Console.WriteLine("3) Buscar nodo");
                Console.WriteLine("4) Recorrer (preorden)");
                Console.WriteLine("5) Contar nodos");
                Console.WriteLine("6) Obtener nivel de un nodo");
                Console.WriteLine("0) Volver al menú principal");
                Console.Write("Opción: ");

                var opt = Console.ReadLine();
                switch (opt)
                {
                    case "1":
                        CrearRaiz();
                        break;
                    case "2":
                        InsertarNodo();
                        break;
                    case "3":
                        BuscarNodo();
                        break;
                    case "4":
                        RecorrerArbol();
                        break;
                    case "5":
                        ContarNodos();
                        break;
                    case "6":
                        NivelNodo();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Pause();
                        break;
                }
            }
        }

        static void CrearRaiz()
        {
            Console.Write("Nombre de la raíz (ej. Dirección): ");
            var nombre = Console.ReadLine().Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("Nombre vacío.");
                Pause();
                return;
            }

            if (arbol == null)
            {
                arbol = new ArbolGeneral(nombre);
                Console.WriteLine($"Raíz '{nombre}' creada.");
            }
            else
            {
                Console.WriteLine($"Ya existe raíz: '{arbol.Raiz.Nombre}'. Si quieres cambiarla, reinicia la app.");
            }
            Pause();
        }

        static void InsertarNodo()
        {
            if (!CheckArbol()) return;

            Console.Write("Nombre del padre: ");
            var padre = Console.ReadLine().Trim();
            Console.Write("Nombre del nuevo nodo: ");
            var hijo = Console.ReadLine().Trim();

            if (string.IsNullOrEmpty(padre) || string.IsNullOrEmpty(hijo))
            {
                Console.WriteLine("Datos inválidos.");
                Pause();
                return;
            }

            var encontrado = arbol.Buscar(arbol.Raiz, padre);
            if (encontrado == null)
            {
                Console.WriteLine($"No se encontró el padre '{padre}'.");
            }
            else
            {
                encontrado.Hijos.Add(new NodoArbol(hijo));
                Console.WriteLine($"Nodo '{hijo}' insertado como hijo de '{padre}'.");
            }
            Pause();
        }

        static void BuscarNodo()
        {
            if (!CheckArbol()) return;

            Console.Write("Nombre a buscar: ");
            var nombre = Console.ReadLine().Trim();
            var res = arbol.Buscar(arbol.Raiz, nombre);
            Console.WriteLine(res != null ? $"Nodo '{nombre}' encontrado." : $"Nodo '{nombre}' NO encontrado.");
            Pause();
        }

        static void RecorrerArbol()
        {
            if (!CheckArbol()) return;
            Console.WriteLine("Recorrido (preorden):");
            arbol.Recorrer(arbol.Raiz);
            Pause();
        }

        static void ContarNodos()
        {
            if (!CheckArbol()) return;
            int total = arbol.Contar(arbol.Raiz);
            Console.WriteLine($"Total de nodos: {total}");
            Pause();
        }

        static void NivelNodo()
        {
            if (!CheckArbol()) return;
            Console.Write("Nombre del nodo: ");
            var nombre = Console.ReadLine().Trim();
            int nivel = arbol.Nivel(arbol.Raiz, nombre, 0);
            if (nivel == -1)
                Console.WriteLine($"Nodo '{nombre}' no encontrado.");
            else
                Console.WriteLine($"Nivel de '{nombre}': {nivel}");
            Pause();
        }

        static bool CheckArbol()
        {
            if (arbol == null)
            {
                Console.WriteLine("El árbol no existe. Crea la raíz primero.");
                Pause();
                return false;
            }
            return true;
        }
        #endregion

        #region Menu Grafo
        static void MenuGrafo()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Grafo (Mapa de edificios) ===");
                Console.WriteLine("1) Agregar edificio (vértice)");
                Console.WriteLine("2) Conectar edificios (arista ponderada)");
                Console.WriteLine("3) Mostrar conexiones");
                Console.WriteLine("4) Validar conexión entre dos edificios");
                Console.WriteLine("5) Listar edificios");
                Console.WriteLine("0) Volver");
                Console.Write("Opción: ");

                var opt = Console.ReadLine();
                switch (opt)
                {
                    case "1":
                        AgregarEdificio();
                        break;
                    case "2":
                        ConectarEdificios();
                        break;
                    case "3":
                        grafo.MostrarAdyacencias();
                        Pause();
                        break;
                    case "4":
                        ValidarConexion();
                        break;
                    case "5":
                        ListarVertices();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Opción inválida.");
                        Pause();
                        break;
                }
            }
        }

        static void AgregarEdificio()
        {
            Console.Write("Nombre del edificio (ej. A): ");
            var v = Console.ReadLine().Trim();
            if (string.IsNullOrEmpty(v))
            {
                Console.WriteLine("Nombre inválido.");
                Pause();
                return;
            }
            if (grafo.ExisteVertice(v))
            {
                Console.WriteLine("El edificio ya existe.");
            }
            else
            {
                grafo.AgregarVertice(v);
                Console.WriteLine($"Edificio '{v}' agregado.");
            }
            Pause();
        }

        static void ConectarEdificios()
        {
            Console.Write("Edificio A: ");
            var a = Console.ReadLine().Trim();
            Console.Write("Edificio B: ");
            var b = Console.ReadLine().Trim();
            Console.Write("Distancia (entero): ");
            if (!int.TryParse(Console.ReadLine(), out int peso) || peso <= 0)
            {
                Console.WriteLine("Peso inválido.");
                Pause();
                return;
            }

            grafo.AgregarArista(a, b, peso);
            Console.WriteLine($"Conexión creada: {a} <-> {b} ({peso}).");
            Pause();
        }

        static void ValidarConexion()
        {
            Console.Write("Origen: ");
            var a = Console.ReadLine().Trim();
            Console.Write("Destino: ");
            var b = Console.ReadLine().Trim();

            if (!grafo.ExisteVertice(a) || !grafo.ExisteVertice(b))
            {
                Console.WriteLine("Alguno de los edificios no existe.");
                Pause();
                return;
            }

            bool conectados = grafo.EstanConectados(a, b);
            Console.WriteLine(conectados ? $"'{a}' y '{b}' están conectados (hay camino)." : $"No existe camino entre '{a}' y '{b}'.");
            Pause();
        }

        static void ListarVertices()
        {
            var verts = grafo.ListarVertices();
            Console.WriteLine("Edificios:");
            foreach (var v in verts) Console.WriteLine("- " + v);
            Pause();
        }
        #endregion

        #region Menu Ruta
        static void MenuRuta()
        {
            Console.Clear();
            Console.WriteLine("=== Calcular Ruta más corta (Dijkstra) ===");
            Console.Write("Origen: ");
            var origen = Console.ReadLine().Trim();
            Console.Write("Destino: ");
            var destino = Console.ReadLine().Trim();

            if (!grafo.ExisteVertice(origen) || !grafo.ExisteVertice(destino))
            {
                Console.WriteLine("Alguno de los vértices no existe.");
                Pause();
                return;
            }

            var ruta = Dijkstra.CalcularRuta(grafo.ObtenerAdyacencias(), origen, destino);
            if (ruta == null || ruta.Count == 0)
            {
                Console.WriteLine("No existe ruta entre los nodos.");
            }
            else
            {
                int distancia = CalcularDistanciaTotal(ruta);
                Console.WriteLine("Ruta encontrada:");
                Console.WriteLine(string.Join(" -> ", ruta));
                Console.WriteLine($"Distancia total: {distancia}");
            }
            Pause();
        }

        static int CalcularDistanciaTotal(List<string> ruta)
        {
            int suma = 0;
            for (int i = 0; i < ruta.Count - 1; i++)
            {
                int p = grafo.ObtenerPesoEntre(ruta[i], ruta[i + 1]);
                if (p < 0) return int.MaxValue; 
                suma += p;
            }
            return suma;
        }
        #endregion

        static void Pause()
        {
            Console.WriteLine("\nPresiona Enter para continuar...");
            Console.ReadLine();
        }
    }
}