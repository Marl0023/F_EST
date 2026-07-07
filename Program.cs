
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

class MerkleSimple
{
    static string Hash(string texto)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(texto));

            string hex = BitConverter.ToString(bytes).Replace("-", "").ToLower();

            return hex.Substring(0, 12);
        }
    }


    static List<string> transacciones = new List<string>
    {
        "Alice paga 2 BTC a Bob",
        "Bob paga 1 BTC a Carla",
        "Carla paga 0.5 BTC a David",
        "David paga 3 BTC a Eva"
    };

    static void Main()
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n==============================================");
            Console.WriteLine("            DEMO: ÁRBOL DE MERKLE ");
            Console.WriteLine("==============================================");
            Console.WriteLine("1) Ver transacciones y construir el árbol");
            Console.WriteLine("2) Cambiar una transacción (simular fraude)");
            Console.WriteLine("0) Salir");
            Console.Write("Elige una opción: ");

            string opcion = Console.ReadLine();

            if (opcion == "1")
            {
                MostrarArbol();
            }
            else if (opcion == "2")
            {
                CambiarTransaccion();
            }
            else if (opcion == "0")
            {
                salir = true;
            }
            else
            {
                Console.WriteLine("Opción inválida, intenta de nuevo.");
            }
        }
    }


    static void MostrarArbol()
    {
        Console.WriteLine("\n--- Transacciones actuales ---");
        for (int i = 0; i < transacciones.Count; i++)
            Console.WriteLine($"  TX{i + 1}: {transacciones[i]}");


        List<string> nivelActual = new List<string>();
        Console.WriteLine("\n--- Paso 1: Hash de cada transacción (las hojas) ---");
        foreach (var tx in transacciones)
        {
            string h = Hash(tx);
            nivelActual.Add(h);
            Console.WriteLine($"  Hash(\"{tx}\") = {h}");
        }

        int nivel = 2;
        while (nivelActual.Count > 1)
        {
            Console.WriteLine($"\n--- Paso {nivel}: combinar hashes de a pares ---");
            List<string> siguienteNivel = new List<string>();

            for (int i = 0; i < nivelActual.Count; i += 2)
            {
                string izquierdo = nivelActual[i];

                string derecho = (i + 1 < nivelActual.Count) ? nivelActual[i + 1] : nivelActual[i];

                string combinado = Hash(izquierdo + derecho);
                Console.WriteLine($"  Hash({izquierdo} + {derecho}) = {combinado}");

                siguienteNivel.Add(combinado);
            }

            nivelActual = siguienteNivel;
            nivel++;
        }

        Console.WriteLine($"\nMERKLE ROOT FINAL: {nivelActual[0]}");
    }
    static void CambiarTransaccion()
    {
        Console.WriteLine("\n--- Transacciones actuales ---");
        for (int i = 0; i < transacciones.Count; i++)
            Console.WriteLine($"  TX{i + 1}: {transacciones[i]}");

        Console.Write("\n¿Cuál quieres cambiar? (número 1 al 4): ");
        if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= transacciones.Count)
        {
            string raizAntes = CalcularRaiz(transacciones);

            Console.Write("Escribe el nuevo texto de esa transacción: ");
            transacciones[num - 1] = Console.ReadLine();

            string raizDespues = CalcularRaiz(transacciones);

            Console.WriteLine($"\nRaíz ANTES del cambio:    {raizAntes}");
            Console.WriteLine($"Raíz DESPUÉS del cambio:  {raizDespues}");
        }
        else
        {
            Console.WriteLine("Número inválido.");
        }
    }

    static string CalcularRaiz(List<string> txs)
    {
        List<string> nivelActual = new List<string>();
        foreach (var tx in txs)
            nivelActual.Add(Hash(tx));

        while (nivelActual.Count > 1)
        {
            List<string> siguienteNivel = new List<string>();
            for (int i = 0; i < nivelActual.Count; i += 2)
            {
                string izquierdo = nivelActual[i];
                string derecho = (i + 1 < nivelActual.Count) ? nivelActual[i + 1] : nivelActual[i];
                siguienteNivel.Add(Hash(izquierdo + derecho));
            }
            nivelActual = siguienteNivel;
        }

        return nivelActual[0];
    }
}