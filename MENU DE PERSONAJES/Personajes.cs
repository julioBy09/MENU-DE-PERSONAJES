using System;
using System.Collections.Generic;
using System.Text;

namespace MENU_DE_PERSONAJES
{
    public class Personajes
    {
        public string Nombre;
        public string Descripcion;
        public string Arma;
        public int Edad;
        public string Tipo;

        public Personajes(string nombre, string descripcion, string arma, int edad, string tipo)
        {
            Nombre = nombre;
            Descripcion = descripcion;
            Arma = arma;
            Edad = edad;
            Tipo = tipo;
        }

        public void Info()
        {
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Descripcion: {Descripcion}");
            Console.WriteLine($"Arma: {Arma}");
            Console.WriteLine($"Edad: {Edad}");
            Console.WriteLine($"Tipo: {Tipo}");
        }
    }   
    

    
   
}
