using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practica_POO_coleccion_2
{
    internal class SmartPhone
    {
        public short CantMpCamara { get; set; }

        private int _numeroChpis;

        //public int NroChips{
        //    get { return this._numeroChpis; } 
        //    set 
        //    { 
        //        if(value <= 2 && value >= 0) 
        //            this._numeroChpis = value;
        //        else
        //            this._numeroChpis = 0;
        //    } 
        //}

        public string Modelo { get; set; }

        private List<Chip> Chips;

        public string Wifi { get; set; }

        public Bateria Bateria { get; set; }

        private List<Contacto> Contactos; 

        public SmartPhone(string Modelo,short Mp,string wifi,Bateria bat)
        {
            this.Chips = new List<Chip>();
            this.Contactos = new List<Contacto>();
            this.CantMpCamara = Mp;
            this.Modelo = Modelo;
            this.Wifi = wifi;
            this.Bateria = bat;
            Console.WriteLine($"CREADO EL TELEFONO {this.Modelo}");
        }

        public void AgregarChip(Chip chip)
        {
            if (this.Chips.Count < 2)
            {
                this.Chips.Add(chip);
                Console.WriteLine($"AGREGADO EL CHIP {chip.NroTelefono} - {chip.Empresa}");
            }
            else
            {
                Console.WriteLine("NO SE PUEDEN AGREGAR MAS CHIPS");
            }
        
        }



        public void EliminarContacto(Contacto contacto)
        {
            this.Contactos.Remove(contacto);
            Console.WriteLine($"ELIMINADO EL CONTACTO {contacto.NombreContacto}");
        }

        public void ContactosGuardados()
        {
            Console.WriteLine($"CONTACTOS ALMACENADOS EN EL TELEFONO: {this.Modelo}");

            foreach(Contacto cont in this.Contactos)
            {
                Console.WriteLine($"NOMBRE {cont.NombreContacto} - TELEFONO : {cont.NumeroContacto}");
            }
        }
        
        public void AgregarContacto(Contacto contacto)
        {
            Console.WriteLine($"CONTACTO : {contacto.NombreContacto} AGREGADO... EN EL CELULAR : {this.Modelo}");
            this.Contactos.Add(contacto);
        }

        public void BuscarContacto(Contacto contacto)
        {
            if(this.Contactos.Contains(contacto) == false)
            {
                Console.WriteLine("NO SE ENCUENTRA EL CONTACTO AGREGADO...");
            }
            else
            {
                Console.WriteLine($"CONTACTO {contacto.NombreContacto}  ENCONTRADO...");
            }
            
        }

        public void MostrarDatos()
        {
            Console.WriteLine($"DATOS : MODELO {this.Modelo} - MP {this.CantMpCamara} WIFI {this.Wifi} - BATERIA {this.Bateria.Marca} - {this.Bateria.Mah} Mah");
            Console.WriteLine("DATOS DEL CHIP : ");
            foreach (Chip chip in this.Chips)
            {
                Console.WriteLine($"NUMERO : {chip.NroTelefono} - EMPRESA {chip.Empresa}");
            }
        }


    }
}
