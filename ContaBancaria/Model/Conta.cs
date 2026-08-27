using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace ContaBancaria.Model
{
    internal class Conta
    {
        public Titular titular;
        private string numeroConta;
        private double saldo;

        public double getSaldo()
        {
            return saldo;
        }

        public string getNumeroConta()
        {
            return numeroConta;
        }

        public Conta(Titular titular, string numeroConta, double saldo)
        {
            this.titular = titular;
            this.numeroConta = numeroConta;
            this.saldo = saldo;
        }

        public void depositar(double valor)
        {
            saldo += valor;
        }

        public Boolean sacar(double valor)
        {
            if (verificarSaldo(valor))
            {
                saldo -= valor;
                return true;
            }

            return false;
        }

        private Boolean verificarSaldo(Double valor)
        {
            return saldo >= valor;
        }
    }
}

