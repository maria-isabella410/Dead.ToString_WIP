using rpgItem;
using rpgTipoItem;

namespace rpgConsumivel;

public class Consumivel : Item
{
    public int QtdVidaRecuperada {get; private set;}

    public Consumivel(String nome, String descricao, TipoItem tipoitem, int qtdvidarecuperada) : base(nome, descricao, tipoitem)
    {
        this.QtdVidaRecuperada = qtdvidarecuperada;
    }
}