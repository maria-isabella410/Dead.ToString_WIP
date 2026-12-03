using rpgSerVivo;

namespace rpgPessoa;

public class Pessoa : SerVivo
{
    public string Nome {get; private set;}

    public Pessoa(int vidamaxima, int vida, int ataque, int defesa, int agilidade, string? descricaofisica, string nome) : base(vidamaxima, vida, ataque, defesa, agilidade, descricaofisica)
    {
        this.Nome = nome;
    }
}