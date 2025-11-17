using System;
using System.Collections.Generic;
using System.Linq;

namespace ArbolesYGrafosInnova.Estructuras
{
    public class Grafo
    {
        private Dictionary<string, List<(string destino, int peso)>> ady;

        public Grafo()
        {
            ady = new Dictionary<string, List<(string, int)>>();
        }

        public void AgregarVertice(string v)
        {
            if (string.IsNullOrWhiteSpace(v)) return;
            if (!ady.ContainsKey(v))
                ady[v] = new List<(string, int)>();
        }

        public void AgregarArista(string a, string b, int peso)
        {
            if (string.IsNullOrWhiteSpace(a) || string.IsNullOrWhiteSpace(b)) return;
            AgregarVertice(a);
            AgregarVertice(b);

            
            if (!ady[a].Any(x => x.destino == b && x.peso == peso))
                ady[a].Add((b, peso));

            if (!ady[b].Any(x => x.destino == a && x.peso == peso))
                ady[b].Add((a, peso));
        }

        public void MostrarAdyacencias()
        {
            Console.WriteLine("Adyacencias:");
            if (ady.Count == 0)
            {
                Console.WriteLine("[Grafo vacío]");
                return;
            }

            foreach (var v in ady.OrderBy(x => x.Key))
            {
                Console.Write(v.Key + " -> ");
                foreach (var (dest, peso) in v.Value)
                    Console.Write($"({dest}, {peso}) ");
                Console.WriteLine();
            }
        }

        public Dictionary<string, List<(string destino, int peso)>> ObtenerAdyacencias()
        {
            return ady;
        }

        public bool ExisteVertice(string v)
        {
            return ady.ContainsKey(v);
        }

        public List<string> ListarVertices()
        {
            return ady.Keys.OrderBy(k => k).ToList();
        }

       
        public bool EstanConectados(string a, string b)
        {
            if (!ExisteVertice(a) || !ExisteVertice(b)) return false;

            var visit = new HashSet<string>();
            var q = new Queue<string>();
            q.Enqueue(a);
            visit.Add(a);

            while (q.Count > 0)
            {
                var u = q.Dequeue();
                if (u == b) return true;

                foreach (var (v, _) in ady[u])
                {
                    if (!visit.Contains(v))
                    {
                        visit.Add(v);
                        q.Enqueue(v);
                    }
                }
            }
            return false;
        }

       
        public int ObtenerPesoEntre(string a, string b)
        {
            if (!ExisteVertice(a)) return -1;
            var lista = ady[a];
            var item = lista.FirstOrDefault(x => x.destino == b);
            return item.Equals(default((string, int))) ? -1 : item.peso;
        }
    }
}