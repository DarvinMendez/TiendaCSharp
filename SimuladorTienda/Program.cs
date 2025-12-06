using System;
class Program
{
    static int[] Carrito = new int[50];
    static int[] CantidaCarrito = new int[50];
    static int ContadorCarrito = 0;

    static string[] productos_tienda = { "Galletas saladas", "Galletas dulces", "Chocolates", "Pan sobao", "Esponjoso", "Refresco", "Botella de agua", "Jugo", "Malta", "Gatorade" };
    static double[] precios_productos = { 5, 5, 50, 5, 10, 25, 15, 45, 40, 60 };
    static int[] stock_productos = { 100, 100, 50, 48, 25, 80, 70, 65, 40, 75 };
    static void Main(string[] args)
    {
        int opcion_categoria;
        bool salir = true;
        do
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine("================================================");
            System.Console.WriteLine("                SIMULADOR TIENDA                ");
            System.Console.WriteLine("================================================");
            Console.ResetColor();
            System.Console.WriteLine("VER PRODUCTOS[1]");
            System.Console.WriteLine("Agregar productos al carrito[2]");
            System.Console.WriteLine("VER CARRITO[3]");
            System.Console.WriteLine("ELIMINAR PRODUCTOS[4]");
            System.Console.WriteLine("VACIAR TODO EL CARRITO [5]");
            System.Console.WriteLine("SALIR[6]");
            Console.ForegroundColor = ConsoleColor.Green;
            System.Console.WriteLine("================================================");
            Console.ResetColor();
            System.Console.WriteLine("Seleccione una opcion: ");


            opcion_categoria = int.Parse(Console.ReadLine()!);

            switch (opcion_categoria)
            {
                case 1:
                    Catalogo();
                    break;
                case 2:
                    Agregar_Carrito();
                    break;
                case 3:
                    Ver_Carrito();
                    break;
                case 4:
                    Eliminar_Carrito();
                    break;
                case 5:
                    Vaciar_Carrito();
                    break;
                case 6:
                    System.Console.WriteLine("Desea salir del programa? (s/n)");
                    string respuesta_salir = Console.ReadLine()!.ToLower();
                    if (respuesta_salir == "s")
                    {
                        System.Console.WriteLine("Saliendo del programa...");
                        Thread.Sleep(1000);
                        return;
                    }
                    else
                    {
                        System.Console.WriteLine("operacion cancelada, regresando al menu...");
                        Thread.Sleep(1200);
                    }
                    break;

                default:

                    System.Console.WriteLine("Opcion invalida");
                    Thread.Sleep(3000);
                    break;
            }
        }
        while (salir);

    }

    static void Catalogo()
    {
        for (int i = 0; i < productos_tienda.Length; i++)
        {
            System.Console.WriteLine($"{i + 1}. {productos_tienda[i]} - RD${precios_productos[i]} - Stock: {stock_productos[i]}");
        }
        Console.ReadKey();
    }

    static void Agregar_Carrito()
    {
        string respuesta;
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("====Agregar Producto al Carrito====");
        Console.ResetColor();
        do
        {

            Catalogo();


            Console.WriteLine("Seleccione un Producto");
            int selecProducto = int.Parse(Console.ReadLine()!) - 1;

            if (selecProducto < 0 || selecProducto > productos_tienda.Length)
            {
                Console.WriteLine("Producto Inválido");
                Console.ReadKey();
                return;

            }

            Console.WriteLine("Seleccione cantidad: ");
            int cantidadProducto = int.Parse(Console.ReadLine()!);

            if (cantidadProducto <= 0 || cantidadProducto > stock_productos[selecProducto])
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Supera stock existente");
                Console.ResetColor();
                Console.ReadKey();
                return;

            }

            stock_productos[selecProducto] -= cantidadProducto;

            bool existencias = false;
            for (int i = 0; i < ContadorCarrito; i++)
            {
                if (Carrito[i] == selecProducto)
                {
                    CantidaCarrito[i] += cantidadProducto;
                    existencias = true;
                    break;
                }
            }

            if (!existencias)
            {
                Carrito[ContadorCarrito] = selecProducto;
                CantidaCarrito[ContadorCarrito] = cantidadProducto;
                ContadorCarrito++;
            }
            Console.WriteLine($"{cantidadProducto} - {productos_tienda[selecProducto]} Agregando al carrito");
            System.Console.WriteLine("¿Desea agregar otro producto? (s/n)");
            respuesta = Console.ReadLine()!.ToLower();
        } while (respuesta != "n");



    }


    static void Ver_Carrito()
    {
        double subTotal = 0;
        if (ContadorCarrito == -1)
        {
            System.Console.WriteLine("El carrito esta vacio");
        }
        else
        {
            double totalCompra = 0;
            for (int i = 0; i < ContadorCarrito; i++)
            {
                int indiceProducto = Carrito[i];
                string Nombre_Producto = productos_tienda[indiceProducto];
                double precioUnitario = precios_productos[indiceProducto];
                int cantidad = CantidaCarrito[i];
                subTotal = precioUnitario * cantidad;

                System.Console.WriteLine($"{i + 1} - {Nombre_Producto} - RD${precioUnitario} - Unit: {cantidad} = RD${subTotal}");
                totalCompra += subTotal;
                if (cantidad >= 3)
                {
                    double descuento = subTotal * 0.10;
                    totalCompra -= descuento;
                    System.Console.WriteLine($"  Descuento por cantidad RD${descuento}");
                }
            }
            //System.Console.WriteLine($"Sub total RD${subTotal}");
            System.Console.WriteLine("-------------------------------------------------------------------");
            System.Console.WriteLine($"Total a pagar RD${totalCompra}");
        }

        Console.ReadKey();
    }

    static void Eliminar_Carrito()
    {

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("====Eliminar Productos del Carrito====");
        Console.ResetColor();
        Ver_Carrito();


        System.Console.WriteLine("Indique el producto que desea eliminar: ");
        int opcion_eliminar = int.Parse(Console.ReadLine()!);

        int indiceAeliminar = opcion_eliminar - 1;

        for (int i = indiceAeliminar; i < ContadorCarrito - 1; i++)
        {
            Carrito[i] = Carrito[i + 1];
        }
        ContadorCarrito--;
        Thread.Sleep(1000);
        Console.WriteLine($"{productos_tienda[opcion_eliminar]} Eliminado del carrito");
    }




    static void Vaciar_Carrito()
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("===VACIAR CARRITO===");

        Array.Clear(Carrito, 0, Carrito.Length);
        ContadorCarrito = 0;

        Console.WriteLine("El carrito ha sido vaciado");
        Console.ReadKey();
    }



}
