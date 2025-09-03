using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_POO_coleccion_2
{
    internal class Bateria
    {
        public int Mah { get; set; }

        public string Marca { get; set; }


        public void MostrarDatos()
        {
            Console.WriteLine($"MARCA {this.Marca} - MAH {this.Mah}");
        }

    }
}
