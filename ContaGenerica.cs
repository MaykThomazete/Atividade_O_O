using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    public class ContaGenerica
    {
        public string? Banco { get; set; }
        public int Agencia { get; set; }
        public int Conta { get; set; }
        public int Saldo { get; set; }

        public int Sacar(int valor)
        {
            if (valor > Saldo)
            {
                Console.WriteLine("Saldo insuficiente");
                return Saldo;
            }
            else
            {
                Saldo -= valor;
                return Saldo;
            }
        }
        public int Depositar(int valor)
        {
            if (valor < 0)
            {
                Saldo += valor;
            }
            return Saldo;


        }
    }
}
