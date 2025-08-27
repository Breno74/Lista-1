using System;
using MinhaBiblioteca;

class Exercicio2
{
    static int contadorImpar(int[] vetor)
    {
        int contador = 0;
        for (int i = 0; i < vetor.length; i++)
        {
            if (vetor[i] % 2 != 0)
                contador++;
        }//fim for
        return contador;
    }
    static void Main()
    {

        Console.WriteLine("Tamanho do vetor:");
        n = int.Parse(Console.ReadLine());
        int[] vetor = new int[n];
        Biblioteca.mostrarVetor(vetor);
        int qtdImpar = contadorImpar(vetor);
        Console.WriteLine("Quantidade de impares:" + qtdImpar);
        Console.ReadKey();
    }
}