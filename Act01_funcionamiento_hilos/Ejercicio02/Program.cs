using System;
using System.Threading;

class Numeros
{
    private readonly int inicio;
    public Thread miHilo;

    public Numeros(string nombre, int inicio)
    {
        this.inicio = inicio;
        miHilo = new Thread(Run)
        {
            Name = nombre
        };
    }

    public void Run()
    {
        for (int i = inicio; i <= 100; i += 2)
        {
            Console.WriteLine($"{miHilo.Name}: {i}");
        }
    }
}

class Ej2
{
    static void Main()
    {
        Numeros pares = new Numeros("pares", 0);
        Numeros impares = new Numeros("impares", 1);

        pares.miHilo.Start();
        impares.miHilo.Start();

        pares.miHilo.Join();
        impares.miHilo.Join();

        Console.WriteLine("Fin");
    }
}