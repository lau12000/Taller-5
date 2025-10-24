using System;
using System.Collections.Generic;
using System.Linq;

namespace ListaDobleGenerica
{
    // Nodo genérico para la lista doblemente ligada
    public class Nodo<T>
    {
        public T Dato { get; set; }
        public Nodo<T> Siguiente { get; set; }
        public Nodo<T> Anterior { get; set; }

        public Nodo(T dato)
        {
            Dato = dato;
            Siguiente = null;
            Anterior = null;
        }
    }

    // Lista doblemente ligada genérica
    public class ListaDoble<T> where T : IComparable
    {
        private Nodo<T> cabeza;
        private Nodo<T> cola;

        public void Adicionar(T dato)
        {
            Nodo<T> nuevo = new Nodo<T>(dato);

            if (cabeza == null)
            {
                cabeza = cola = nuevo;
            }
            else
            {
                // Insertar en orden ascendente
                Nodo<T> actual = cabeza;
                while (actual != null && actual.Dato.CompareTo(dato) < 0)
                {
                    actual = actual.Siguiente;
                }

                if (actual == cabeza)
                {
                    nuevo.Siguiente = cabeza;
                    cabeza.Anterior = nuevo;
                    cabeza = nuevo;
                }
                else if (actual == null)
                {
                    cola.Siguiente = nuevo;
                    nuevo.Anterior = cola;
                    cola = nuevo;
                }
                else
                {
                    nuevo.Anterior = actual.Anterior;
                    nuevo.Siguiente = actual;
                    actual.Anterior.Siguiente = nuevo;
                    actual.Anterior = nuevo;
                }
            }
        }

        public void MostrarAdelante()
        {
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                Console.Write(actual.Dato + " ");
                actual = actual.Siguiente;
            }
            Console.WriteLine();
        }

        public void MostrarAtras()
        {
            Nodo<T> actual = cola;
            while (actual != null)
            {
                Console.Write(actual.Dato + " ");
                actual = actual.Anterior;
            }
            Console.WriteLine();
        }

        public void OrdenarDescendente()
        {
            // Invertir el orden de la lista
            Nodo<T> actual = cabeza;
            Nodo<T> temp = null;

            while (actual != null)
            {
                temp = actual.Anterior;
                actual.Anterior = actual.Siguiente;
                actual.Siguiente = temp;
                actual = actual.Anterior;
            }

            if (temp != null)
                cabeza = temp.Anterior;
        }

        public void MostrarModas()
        {
            List<T> elementos = new List<T>();
            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                elementos.Add(actual.Dato);
                actual = actual.Siguiente;
            }

            var grupos = elementos.GroupBy(x => x)
                                  .Select(g => new { Valor = g.Key, Frecuencia = g.Count() })
                                  .OrderByDescending(g => g.Frecuencia)
                                  .ToList();

            int maxFrecuencia = grupos.First().Frecuencia;
            var modas = grupos.Where(g => g.Frecuencia == maxFrecuencia).Select(g => g.Valor).ToList();

            Console.WriteLine("Moda(s): " + string.Join(", ", modas));
        }

        public void MostrarGrafico()
        {
            Dictionary<T, int> conteo = new Dictionary<T, int>();
            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                if (!conteo.ContainsKey(actual.Dato))
                    conteo[actual.Dato] = 0;
                conteo[actual.Dato]++;
                actual = actual.Siguiente;
            }

            foreach (var item in conteo)
            {
                Console.WriteLine($"{item.Key} {new string('*', item.Value)}");
            }
        }

        public bool Existe(T dato)
        {
            Nodo<T> actual = cabeza;
            while (actual != null)
            {
                if (actual.Dato.Equals(dato))
                    return true;
                actual = actual.Siguiente;
            }
            return false;
        }

        public void EliminarUnaOcurrencia(T dato)
        {
            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                if (actual.Dato.Equals(dato))
                {
                    if (actual == cabeza)
                    {
                        cabeza = cabeza.Siguiente;
                        if (cabeza != null) cabeza.Anterior = null;
                    }
                    else if (actual == cola)
                    {
                        cola = cola.Anterior;
                        cola.Siguiente = null;
                    }
                    else
                    {
                        actual.Anterior.Siguiente = actual.Siguiente;
                        actual.Siguiente.Anterior = actual.Anterior;
                    }
                    Console.WriteLine("Elemento eliminado.");
                    return;
                }
                actual = actual.Siguiente;
            }
            Console.WriteLine("Elemento no encontrado.");
        }

        public void EliminarTodasOcurrencias(T dato)
        {
            bool eliminado = false;
            Nodo<T> actual = cabeza;

            while (actual != null)
            {
                if (actual.Dato.Equals(dato))
                {
                    eliminado = true;
                    if (actual == cabeza)
                    {
                        cabeza = cabeza.Siguiente;
                        if (cabeza != null) cabeza.Anterior = null;
                    }
                    else if (actual == cola)
                    {
                        cola = cola.Anterior;
                        if (cola != null) cola.Siguiente = null;
                    }
                    else
                    {
                        actual.Anterior.Siguiente = actual.Siguiente;
                        actual.Siguiente.Anterior = actual.Anterior;
                    }
                }
                actual = actual.Siguiente;
            }

            if (eliminado)
                Console.WriteLine("Todas las ocurrencias fueron eliminadas.");
            else
                Console.WriteLine("No se encontraron elementos con ese valor.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ListaDoble<string> lista = new ListaDoble<string>();
            int opcion;

            do
            {
                Console.WriteLine("\n--- MENÚ LISTA DOBLEMENTE LIGADA ---");
                Console.WriteLine("1. Adicionar");
                Console.WriteLine("2. Mostrar hacia adelante");
                Console.WriteLine("3. Mostrar hacia atrás");
                Console.WriteLine("4. Ordenar descendentemente");
                Console.WriteLine("5. Mostrar moda(s)");
                Console.WriteLine("6. Mostrar gráfico");
                Console.WriteLine("7. Existe");
                Console.WriteLine("8. Eliminar una ocurrencia");
                Console.WriteLine("9. Eliminar todas las ocurrencias");
                Console.WriteLine("0. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese un elemento: ");
                        string valor = Console.ReadLine();
                        lista.Adicionar(valor);
                        break;
                    case 2:
                        lista.MostrarAdelante();
                        break;
                    case 3:
                        lista.MostrarAtras();
                        break;
                    case 4:
                        lista.OrdenarDescendente();
                        Console.WriteLine("Lista ordenada descendentemente.");
                        break;
                    case 5:
                        lista.MostrarModas();
                        break;
                    case 6:
                        lista.MostrarGrafico();
                        break;
                    case 7:
                        Console.Write("Ingrese el valor a buscar: ");
                        string bus = Console.ReadLine();
                        Console.WriteLine(lista.Existe(bus) ? "Sí existe." : "No existe.");
                        break;
                    case 8:
                        Console.Write("Ingrese el valor a eliminar: ");
                        string elim = Console.ReadLine();
                        lista.EliminarUnaOcurrencia(elim);
                        break;
                    case 9:
                        Console.Write("Ingrese el valor a eliminar: ");
                        string elimTodos = Console.ReadLine();
                        lista.EliminarTodasOcurrencias(elimTodos);
                        break;
                    case 0:
                        Console.WriteLine("Saliendo...");
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            } while (opcion != 0);
        }
    }
}
