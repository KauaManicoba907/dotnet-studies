# 🏨 HotelDesafio

Este projeto foi desenvolvido em **.NET (C#)** com o objetivo de
praticar conceitos fundamentais de **Programação Orientada a Objetos
(POO)**, manipulação de **listas genéricas** e **tratamento de
exceções** em um cenário prático: a simulação de reservas em um hotel.

## 📌 Estrutura do Projeto

O sistema foi dividido em três classes principais, além do programa
inicial:

### 🔹 Pessoa.cs

Representa um hóspede do hotel. - Propriedades: - `Nome` - `Sobrenome` -
`NomeCompleto` (retorna nome completo em maiúsculas). - Permite criar
hóspedes a partir do construtor com nome e sobrenome.

------------------------------------------------------------------------

### 🔹 Suite.cs

Representa uma suíte do hotel. - Propriedades: - `TipoSuite` (ex.: Luxo,
Standard, etc.) - `Capacidade` (quantidade máxima de hóspedes). -
`PrecoDiaria` (valor da diária). - Construtor para inicializar os
valores da suíte.

------------------------------------------------------------------------

### 🔹 Reserva.cs

Gerencia as regras de negócio de uma reserva. - Propriedades: -
`Hospedes` (lista de pessoas). - `DiasReservados`. - `Suite`. -
Métodos: - `CadastrarSuite(Suite suite)` → associa a suíte à reserva. -
`CadastrarHospedes(List<Pessoa> hospedes)` → cadastra hóspedes
respeitando a capacidade da suíte, lançando exceção caso exceda. -
`ObterQuantidadeHospedes()` → retorna o número de hóspedes e imprime
seus nomes. - `CalcularValorDiaria()` → calcula o valor total da reserva
com base nos dias e aplica **10% de desconto** para reservas de 10 dias
ou mais.

------------------------------------------------------------------------

### 🔹 Program.cs

Classe principal responsável por executar o sistema: 1. Cria hóspedes
(`Pessoa`). 2. Cria uma suíte (`Suite`). 3. Associa a suíte e os
hóspedes a uma reserva (`Reserva`). 4. Exibe no console: - A quantidade
e lista de hóspedes. - O valor total da estadia, considerando descontos.

------------------------------------------------------------------------

## 🚀 Tecnologias e Conceitos Estudados

-   **C# .NET**: desenvolvimento de aplicação de console.
-   **POO (Programação Orientada a Objetos)**:
    -   Encapsulamento com classes (`Pessoa`, `Suite`, `Reserva`).
    -   Construtores para inicialização de objetos.
    -   Propriedades automáticas (`get; set;`).
-   **Coleções genéricas (`List<T>`)**: manipulação de listas de
    hóspedes.
-   **Tratamento de exceções** (`try/catch`): validação de capacidade da
    suíte.
-   **Expressões e propriedades calculadas**: `NomeCompleto` em
    `Pessoa`.
-   **Regras de negócio**: validação de capacidade e aplicação de
    desconto em reservas longas.

------------------------------------------------------------------------

## 📖 Importância dos Estudos

Este projeto reforça conceitos essenciais para quem está aprendendo **C#
e .NET**: - Como **modelar um domínio** real em classes. - A importância
de **validar regras de negócio** (como limite de capacidade da suíte). -
O uso de **exceções** para tratar erros de forma controlada. - Aplicação
prática de **listas genéricas** e manipulação de objetos. - Exercício de
**boas práticas em POO**, preparando para projetos mais robustos, como
APIs e sistemas completos.

------------------------------------------------------------------------

## 📝 Exemplo de Saída

Executando o programa, temos:

    Os hóspedes foram cadastrados com sucesso!
    KAUÃ RODRIGUES
    LARA VALITUTTI
    Hospedes: 2
    Valor: 270

*(270 = 10 dias × R\$30,00 = R\$300 → aplicado 10% de desconto =
R\$270,00)*

------------------------------------------------------------------------

## 📌 Próximos Passos

-   Implementar persistência em banco de dados.
-   Criar interface gráfica ou API com ASP.NET Core.
-   Adicionar novos recursos, como check-in/out e relatórios.
