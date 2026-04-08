using System;

class Program
{
    static void Main()
    {
        // 1. Arreglos para 20 productos (Usamos lo básico: string, int y double)
        string[] nombres = new string[20];
        string[] ids = new string[20];
        string[] tipos = new string[20];
        int[] cantidades = new int[20];
        double[] precios = new double[20];
        string[] fechas = new string[20];

        // 2. PRECARGA DE 10 PRODUCTOS (Para que ya aparezcan al iniciar)
        int n = 10;

        nombres[0] = "Leche"; ids[0] = "101"; tipos[0] = "Lacteos"; cantidades[0] = 50; precios[0] = 1.20; fechas[0] = "15/05/2024";
        nombres[1] = "Pan"; ids[1] = "102"; tipos[1] = "Panaderia"; cantidades[1] = 30; precios[1] = 0.50; fechas[1] = "20/04/2024";
        nombres[2] = "Arroz"; ids[2] = "103"; tipos[2] = "Granos"; cantidades[2] = 100; precios[2] = 0.85; fechas[2] = "01/01/2025";
        nombres[3] = "Jamon"; ids[3] = "104"; tipos[3] = "Embutidos"; cantidades[3] = 20; precios[3] = 4.50; fechas[3] = "10/05/2024";
        nombres[4] = "Queso"; ids[4] = "105"; tipos[4] = "Lacteos"; cantidades[4] = 15; precios[4] = 5.25; fechas[4] = "12/06/2024";
        nombres[5] = "Atun"; ids[5] = "106"; tipos[5] = "Enlatados"; cantidades[5] = 40; precios[5] = 1.75; fechas[5] = "30/11/2026";
        nombres[6] = "Pasta"; ids[6] = "107"; tipos[6] = "Abarrotes"; cantidades[6] = 60; precios[6] = 0.90; fechas[6] = "15/09/2025";
        nombres[7] = "Aceite"; ids[7] = "108"; tipos[7] = "Abarrotes"; cantidades[7] = 25; precios[7] = 3.20; fechas[7] = "20/02/2025";
        nombres[8] = "Huevos"; ids[8] = "109"; tipos[8] = "Granja"; cantidades[8] = 120; precios[8] = 0.15; fechas[8] = "25/04/2024";
        nombres[9] = "Yogurt"; ids[9] = "110"; tipos[9] = "Lacteos"; cantidades[9] = 35; precios[9] = 1.10; fechas[9] = "05/05/2024";

        int opcion = 0;

        // 3. MENU REPETITIVO
        while (opcion != 7)
        {
            Console.WriteLine("\n--- MENU DE INVENTARIO ---");
            Console.WriteLine("1. Mostrar todos los productos");
            Console.WriteLine("2. Promedio de precios");
            Console.WriteLine("3. Producto mas caro y mas barato");
            Console.WriteLine("4. Ver fechas de vencimiento");
            Console.WriteLine("5. Buscar (Nombre, ID o Tipo)");
            Console.WriteLine("6. Agregar nuevos productos");
            Console.WriteLine("7. Salir");
            Console.Write("Seleccione una opcion: ");
            opcion = int.Parse(Console.ReadLine());

            if (opcion == 1) Mostrar(nombres, ids, tipos, cantidades, precios, fechas, n);
            if (opcion == 2) CalcularPromedio(precios, n);
            if (opcion == 3) MayorMenor(nombres, precios, n);
            if (opcion == 4) VerVencimiento(nombres, fechas, n);
            if (opcion == 5) Buscar(nombres, ids, tipos, precios, n);
            if (opcion == 6) Registrar(nombres, ids, tipos, cantidades, precios, fechas, ref n);
        }
    }

    // FUNCION PARA AGREGAR PRODUCTOS
    static void Registrar(string[] nms, string[] ids, string[] tps, int[] cants, double[] precs, string[] fchs, ref int total)
    {
        Console.Write("¿Cuantos productos va a registrar?: ");
        int cantidad = int.Parse(Console.ReadLine());

        for (int i = 0; i < cantidad; i++)
        {
            if (total < 20)
            {
                Console.WriteLine("\nProducto nuevo:");
                Console.Write("Nombre: "); nms[total] = Console.ReadLine();
                Console.Write("ID: "); ids[total] = Console.ReadLine();
                Console.Write("Tipo: "); tps[total] = Console.ReadLine();
                Console.Write("Cantidad: "); cants[total] = int.Parse(Console.ReadLine());
                Console.Write("Precio: "); precs[total] = double.Parse(Console.ReadLine());
                Console.Write("Vencimiento: "); fchs[total] = Console.ReadLine();
                total++; // Aumentamos el contador de productos
            }
        }
    }

    // FUNCION PARA MOSTRAR TODO
    static void Mostrar(string[] nms, string[] ids, string[] tps, int[] cants, double[] precs, string[] fchs, int n)
    {
        Console.WriteLine("\nID - NOMBRE - TIPO - CANTIDAD - PRECIO - FECHA");
        for (int i = 0; i < n; i++)
        {
            // Usamos solo el signo + que es lo mas sencillo
            Console.WriteLine(ids[i] + " - " + nms[i] + " - " + tps[i] + " - " + cants[i] + " - $" + precs[i] + " - " + fchs[i]);
        }
    }

    // FUNCION PARA EL PROMEDIO
    static void CalcularPromedio(double[] precs, int n)
    {
        double suma = 0;
        for (int i = 0; i < n; i++)
        {
            suma = suma + precs[i];
        }
        Console.WriteLine("\nEl promedio de precios es: $" + (suma / n));
    }

    // FUNCION PARA EL MAS CARO Y BARATO
    static void MayorMenor(string[] nms, double[] precs, int n)
    {
        int pMayor = 0;
        int pMenor = 0;

        for (int i = 1; i < n; i++)
        {
            if (precs[i] > precs[pMayor]) pMayor = i;
            if (precs[i] < precs[pMenor]) pMenor = i;
        }

        Console.WriteLine("\nProducto mas caro: " + nms[pMayor] + " ($" + precs[pMayor] + ")");
        Console.WriteLine("Producto mas barato: " + nms[pMenor] + " ($" + precs[pMenor] + ")");
    }

    // FUNCION PARA VENCIMIENTOS
    static void VerVencimiento(string[] nms, string[] fchs, int n)
    {
        Console.WriteLine("\n--- Fechas de Vencimiento ---");
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(nms[i] + " vence el: " + fchs[i]);
        }
    }

    // FUNCION PARA BUSCAR
    static void Buscar(string[] nms, string[] ids, string[] tps, double[] precs, int n)
    {
        Console.Write("\nEscriba el nombre, ID o categoria a buscar: ");
        string buscar = Console.ReadLine();
        bool encontrado = false;

        for (int i = 0; i < n; i++)
        {
            // Si coincide con nombre, o con id, o con tipo
            if (nms[i] == buscar || ids[i] == buscar || tps[i] == buscar)
            {
                Console.WriteLine("¡Encontrado!: " + nms[i] + " | Precio: $" + precs[i]);
                encontrado = true;
            }
        }

        if (encontrado == false)
        {
            Console.WriteLine("Mensaje: Producto no encontrado.");
        }
    }
}