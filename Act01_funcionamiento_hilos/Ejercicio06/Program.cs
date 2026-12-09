using System;
using System.Threading;

class Cuenta
{
    private int saldo;
    private readonly object cerrojo = new object();

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo { get { return saldo; } }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"Ingreso: {cantidad}. Saldo: {saldo}");

            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            while (saldo < cantidad)
            {
                Console.WriteLine("Saldo insuficiente.");
                Monitor.Wait(cerrojo);
            }

            saldo -= cantidad;
            Console.WriteLine($"Retirada: {cantidad}. Saldo: {saldo}");
        }
    }
}

class Ej6
{
    static void Main()
    {
        Cuenta c = new Cuenta(0);

        Thread ret = new Thread(() => c.Retirar(50));

        Thread ing = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(100);
                c.Ingresar(10);
            }
        });

        ret.Start();
        ing.Start();

        ret.Join();
        ing.Join();

        Console.WriteLine($"Saldo final: {c.Saldo}");
    }
}