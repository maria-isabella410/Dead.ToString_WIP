using rpgItem;
using rpgTipoMunicao;
using rpgTipoItem;

namespace rpgMunicao;

public class Municao : Item
{
    public TipoMunicao TipoMunicao {get; private set;}
    public int Quantidade {get; private set;}

    public Municao(string nome, string descricao, TipoMunicao tipomunicao, int quantidade, string? textodiario) : base(nome, descricao, TipoItem.Municao, textodiario)
    {
        this.TipoMunicao = tipomunicao;
        this.Quantidade = quantidade;
    }
    public int Consumir(int quantidade)
    {
        int consumida = Math.Min(quantidade, Quantidade);

        Quantidade -= consumida;

        return consumida;
    }
}