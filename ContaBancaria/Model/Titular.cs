using System;
using System.Collections.Generic;
using System.Text;

namespace ContaBancaria.Model
{
    internal class Titular
    {
        public string nome { get; set; }
        
        public Titular(string nome)
        {
            this.nome = nome;
        }
    }
}
