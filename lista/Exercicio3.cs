using System;

class Exercicio3
{
    public static double MenorElemento(double[] vetor)
    {
        double menor = vetor[0];
        foreach (double valor in vetor)
        {
            if (valor < menor)
                menor = valor;
        }
        return menor;
    }

    static void Main()
    {
        Console.Write("Digite o tamanho do vetor: ");
        string? entrada = Console.ReadLine();
        int n = (entrada != null) ? int.Parse(entrada) : 0;
        double[] vetor = new double[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Digite o numero {i + 1}: ");
            string? valorEntrada = Console.ReadLine();
            vetor[i] = (valorEntrada != null) ? double.Parse(valorEntrada) : 0.0;
        }

        Console.WriteLine("Vetor informado:");
        for (int i = 0; i < n; i++)
        {
            Console.Write(vetor[i] + " ");
        }
        Console.WriteLine();

        double menor = MenorElemento(vetor);
        Console.WriteLine($"O menor numero do vetor e: {menor}");
    }
}
