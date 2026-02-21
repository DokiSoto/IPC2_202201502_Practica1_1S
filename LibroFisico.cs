using System;
using System.Collections.Generic;
using System.Text;

namespace IPC2Practica1
{
    public class LibroFisico : MAterialBiblioteca
    {
        private int numEjemplar;
        public LibroFisico(string titulo, string autor, int numEjemplar ) : base(titulo, autor)
        {
            this.numEjemplar = numEjemplar; 
        }

        public override void Mostrarinformacion()
        {
            base.Mostrarinformacion();
            Console.WriteLine("Numero de ejemplar: " + numEjemplar);
            Console.WriteLine("TIENE UN PLAOZ MAXIMO DE 7 DIAS DE PRESTAMO");


        }
    }

    

}
