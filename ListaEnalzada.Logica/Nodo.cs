using System;
using System.Collections.Generic;
using System.Text;

namespace ListaEnalzada.Logica
{
    public  class Nodo
    {
        public int Dato { get; set; }
        public Nodo Siguiente { get; set; }
        public Nodo(int dato, Nodo siguiente =null )
        {
            this.Dato = dato;
            this.Siguiente = siguiente;
        }
    }
}
