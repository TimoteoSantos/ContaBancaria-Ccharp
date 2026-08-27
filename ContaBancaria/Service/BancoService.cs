using System;
using System.Collections.Generic;
using System.Text;
using ContaBancaria.Model;

namespace ContaBancaria.Service
{
    internal class BancoService
    {
        private Banco banco;

        public BancoService(Banco banco)
        {
            this.banco = banco;
        }

        public void adicionarConta(Conta conta)
        {
            banco.adicionarConta(conta);
        }

        public Conta buscarConta(string numeroConta)
        {
            return banco.buscarContaBanco(numeroConta);
        }

        public void listarContas()
        {
            banco.listaContas();
        }
    }
}
