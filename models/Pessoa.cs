namespace DesafioHotel.Models;

public class Pessoa
{
    private string _nome = string.Empty;
    private string _sobrenome = string.Empty;

    public Pessoa()
    {
        Nome = "Pessoa";
        Sobrenome = "*";
    }
    public Pessoa(string nome, string sobrenome)
    {
        Nome = nome;
        Sobrenome = sobrenome;
    }

    public string Nome
    {
        get => _nome;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("O nome não pode estar vazio.");
            }

            _nome = value;
        }
    }
    public string Sobrenome
    {
        get => _sobrenome;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("O sobrenome não pode estar vazio.");
            }

            _sobrenome = value;
        }
    }

    public string NomeCompleto => $"{Nome} {Sobrenome}";
}