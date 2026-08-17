using System;

namespace BST_Nombre_Apellido
{
    // Representa cada elemento que se guarda dentro del árbol
    class Nodo
    {
        public int Valor;
        public Nodo Izquierdo;
        public Nodo Derecho;

        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }

    class ArbolBinario
    {
        private Nodo raiz;

        // Agrega un nuevo valor al árbol
        public void Insertar(int valor)
        {
            raiz = InsertarRecursivo(raiz, valor);
        }

        private Nodo InsertarRecursivo(Nodo actual, int valor)
        {
            if (actual == null)
            {
                return new Nodo(valor);
            }

            if (valor < actual.Valor)
            {
                actual.Izquierdo = InsertarRecursivo(actual.Izquierdo, valor);
            }
            else if (valor > actual.Valor)
            {
                actual.Derecho = InsertarRecursivo(actual.Derecho, valor);
            }
            else
            {
                Console.WriteLine("Ese número ya existe en el árbol.");
            }

            return actual;
        }

        // Busca un valor dentro del árbol
        public bool Buscar(int valor)
        {
            return BuscarRecursivo(raiz, valor);
        }

        private bool BuscarRecursivo(Nodo actual, int valor)
        {
            if (actual == null)
            {
                return false;
            }

            if (actual.Valor == valor)
            {
                return true;
            }

            if (valor < actual.Valor)
            {
                return BuscarRecursivo(actual.Izquierdo, valor);
            }

            return BuscarRecursivo(actual.Derecho, valor);
        }

        // Recorrido Inorden: Izquierda - Raíz - Derecha
        public void Inorden()
        {
            InordenRecursivo(raiz);
            Console.WriteLine();
        }

        private void InordenRecursivo(Nodo actual)
        {
            if (actual != null)
            {
                InordenRecursivo(actual.Izquierdo);
                Console.Write(actual.Valor + " ");
                InordenRecursivo(actual.Derecho);
            }
        }

        // Recorrido Preorden: Raíz - Izquierda - Derecha
        public void Preorden()
        {
            PreordenRecursivo(raiz);
            Console.WriteLine();
        }

        private void PreordenRecursivo(Nodo actual)
        {
            if (actual != null)
            {
                Console.Write(actual.Valor + " ");
                PreordenRecursivo(actual.Izquierdo);
                PreordenRecursivo(actual.Derecho);
            }
        }

        // Recorrido Postorden: Izquierda - Derecha - Raíz
        public void Postorden()
        {
            PostordenRecursivo(raiz);
            Console.WriteLine();
        }

        private void PostordenRecursivo(Nodo actual)
        {
            if (actual != null)
            {
                PostordenRecursivo(actual.Izquierdo);
                PostordenRecursivo(actual.Derecho);
                Console.Write(actual.Valor + " ");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            ArbolBinario arbol = new ArbolBinario();
            int opcion;

            do
            {
                Console.Clear();

                Console.WriteLine("==================================");
                Console.WriteLine("       ARBOL BINARIO DE BUSQUEDA");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Insertar nodo");
                Console.WriteLine("2. Buscar nodo");
                Console.WriteLine("3. Mostrar recorrido Inorden");
                Console.WriteLine("4. Mostrar recorrido Preorden");
                Console.WriteLine("5. Mostrar recorrido Postorden");
                Console.WriteLine("6. Salir");
                Console.WriteLine("==================================");
                Console.Write("Seleccione una opcion: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nDebe ingresar una opcion valida.");
                    Console.WriteLine("Presione ENTER para continuar...");
                    Console.ReadLine();
                    continue;
                }

                Console.WriteLine();

                switch (opcion)
                {
                    case 1:
                        Console.Write("Ingrese el numero que desea insertar: ");

                        if (int.TryParse(Console.ReadLine(), out int numero))
                        {
                            arbol.Insertar(numero);
                        }
                        else
                        {
                            Console.WriteLine("El valor ingresado no es un numero entero.");
                        }

                        Pausar();
                        break;

                    case 2:
                        Console.Write("Ingrese el numero que desea buscar: ");

                        if (int.TryParse(Console.ReadLine(), out int buscar))
                        {
                            if (arbol.Buscar(buscar))
                            {
                                Console.WriteLine("El numero " + buscar + " si se encuentra en el arbol.");
                            }
                            else
                            {
                                Console.WriteLine("El numero " + buscar + " no se encuentra en el arbol.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Debe ingresar un numero entero.");
                        }

                        Pausar();
                        break;

                    case 3:
                        Console.WriteLine("Recorrido Inorden:");
                        arbol.Inorden();

                        Pausar();
                        break;

                    case 4:
                        Console.WriteLine("Recorrido Preorden:");
                        arbol.Preorden();

                        Pausar();
                        break;

                    case 5:
                        Console.WriteLine("Recorrido Postorden:");
                        arbol.Postorden();

                        Pausar();
                        break;

                    case 6:
                        Console.WriteLine("Programa finalizado.");
                        break;

                    default:
                        Console.WriteLine("La opcion seleccionada no existe.");
                        Pausar();
                        break;
                }

            } while (opcion != 6);
        }

        static void Pausar()
        {
            Console.WriteLine();
            Console.WriteLine("Presione ENTER para regresar al menu...");
            Console.ReadLine();
        }
    }
}