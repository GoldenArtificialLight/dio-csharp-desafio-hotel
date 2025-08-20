using System.Diagnostics.CodeAnalysis;
namespace DesafioHotel.Models;

public class Reserva
{
    public Reserva() { }
    public Reserva(int diasReservados)
    {
        DiasReservados = diasReservados;
    }

    private int _diasReservados;
    public List<Pessoa> Hospedes { get; set; } = new();
    public Suite Suite { get; set; }
    public int DiasReservados
    {
        get => _diasReservados;
        set
        {
            if (value > 0)
            {
                _diasReservados = value;
            }
            else throw new ArgumentException("Os dias não podem ser menores ou iguais a zero");
        }
    }

    public void CadastrarHospedes(List<Pessoa> hospedes)
    {
        if (Suite is null)
        {
            Console.WriteLine("Cadastre uma suite primeiro.");
            return;
        }
        if (hospedes.Count > Suite.Capacidade)
        {
            throw new Exception("O número de hóspedes é maior que a capacidade da Suíte.");
        }
        Hospedes.AddRange(hospedes);
    }

    // [MemberNotNull(nameof(Suite))] // não funcionou?
    public void CadastrarSuite(Suite suite)
    {
        Suite = suite;
    }
    public int ObterQuantidadeHospedes()
    {
        return Hospedes.Count;
    }
    public decimal CalcularValorDiaria()
    {
        if (Suite is null)
        {
            Console.WriteLine("Cadastre uma suíte antes.");
            return 0.0M;
        }

        decimal valorTotal = Suite.ValorDiaria * DiasReservados;

        if (DiasReservados >= 10)
        {
            return valorTotal - (valorTotal * 0.10M);
        }
        return valorTotal;
    }
}