using System;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese el tamaño del arreglo: ");
        int tamaño = int.Parse(Console.ReadLine());

        int[] arreglo = arregloAleatorio(tamaño);

        Console.WriteLine("Arreglo generado:");
        mostrarArreglo(arreglo);
    }

    static int[] arregloAleatorio(int tamaño)
    {
        int[] numeros = new int[tamaño];
        Random aleatorio = new Random();

        for (int i = 0; i < tamaño; i++)
        {
            numeros[i] = aleatorio.Next(1, 101);
        }

        return numeros;
    }

    static void mostrarArreglo(int[] arreglo)
    {
        for (int i = 0; i < arreglo.Length; i++)
        {
            Console.Write(arreglo[i] + " ");
        }
        Console.WriteLine();
    }
}