using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using HotelDesafio.models;

namespace HotelDesafio.models
{
    public class Reserva
    {
        public Reserva()
        {
            Hospedes = new List<Pessoa>();
        }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public List<Pessoa> Hospedes { get; set; }
        public int DiasReservados { get; set; }
        public Suite Suite { get; set; }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            try
            {
                if (Suite.Capacidade >= hospedes.Count())
                {
                    Hospedes = hospedes;
                    Console.WriteLine("Os hóspedes foram cadastrados com sucesso!");
                }
                else
                {
                    throw new InvalidOperationException("A capacidade da suite não consegue receber essa quantidade de hóspedes");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erro: {ex}");
            }
        }


        public void CadastrarSuite(Suite suite)
        {
            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            foreach (Pessoa hospede in Hospedes)
            {
                Console.WriteLine($"{hospede.NomeCompleto}");
            }
            return Hospedes.Count();
        }

        public decimal CalcularValorDiaria()
        {
            decimal valorTotal = 0M;
            valorTotal = DiasReservados * Suite.PrecoDiaria;

            if (DiasReservados >= 10)
            {
                valorTotal *= 0.9M;
            }

            return valorTotal;
        }


    }
}