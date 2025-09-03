using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_POO_coleccion_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Chip chip1 = new Chip();
            chip1.NroTelefono = 223333444;
            chip1.Empresa = Empresa.Claro;
            Chip chip2 = new Chip();
            chip2.NroTelefono = 3344555;
            chip2.Empresa = Empresa.Personal;

            Contacto contacto1 = new Contacto(chip1.NroTelefono,"JUANI");
            contacto1.MostrarDatos();
            Contacto contacto2 = new Contacto(2233334, "PEPE");

            Bateria bateria1 = new Bateria();
            bateria1.Mah = 1122;
            bateria1.Marca = "SAMSUNG";

            SmartPhone celu1 = new SmartPhone("S22",15,"WIFI-UTN",bateria1);
            celu1.AgregarContacto(contacto1);
            celu1.BuscarContacto(contacto1);
            celu1.BuscarContacto(contacto2);
            celu1.AgregarContacto(contacto2);
            celu1.EliminarContacto(contacto1);

            celu1.ContactosGuardados();
            celu1.MostrarDatos();

            celu1.AgregarChip(chip1);
            celu1.AgregarChip(chip2);
            celu1.AgregarChip(chip2);
            celu1.MostrarDatos();



        }
    }
}
