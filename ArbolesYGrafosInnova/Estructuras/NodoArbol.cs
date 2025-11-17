using System.Collections.Generic;

namespace ArbolesYGrafosInnova.Estructuras
{
    public class NodoArbol
    {
        public string Nombre { get; set; }
        public List<NodoArbol> Hijos { get; set; }

        public NodoArbol(string nombre)
        {
            Nombre = nombre;
            Hijos = new List<NodoArbol>();
        }
    }
}

