using System;
using System.Collections.Generic;
using System.Linq;

namespace Cifrado
{
    class Program
    {
        
        private static readonly Dictionary<char, char> cifradoMap = new Dictionary<char, char>
        {
            {'a', '@'}, {'b', '#'}, {'c', '!'}, {'d', '$'}, {'e', '%'},
            {'f', '^'}, {'g', '&'}, {'h', '*'}, {'i', '('}, {'j', ')'},
            {'k', '-'}, {'l', '+'}, {'m', '='}, {'n', '~'}, {'o', '`'},
            {'p', '|'}, {'q', '['}, {'r', ']'}, {'s', '{'}, {'t', '}'},
            {'u', ';'}, {'v', ':'}, {'w', '<'}, {'x', '>'}, {'y', ','},
            {'z', '.'}
        };

       
        private static string ultimoCifrado = null;

        
        static string Cifrar(string texto)
        {
            char[] resultado = texto.ToCharArray();
            for (int i = 0; i < texto.Length; i++)
            {
                char c = char.ToLower(texto[i]);
                if (cifradoMap.ContainsKey(c))
                {
                    resultado[i] = cifradoMap[c];
                }
            }
            return new string(resultado);
        }

        static string Descifrar(string texto)
        {
            char[] resultado = texto.ToCharArray();
            for (int i = 0; i < texto.Length; i++)
            {
                char c = texto[i];
                var kvp = cifradoMap.FirstOrDefault(x => x.Value == c);
                if (kvp.Key != '\0') // Si se encontró el símbolo
                {
                    resultado[i] = char.IsUpper(texto[i]) && char.IsLetter(texto[i]) ? char.ToUpper(kvp.Key) : kvp.Key;
                }
            }
            return new string(resultado);
        }

        static void Main()
        {
            while (true)
            {
                Console.Clear(); 
                Console.WriteLine("=== Menú de Cifrado ===");
                Console.WriteLine("1. Cifrar");
                Console.WriteLine("2. Descifrar");
                Console.WriteLine("3. Salir");
                Console.Write("\nSeleccione una opción (1-3): ");

                string opcion = Console.ReadLine();

                if (opcion == "3")
                {
                    Console.WriteLine("\n¡Gracias por usar el programa! Presione una tecla para salir...");
                    Console.ReadKey();
                    break;
                }

                if (opcion != "1" && opcion != "2")
                {
                    Console.WriteLine("\nError: Opción no válida. Por favor, seleccione 1, 2 o 3.");
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                    continue;
                }

                if (opcion == "1")
                {
                    Console.Write("\nIngrese una palabra o frase: ");
                    string texto = Console.ReadLine();

                    if (string.IsNullOrEmpty(texto))
                    {
                        Console.WriteLine("\nError: No se ingresó ninguna palabra o frase.");
                        Console.WriteLine("\nPresione una tecla para continuar...");
                        Console.ReadKey();
                        continue;
                    }

                    ultimoCifrado = Cifrar(texto); 
                    Console.WriteLine("\nTexto cifrado: " + ultimoCifrado);
                }
                else // opcion == "2"
                {
                    if (ultimoCifrado != null)
                    {
                        Console.WriteLine("\nÚltimo mensaje cifrado: " + ultimoCifrado);
                        Console.Write("\n¿Desea descifrar el último mensaje cifrado? (s/n): ");
                        string respuesta = Console.ReadLine().ToLower();

                        if (respuesta == "s")
                        {
                            string descifrada = Descifrar(ultimoCifrado);
                            Console.WriteLine("\nTexto descifrado: " + descifrada);
                        }
                        else
                        {
                            Console.Write("\nIngrese un texto cifrado: ");
                            string texto = Console.ReadLine();

                            if (string.IsNullOrEmpty(texto))
                            {
                                Console.WriteLine("\nError: No se ingresó ningún texto cifrado.");
                                Console.WriteLine("\nPresione una tecla para continuar...");
                                Console.ReadKey();
                                continue;
                            }

                            string descifrada = Descifrar(texto);
                            Console.WriteLine("\nTexto descifrado: " + descifrada);
                        }
                    }
                    else
                    {
                        Console.WriteLine("\nNo hay un mensaje cifrado previo. Ingrese un texto cifrado.");
                        Console.Write("\nIngrese un texto cifrado: ");
                        string texto = Console.ReadLine();

                        if (string.IsNullOrEmpty(texto))
                        {
                            Console.WriteLine("\nError: No se ingresó ningún texto cifrado.");
                            Console.WriteLine("\nPresione una tecla para continuar...");
                            Console.ReadKey();
                            continue;
                        }

                        string descifrada = Descifrar(texto);
                        Console.WriteLine("\nTexto descifrado: " + descifrada);
                    }
                }

                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey();
            }
        }
    }
}