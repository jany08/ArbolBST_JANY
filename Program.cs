using System;

class Nodo
{
    public int Valor;
    public Nodo? Izquierdo;
    public Nodo? Derecho;

    public Nodo(int valor)
    {
        Valor = valor;
        Izquierdo = null;
        Derecho = null;
    }
}

class ArbolBinarioBusqueda
{
    public Nodo? Raiz;

    public Nodo Insertar(Nodo? raiz, int valor)
    {
        if (raiz == null)
            return new Nodo(valor);

        if (valor < raiz.Valor)
            raiz.Izquierdo = Insertar(raiz.Izquierdo, valor);
        else if (valor > raiz.Valor)
            raiz.Derecho = Insertar(raiz.Derecho, valor);

        return raiz;
    }

    public bool Buscar(Nodo? raiz, int valor)
    {
        if (raiz == null) return false;
        if (raiz.Valor == valor) return true;

        if (valor < raiz.Valor)
            return Buscar(raiz.Izquierdo, valor);
        else
            return Buscar(raiz.Derecho, valor);
    }

    public void InOrden(Nodo? raiz)
    {
        if (raiz != null)
        {
            InOrden(raiz.Izquierdo);
            Console.Write(raiz.Valor + " ");
            InOrden(raiz.Derecho);
        }
    }

    public void PreOrden(Nodo? raiz)
    {
        if (raiz != null)
        {
            Console.Write(raiz.Valor + " ");
            PreOrden(raiz.Izquierdo);
            PreOrden(raiz.Derecho);
        }
    }

    public void PostOrden(Nodo? raiz)
    {
        if (raiz != null)
        {
            PostOrden(raiz.Izquierdo);
            PostOrden(raiz.Derecho);
            Console.Write(raiz.Valor + " ");
        }
    }

    public int Minimo(Nodo raiz)
    {
        while (raiz.Izquierdo != null)
            raiz = raiz.Izquierdo;
        return raiz.Valor;
    }

    public int Maximo(Nodo raiz)
    {
        while (raiz.Derecho != null)
            raiz = raiz.Derecho;
        return raiz.Valor;
    }

    public int Altura(Nodo? raiz)
    {
        if (raiz == null) return 0;
        return 1 + Math.Max(Altura(raiz.Izquierdo), Altura(raiz.Derecho));
    }

    public Nodo? Eliminar(Nodo? raiz, int valor)
    {
        if (raiz == null) return null;

        if (valor < raiz.Valor)
            raiz.Izquierdo = Eliminar(raiz.Izquierdo, valor);
        else if (valor > raiz.Valor)
            raiz.Derecho = Eliminar(raiz.Derecho, valor);
        else
        {
            if (raiz.Izquierdo == null)
                return raiz.Derecho;
            if (raiz.Derecho == null)
                return raiz.Izquierdo;

            raiz.Valor = Minimo(raiz.Derecho);
            raiz.Derecho = Eliminar(raiz.Derecho, raiz.Valor);
        }

        return raiz;
    }

    public void Limpiar()
    {
        Raiz = null;
    }
}

class Program
{
    static void Main(string[] args)
    {
        ArbolBinarioBusqueda arbol = new ArbolBinarioBusqueda();
        int opcion;
        int valor;

        do
        {
            Console.WriteLine("\n--- MENU BST ---");
            Console.WriteLine("1. Insertar");
            Console.WriteLine("2. Buscar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Recorridos");
            Console.WriteLine("5. Minimo, Maximo y Altura");
            Console.WriteLine("6. Limpiar Arbol");
            Console.WriteLine("7. Salir");
            Console.Write("Seleccione: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Ingrese una opcion valida.");
                opcion = 0;
                continue;
            }

            switch (opcion)
            {
                case 1:
                    Console.Write("Valor: ");
                    if (int.TryParse(Console.ReadLine(), out valor))
                    {
                        arbol.Raiz = arbol.Insertar(arbol.Raiz, valor);
                        Console.WriteLine("Valor insertado correctamente.");
                    }
                    else
                    {
                        Console.WriteLine("Ingrese un numero valido.");
                    }
                    break;

                case 2:
                    Console.Write("Valor a buscar: ");
                    if (int.TryParse(Console.ReadLine(), out valor))
                    {
                        Console.WriteLine(arbol.Buscar(arbol.Raiz, valor) ? "Encontrado" : "No encontrado");
                    }
                    else
                    {
                        Console.WriteLine("Ingrese un numero valido.");
                    }
                    break;

                case 3:
                    Console.Write("Valor a eliminar: ");
                    if (int.TryParse(Console.ReadLine(), out valor))
                    {
                        arbol.Raiz = arbol.Eliminar(arbol.Raiz, valor);
                        Console.WriteLine("Proceso de eliminacion realizado.");
                    }
                    else
                    {
                        Console.WriteLine("Ingrese un numero valido.");
                    }
                    break;

                case 4:
                    if (arbol.Raiz == null)
                    {
                        Console.WriteLine("Arbol vacio.");
                    }
                    else
                    {
                        Console.WriteLine("InOrden:");
                        arbol.InOrden(arbol.Raiz);
                        Console.WriteLine("\nPreOrden:");
                        arbol.PreOrden(arbol.Raiz);
                        Console.WriteLine("\nPostOrden:");
                        arbol.PostOrden(arbol.Raiz);
                        Console.WriteLine();
                    }
                    break;

                case 5:
                    if (arbol.Raiz != null)
                    {
                        Console.WriteLine("Minimo: " + arbol.Minimo(arbol.Raiz));
                        Console.WriteLine("Maximo: " + arbol.Maximo(arbol.Raiz));
                        Console.WriteLine("Altura: " + arbol.Altura(arbol.Raiz));
                    }
                    else
                    {
                        Console.WriteLine("Arbol vacio.");
                    }
                    break;

                case 6:
                    arbol.Limpiar();
                    Console.WriteLine("Arbol limpiado.");
                    break;

                case 7:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

        } while (opcion != 7);
    }
}