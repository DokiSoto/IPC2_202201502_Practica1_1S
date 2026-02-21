using System;
using System.Collections.Generic;
using System.Text;

namespace IPC2Practica1
{
    public class LibroDigital : MAterialBiblioteca
    {
        private double pesomb;
        public LibroDigital(string titulo, string autor, double pesomb) : base(titulo, autor)
        {
            this.pesomb = pesomb;   
        }

        public override void Mostrarinformacion()
        {
            base.Mostrarinformacion();
            Console.WriteLine("El libro pesa;" + pesomb + "MB");
            Console.WriteLine("TIENE UN MAXIMO DE 3 DIAS DE PRESTAMO");
        }



        
        
    }
}
