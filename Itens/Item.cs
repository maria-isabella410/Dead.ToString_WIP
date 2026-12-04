using rpgTipoItem;

namespace rpgItem;

public class Item{
    public string Nome {get; private set;}
    public string Descricao {get; private set;}
    public string? TextoDiario {get; private set;}
    public TipoItem tipoItem {get; private set;}

    public Item(string nome, string descricao, TipoItem tipoItem, string? textodiario)
    {
        this.Nome = nome;
        this.Descricao = descricao;
        this.tipoItem = tipoItem;
        this.TextoDiario = textodiario;
    }
}