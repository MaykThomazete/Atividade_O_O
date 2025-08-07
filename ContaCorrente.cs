using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Atividade_O_O
{
    public class ContaCorrente
    {
        public string? Numero { get; set; }
        public string? Agencia { get; set; }
        public decimal Saldo { get; private set; }
        public ContaCorrente(string numero, string agencia)
        {
            Numero = numero;
            Agencia = agencia;
            Saldo = 0.0m;
        }
        public void Depositar(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("O valor do depósito deve ser positivo.");
            }
            Saldo += valor;
        }
        public void Sacar(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("O valor do saque deve ser positivo.");
            }
            if (valor > Saldo)
            {
                throw new InvalidOperationException("Saldo insuficiente para saque.");
            }
            Saldo -= valor;
        }
    }
}


