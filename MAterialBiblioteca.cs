using System;
using System.Collections.Generic;
using System.Text;

namespace IPC2Practica1
{
    public abstract class MAterialBiblioteca
    {
        private string titulo;
        private string autor;
        private string codigo;
        private bool prestado;

        public string Titulo => titulo;
        public string Autor => autor;
        public string Codigo => codigo;
        public bool Prestado => prestado;

        public MAterialBiblioteca(string titulo, string autor)
        {
            this.titulo = titulo;
            this.autor = autor;
            this.codigo = CodigoGenerado();
            this.prestado = false;
        }

        private string CodigoGenerado() {
            
            return Guid.NewGuid().ToString().Substring(0, 8);
        }

        public void prestar()
        {
            if (!prestado)
            {
                prestado = true;
                Console.WriteLine("Libroo prestado correctamentee");
            }
            else
            {
                Console.WriteLine("El libro ya fue prestado");
            }
        }

        public void devolver()
        {
            if (prestado)
            {
                prestado = false;
                Console.WriteLine("Libro devuelto");
            }
            else
            {
                Console.WriteLine("el libro ya estaba disponible");
            }
        }


        public virtual void Mostrarinformacion(){
            Console.WriteLine("Titulo: " + titulo);
            Console.WriteLine("Autor: " +autor);
            Console.WriteLine("Codigo:" +codigo);
            Console.WriteLine("Estado:" + (prestado ? "prestado" : "devuelto"));

        }


    }
}
