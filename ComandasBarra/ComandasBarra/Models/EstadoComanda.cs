using System;
using System.Collections.Generic;
using System.Text;

namespace ComandasBarra.Models
{
    // LO QUE GUARDAMOS EN EL ARCHIVO
    public class EstadoComanda
    {
        public int Comensales { get; set; } = 1;
        // NOMBRE y UNIDADES
        public Dictionary<string, int> Cantidades { get; set; } = new Dictionary<string, int>();
    }
}
