using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    public class Livro
    {
        public required string Titulo { get; set; }
        public required string Autor { get; set; }
        public required string Editora { get; set; }
        public int AnoLancamento { get; set; }
    }

    public class Aluno
    {
        public int RM { get; set; }
        public required string Nome { get; set; }
        public DateTime Nascimento { get; set; }
        public string? Email { get; set; }
    }


    public class Produto
    {
        public int Codigo { get; set; }
        public required string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }

        public decimal ValorEstoque()
        {
            return Preco * Estoque;
        }
    }


}









