using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HotelDesafio.models
{
    public class Suite

    {
        public Suite()
        {
            
        }

        public Suite(string tipoSuite, int capacidade, decimal precoDiaria)
        {
            TipoSuite = tipoSuite;
            Capacidade = capacidade;
            PrecoDiaria = precoDiaria;
        }

        public string TipoSuite { get; set; }
        public int Capacidade { get; set; }
        public decimal PrecoDiaria { get; set; }
    }
}