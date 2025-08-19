using HotelDesafio.models;
using System.Text;

Pessoa p1 = new Pessoa("Kauã", "Rodrigues");
Pessoa p2 = new Pessoa("Lara", "Valitutti");

List<Pessoa> hospedes = new List<Pessoa>(){p1, p2};

Suite suite1 = new Suite("Lovezin", 2, 30M);

Reserva reserva = new Reserva(diasReservados: 10);
reserva.CadastrarSuite(suite1);
reserva.CadastrarHospedes(hospedes);

Console.WriteLine($"Hospedes: {reserva.ObterQuantidadeHospedes()}");
Console.WriteLine($"Valor: {reserva.CalcularValorDiaria()}");