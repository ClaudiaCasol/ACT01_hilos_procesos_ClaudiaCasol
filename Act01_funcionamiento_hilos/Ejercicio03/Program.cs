using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;

    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    class Ej3
    {
        static void Main()
        {
            int[] datos = new int[1000];

            for (int i = 0; i < 1000; i++)
            {
                datos[i] = i + 1;
            }

            Sumador s1 = new Sumador(datos, 0, 125);
            Sumador s2 = new Sumador(datos, 125, 250);
            Sumador s3 = new Sumador(datos, 250, 375);
            Sumador s4 = new Sumador(datos, 375, 500);
            Sumador s5 = new Sumador(datos, 500, 625);
            Sumador s6 = new Sumador(datos, 625, 750);
            Sumador s7 = new Sumador(datos, 750, 875);
            Sumador s8 = new Sumador(datos, 875, 1000);

            Thread t1 = new Thread(s1.Run);
            Thread t2 = new Thread(s2.Run);
            Thread t3 = new Thread(s3.Run);
            Thread t4 = new Thread(s4.Run);
            Thread t5 = new Thread(s5.Run);
            Thread t6 = new Thread(s6.Run);
            Thread t7 = new Thread(s7.Run);
            Thread t8 = new Thread(s8.Run);

            t1.Start();
            t2.Start();
            t3.Start();
            t4.Start();
            t5.Start();
            t6.Start();
            t7.Start();
            t8.Start();

            t1.Join();
            t2.Join();
            t3.Join();
            t4.Join();
            t5.Join();
            t6.Join();
            t7.Join();
            t8.Join();

            long total = s1.Resultado + s2.Resultado + s3.Resultado + s4.Resultado + s5.Resultado + s6.Resultado + s7.Resultado + s8.Resultado;

            Console.WriteLine($"Total: {total}");
        }
    }

    public void Run()
    {
        for (int i = ini; i < fin; i++)
        {
            Resultado += datos[i];
        }
    }
}