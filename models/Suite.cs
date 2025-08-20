namespace DesafioHotel.Models;

public class Suite
{
    // o construtor padrão sem corpo permite que
    // a classe seja instanciada em um momento
    // e seus atributos sejam definidos em outro
    public Suite() { }
    public Suite(string tipoSuite, int capacidade, decimal valorDiaria)
    {
        TipoSuite = tipoSuite;
        Capacidade = capacidade;
        ValorDiaria = valorDiaria;
    }
    private string _tipoSuite = string.Empty;
    private int _capacidade;
    private decimal _valorDiaria;
    public string TipoSuite
    {
        get => _tipoSuite;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("O tipo não pode estar vazio");
            }

            _tipoSuite = value;            
        }
    }
    public int Capacidade
    {
        get => _capacidade;
        set
        {
            if (value > 0)
            {
                _capacidade = value;
            }
            else throw new ArgumentException("A capacidade não pode ser menor ou igual a 0.");
        }
    }
    public decimal ValorDiaria
    {
        get => _valorDiaria;
        set
        {
            if (value > 0)
            {
                _valorDiaria = value;
            }
            else throw new ArgumentException("O valor da diária não pode ser menor ou igual a 0.");
        }
    }
}
