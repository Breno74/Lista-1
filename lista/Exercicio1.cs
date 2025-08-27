using System;

class Exercicio1
{
    public static int SomaVetor(int[] vetor)
    {
        int soma = 0;
        foreach (int valor in vetor)
        {
            soma += valor;
        }
        return soma;
    }

    static void Main()
    {
        Console.Write("Digite o tamanho do vetor: ");
        int n = int.Parse(Console.ReadLine());
        int[] meuArray = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Digite o numero{i + 1}: ");
            meuArray[i] = int.Parse(Console.ReadLine());
        }

        int soma = SomaVetor(meuArray);
        Console.WriteLine($"A soma dos numeros e: {soma}");
    }
}
