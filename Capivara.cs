using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    class Capivara : Animal
    {
        public Capivara()
        {
            Especie = "Capivara";
        }

        public override void EmitirSom()
        {
            Console.WriteLine("rosnaa");
        }
    }
}
