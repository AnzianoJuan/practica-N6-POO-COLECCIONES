using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_POO_coleccion_2
{
    internal class Chip
    {
        public Empresa Empresa { get; set; }

        public int NroTelefono { get; set; }

        public void MostrarDatos()
        {
            Console.WriteLine($"EMPRESA : {this.Empresa} - NRO {this.NroTelefono}");
        }


    }

    enum Empresa
    {
        Claro,
        Personal,
        Movistar
    }

}
