using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    public class Personagem
    {
        public string? Nome { get; set; }
        public string? Categoria { get; set; }

        public int nivel { get; set; }
        public int Forca { get; set; }
        public int Agilidade { get; set; }
        public int Inteligencia { get; set; }
        public int Vida { get; set; }

        public class Animal
        {
            public virtual void EmitirSom()
            {
                Console.WriteLine("Som genérico de animal");
            }
        }

        public class Gato : Animal
        {
            public override void EmitirSom()
            {
                Console.WriteLine("Miau");
            }
        }

    }
}

