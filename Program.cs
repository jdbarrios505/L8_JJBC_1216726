using System;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
	static void Main()
	{
		//Ejercicio 1			
		int[] listaNumeros = new int[20];
		string entrada;
		bool valid;
		int i = 0;

		while (i < 20)
		{
			int numeroTemporal;
			do
			{
				Console.Write("\n"+(i + 1) + ". Por favor, ingresa un número: ");
				entrada = Console.ReadLine();
				valid = int.TryParse(entrada, out numeroTemporal);
				if (!valid)
				{
					Console.WriteLine("Error: '" + entrada + "' no es un número válido.");
				}
			} while (!valid);

			listaNumeros[i] = numeroTemporal;
			i++;
		}
		Console.WriteLine("\n--------------------------------");
		int mayor = listaNumeros[0];
		int menor = listaNumeros[0];
		int suma = 0;
		for (int j = 0; j < listaNumeros.Length; j++)
		{
			int numActual = listaNumeros[j];
			suma += numActual;
			if (numActual > mayor)
			{
				mayor = numActual;
			}
			else if (numActual < menor)
			{
				menor = numActual;
			}
		}
		Console.ForegroundColor = ConsoleColor.Blue;
		double promedio = (double)suma / listaNumeros.Length;
		Console.WriteLine("El número mayor es: " + mayor);
		Console.WriteLine("El número menor es: " + menor);
		Console.WriteLine("El promedio es: " + promedio);
		Console.ForegroundColor = ConsoleColor.White;

		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine("\nPresione ENTER para continuar\n");
		Console.ReadLine();
		Console.Clear();
		Console.ForegroundColor = ConsoleColor.White;
		Console.WriteLine("\n=================================\n");

		//Ejercicio 2
		for (int h = 1; h <= 100; h++)
		{
			bool esSiete = h % 7 == 0;
			bool esPar = h % 2 == 0;
			if (esSiete && esPar)
			{
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine(h + " ParSiete");
			}
			else if (esSiete)
			{
				Console.ForegroundColor = ConsoleColor.Yellow;
				Console.WriteLine(h + " Siete");
			}
			else if (esPar) 
			{
				Console.ForegroundColor = ConsoleColor.Blue;
				Console.WriteLine(h + " Par");
			}
			else 
			{
				Console.WriteLine(h);
			}

			Console.ForegroundColor = ConsoleColor.White;
		}
	
		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine("\nPresione ENTER para continuar\n");
		Console.ReadLine();
		Console.Clear();
		Console.ForegroundColor = ConsoleColor.White;
		Console.WriteLine("\n=================================\n");

		//Ejercicio 3
		Random r = new Random();

		int clientesDescuentados = 0;
		double ventas = 0;
		for (int k = 1; k <= 10; k++)
		{
			double monto = r.Next(1, 900);
			Console.WriteLine("Cliente No."+ k);
			if (monto > 700)
			{
				double descuento = monto - monto * 0.12;
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine("Descuento del 12% aplicado");
				Console.WriteLine("Su total a pagar es de: Q" + descuento.ToString("F2") + "\n");
				clientesDescuentados++;
				ventas += descuento;
			}
			else if (monto > 300)
			{
				double descuento = monto - (monto * 0.05);
				Console.ForegroundColor = ConsoleColor.Blue;
				Console.WriteLine("Descuento del 5% aplicado");
				Console.WriteLine("Su total a pagar es de: Q" + descuento.ToString("F2") + "\n");
				clientesDescuentados++;
				ventas += descuento;
			}
			else 
			{
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("Sin descuentos aplicados");
				Console.WriteLine("Su total a pagar es de: Q" + monto + ".00\n");
				ventas += monto;
			}
			Console.ForegroundColor = ConsoleColor.White;
		}
		Console.WriteLine("\n=================================");
		Console.ForegroundColor = ConsoleColor.DarkCyan;
		Console.WriteLine("RESUMEN DEL DÍA");
		Console.WriteLine("Clientes que recibieron descuento: " + clientesDescuentados);
		Console.WriteLine("Total de ventas del día: Q" + ventas.ToString("F2"));

		Console.ForegroundColor = ConsoleColor.Green;
		Console.WriteLine("\nPresione ENTER para continuar\n");
		Console.ReadLine();
		Console.Clear();
		Console.ForegroundColor = ConsoleColor.White;

		//Ejercicio 4
		bool repetir = true;

		while (repetir)
		{

			string entry;
			bool valido = false;
			int temp = 0;

			while (!valido)
			{
				Console.WriteLine("Ingrese un numero entero");
				entry = Console.ReadLine();
				valido = int.TryParse(entry, out temp);
				Console.Clear();

				if (!valido)
				{
					Console.ForegroundColor = ConsoleColor.Red;
					Console.WriteLine("Numero invalido, intentelo denuevo");
					Console.ResetColor();

				}
			}
			Console.Clear();
			Console.ForegroundColor = ConsoleColor.DarkCyan;
			Console.WriteLine("\n=================================");
			Console.WriteLine("Seleccione una opción");
			Console.WriteLine("A. Mostrar los números desde el número ingresado hasta 1");
			Console.WriteLine("B. Mostrar los múltiplos de 3 hasta el número ingresado");
			Console.WriteLine("C. Mostrar los múltiplos de 5 hasta el número ingresado");
			Console.WriteLine("=================================");
			string opcion = Console.ReadLine();
			switch (opcion.ToUpper())
			{
				case "A":
					Console.Clear();
					Console.ForegroundColor = ConsoleColor.DarkCyan;
					Console.WriteLine("\n=== Números descendentes ===\n");
					for (int w = temp; w >= 1; w--)
					{
						Console.Write(w + " > ");
					}
					Console.Write("0");
					break;
				case "B":
					Console.Clear();
					Console.ForegroundColor = ConsoleColor.DarkCyan;
					Console.WriteLine("\n=== Múltiplos de 3 ===\n");
					for (int w = 1; w <= temp; w++)
					{
						if (w % 3 == 0)
						{
							Console.Write(w+" ");
						}
					}
					break;
				case "C":
					Console.Clear();
					Console.WriteLine("\n=== Múltiplos de 5 ===\n");
					for (int w = 1; w <= temp; w++)
					{
						if (w % 5 == 0)
						{
							Console.Write(w + " ");
						}
					}
					break;
				default:
					Console.Clear();
					Console.ForegroundColor = ConsoleColor.DarkRed;
					Console.WriteLine("\nOpción no válida.");
					Console.ResetColor();
					break;
			}
			Console.WriteLine("\n\nENTER\n");
			Console.ReadLine();
			Console.Clear();
			Console.ForegroundColor = ConsoleColor.Green;
			Console.WriteLine("\n=================================");
			Console.WriteLine("Ejercicio 4 finalizado");
			Console.WriteLine("\n[ENTER] - Continuar al ejercicio 5");
			Console.WriteLine("\n[CUALQUIERA] - Repetir ejercicio 4");
			Console.WriteLine("\n=================================");
			Console.ForegroundColor = ConsoleColor.White;
			ConsoleKeyInfo tecla = Console.ReadKey(true);
			switch (tecla.Key)
			{
				case ConsoleKey.Enter:
					repetir = false;
					break;
				default:
					Console.Clear();
					break;
			}
		}
		
		//Ejercicio 5
		int t;
		string str;
		bool v = false;

		while (!v)
		{
			Console.WriteLine("\nEscribe un numero entero");
			str = Console.ReadLine();
			v = int.TryParse(str, out t);

			if (!v)
			{
				Console.Clear();
				Console.ForegroundColor = ConsoleColor.Red;
				Console.WriteLine("\nNumero no valido, intentelo denuevo\n");
				Console.ResetColor();
			}
			else
			{
				Console.ForegroundColor = ConsoleColor.DarkCyan;
				for (int b = 1; b <= t; b++)
				{
					int espacios = t - b;
					for (int s = 1; s <= espacios; s++)
					{
						Console.Write(" ");
					}
					int asteriscos = 2 * b - 1;
					for (int c = 1; c <= asteriscos; c++)
					{
						Console.Write("*");
					}
					Console.WriteLine();
				}
				Console.ResetColor();
				Console.ForegroundColor = ConsoleColor.Green;
				Console.WriteLine("\nPresione ENTER para terminar\n");
				Console.ReadLine();
				Console.ForegroundColor = ConsoleColor.White;
			}

		}
	}
}