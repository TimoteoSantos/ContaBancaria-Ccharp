using System;
using System.Collections.Generic;
using System.Text;
using ContaBancaria.Model;

namespace ContaBancaria.Service
{
    internal class ContaService
    {
       public void depositar(Conta conta, double valor)
        {
            conta.depositar(valor);
        }

        public Boolean sacar(Conta conta, double valor)
        {
            return conta.sacar(valor);
        }

       public Boolean transferir(Double valor, Conta contaOrigem, Conta contaDestino)
        {
           Boolean sacado =  contaOrigem.sacar(valor);

            if (sacado)
            {
                contaDestino.depositar(valor);
                return true;

            }else
            {
                return false;
            }
        }

    }
}
