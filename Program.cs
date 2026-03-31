using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

class Grafo
{
    public List<int>[] Adyacencia;
    public int Vertices;
    public bool Dirigido;

    public Grafo(int v, bool dirigido)
    {
        Vertices = v;
        Dirigido = dirigido;
        Adyacencia = new List<int>[v];
        for (int i = 0; i < v; i++)
            Adyacencia[i] = new List<int>();
    }

    public void AgregarArista(int u, int v)
    {
        Adyacencia[u].Add(v);
        if (!Dirigido)
            Adyacencia[v].Add(u);
    }

    public void Visualizar()
    {
        Console.WriteLine("Vértices: [" + string.Join(",", Enumerable.Range(0, Vertices)) + "]");
        for (int i = 0; i < Vertices; i++)
        {
            Console.WriteLine($"Vecinos de {i}: [{string.Join(",", Adyacencia[i])}]");
        }
    }

    public List<int> BFS(int inicio, int fin)
    {
        var visitados = new bool[Vertices];
        var padre = new int[Vertices];
        var cola = new Queue<int>();
        cola.Enqueue(inicio);
        visitados[inicio] = true;
        padre[inicio] = -1;

        while (cola.Count > 0)
        {
            int u = cola.Dequeue();
            if (u == fin) break;
            foreach (int v in Adyacencia[u])
            {
                if (!visitados[v])
                {
                    visitados[v] = true;
                    padre[v] = u;
                    cola.Enqueue(v);
                }
            }
        }

        var ruta = new List<int>();
        if (visitados[fin])
        {
            for (int at = fin; at != -1; at = padre[at])
                ruta.Add(at);
            ruta.Reverse();
        }
        return ruta;
    }
}

class Program
{
    static Grafo LeerGrafo(string[] lineas, ref int idx, bool dirigido)
    {
        int v = int.Parse(lineas[idx++]);
        var grafo = new Grafo(v, dirigido);
        while (idx < lineas.Length && !lineas[idx].StartsWith("G"))
        {
            var partes = lineas[idx].Split(dirigido ? "->" : " ");
            if (partes.Length == 2)
                grafo.AgregarArista(int.Parse(partes[0]), int.Parse(partes[1]));
            idx++;
        }
        return grafo;
    }

    static void Main()
    {
        string[] lineas = File.ReadAllLines("datos_grafos.txt");
        int idx = 0;

        // Grafo 1
        if (idx < lineas.Length && lineas[idx].StartsWith("G1"))
        {
            idx++;
            var g1 = LeerGrafo(lineas, ref idx, false);
            Console.WriteLine("=== Grafo 1 (Red Social) ===");
            Stopwatch sw = Stopwatch.StartNew();
            g1.Visualizar();
            var ruta1 = g1.BFS(0, 4);
            sw.Stop();
            Console.WriteLine($"Ruta 0->4: [{string.Join(" -> ", ruta1)}] (tiempo: {sw.ElapsedMilliseconds} ms)");
        }

        // Grafo 2
        if (idx < lineas.Length && lineas[idx].StartsWith("G2"))
        {
            idx++;
            var g2 = LeerGrafo(lineas, ref idx, true);
            Console.WriteLine("\n=== Grafo 2 (Vuelos) ===");
            Stopwatch sw = Stopwatch.StartNew();
            g2.Visualizar();
            var ruta2 = g2.BFS(0, 5);
            sw.Stop();
            Console.WriteLine($"Ruta 0->5: [{string.Join(" -> ", ruta2)}] (tiempo: {sw.ElapsedMilliseconds} ms)");
        }
    }
}