using ArbolesYGrafosInnova.Estructuras;
using ArbolesYGrafosInnova.Estructuras;
using System;
using System.Collections.Generic;

namespace ArbolesYGrafosInnova.Estructuras
{
    public class ArbolGeneral
    {
        public NodoArbol Raiz { get; set; }

        public ArbolGeneral(string raiz)
        {
            Raiz = new NodoArbol(raiz);
        }

        public NodoArbol Buscar(NodoArbol actual, string nombre)
        {
            if (actual.Nombre == nombre)
                return actual;

            foreach (var hijo in actual.Hijos)
            {
                var encontrado = Buscar(hijo, nombre);
                if (encontrado != null)
                    return encontrado;
            }

            return null;
        }

        public void Insertar(string padre, string hijo)
        {
            var nodoPadre = Buscar(Raiz, padre);
            if (nodoPadre != null)
                nodoPadre.Hijos.Add(new NodoArbol(hijo));
        }

        public void Recorrer(NodoArbol nodo)
        {
            Console.WriteLine(nodo.Nombre);

            foreach (var hijo in nodo.Hijos)
                Recorrer(hijo);
        }

        public int Contar(NodoArbol nodo)
        {
            int total = 1;
            foreach (var hijo in nodo.Hijos)
                total += Contar(hijo);

            return total;
        }

        public int Nivel(NodoArbol nodo, string nombre, int nivel)
        {
            if (nodo.Nombre == nombre)
                return nivel;

            foreach (var hijo in nodo.Hijos)
            {
                int result = Nivel(hijo, nombre, nivel + 1);
                if (result != -1)
                    return result;
            }

            return -1;
        }
    }
}
