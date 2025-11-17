using System;
using System.Collections.Generic;
using System.Linq;

namespace ArbolesYGrafosInnova.Algoritmos
{
    public static class Dijkstra
    {
        public static List<string> CalcularRuta(
            Dictionary<string, List<(string destino, int peso)>> grafo,
            string inicio, string fin)
        {
            if (!grafo.ContainsKey(inicio) || !grafo.ContainsKey(fin))
                return new List<string>(); 

            var dist = new Dictionary<string, int>();
            var prev = new Dictionary<string, string>();
            var nodos = new List<string>();

            foreach (var v in grafo.Keys)
            {
                dist[v] = int.MaxValue;
                prev[v] = null;
                nodos.Add(v);
            }

            dist[inicio] = 0;

            while (nodos.Count > 0)
            {
                
                var u = nodos.OrderBy(x => dist[x]).First();
                nodos.Remove(u);

                if (dist[u] == int.MaxValue)
                    break; 

                if (u == fin)
                    break;

                foreach (var (dest, peso) in grafo[u])
                {
                    int alt = dist[u] + peso;
                    if (alt < dist[dest])
                    {
                        dist[dest] = alt;
                        prev[dest] = u;
                    }
                }
            }

            if (dist[fin] == int.MaxValue)
                return new List<string>(); 

           
            var ruta = new List<string>();
            string temp = fin;
            while (temp != null)
            {
                ruta.Add(temp);
                temp = prev[temp];
            }
            ruta.Reverse();
            return ruta;
        }
    }
}