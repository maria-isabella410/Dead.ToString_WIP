using rpgItem;
using rpgTipoItem;

namespace rpgConsumivel;

public class Consumivel : Item
{
    public int QtdVidaRecuperada {get; private set;}

    public Consumivel(string nome, string descricao, TipoItem tipoitem, int qtdvidarecuperada, string? textodiario) : base(nome, descricao, tipoitem, textodiario)
    {
        this.QtdVidaRecuperada = qtdvidarecuperada;
    }
}