using System;
using System.Collections.Generic;
using System.Text;
using ContaBancaria.Model;

namespace ContaBancaria.Model
{
    internal class Banco
    {
        public List<Conta> contas = new List<Conta>();

        public void adicionarConta(Conta conta)
        {
          contas.Add(conta);
        }

        public Conta buscarContaBanco(string numeroConta)
        {
            return contas.Find(c => c.getNumeroConta() == numeroConta);
        }

        public void listaContas()
        {

            foreach (Conta conta in contas)
            {
                Console.WriteLine(conta.titular.nome);
            }

        }

    }
}