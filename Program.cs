using System;
using System.Collections.Generic;

namespace CryptoCore
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Mensaje> mensajes = new List<Mensaje>();

            mensajes.Add(new CifradoInvertido("Dragon Rojo"));

            mensajes.Add(new CifradoDesplazamiento(
                "Dragon Rojo",
                3));

            Console.WriteLine("Sistema CryptoCore");
            Console.WriteLine("");

            foreach (Mensaje mensaje in mensajes)
            {
                Console.WriteLine($"Original: {mensaje.TextoOriginal}");
                Console.WriteLine($"Cifrado: {mensaje.Cifrar()}");
                Console.WriteLine();
            }

            Console.WriteLine("");
            Console.WriteLine("Fin del procesamiento");

            Console.ReadKey();
        }
    }
}