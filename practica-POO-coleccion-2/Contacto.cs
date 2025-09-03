using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_POO_coleccion_2
{
    internal class Contacto
    {
        public int NumeroContacto { get; set; }

        public string NombreContacto { get; set; }


        public Contacto(int numero, string nombre)
        {
            this.NumeroContacto = numero;
            this.NombreContacto = nombre;
        }


        public void MostrarDatos()
        {
            Console.WriteLine("DATOS DEL CONTACTO : ");
            Console.WriteLine($"NUMERO : {this.NumeroContacto} - NOMBRE {this.NombreContacto}");
        }



    }
}
