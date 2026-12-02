using rpgArma;
using rpgConsumivel;
using rpgItem;
using rpgChave;
using rpgJogador;
using rpgMunicao;
using rpgTipoMunicao;

namespace rpgInventario;

public class Inventario
{
    private List<Item> Itens {get; set;}
    public int Capacidade {get; set;} = 10;
    public int EspacosOcupados {get {return Itens.Count;}}

    public Inventario(int capacidade)
    {
        Itens = new List<Item>();
        this.Capacidade = capacidade;
    }
    public IReadOnlyList<Item> ListarItens()
    {        
        return Itens.AsReadOnly();
    }
    public void InspecionarItem(Item item)
    {
        Console.WriteLine($"\n[{item.Nome}] — {item.Descricao}\n");
    }

    public List<Arma> ListarArmas()
    {
        List<Arma> armas = new List<Arma>();
        
        foreach(Item item in Itens)
        {
            if(item is Arma arma)
            {
                armas.Add(arma);
            }
        }

        return armas;   
    }
    public List<Consumivel> ListarConsumiveis()
    {
        List<Consumivel> consumiveis = new List<Consumivel>();

        foreach(Item item in Itens)
        {
            if(item is Consumivel consumivel)
            {
                consumiveis.Add(consumivel);
            }
        }

        return consumiveis;
    }
    public List<Chave> ListarChaves()
    {
        List<Chave> chaves = new List<Chave>();

        foreach(Item item in Itens)
        {
            if(item is Chave chave)
            {
                chaves.Add(chave);
            }
        }

        return chaves;
    }
    public Boolean GuardarItem(Item item, Jogador jogador)
    {
        if(Itens.Count >= Capacidade)
        {
            Console.WriteLine($"Seu inventário está cheio. Descarte um item para coletar o outro. [{jogador.Inventario.EspacosOcupados} / {jogador.Inventario.Capacidade}]");

            return false;
        }

        Itens.Add(item);

        return true;
    }
    public void EquiparItem(Item item, Jogador jogador)
    {
        if(item.tipoItem == rpgTipoItem.TipoItem.Mapa)
        {
            jogador.ContemMapa = true;

            Console.WriteLine("Agora, você possui o mapa da cidade.");
        }

        if(item.tipoItem == rpgTipoItem.TipoItem.Mochila)
        {
            jogador.MochilaEquipada = true;

            this.Capacidade = 15;

            Console.WriteLine("Agora, você possui uma mochila. (Inventário capacidade: [10] -> [15])");
        }

        if(item.tipoItem == rpgTipoItem.TipoItem.Colete)
        {
            jogador.ColeteEquipado = true;

            jogador.Defesa += 10;

            Console.WriteLine($"Agora, você possui um colete. (Defesa: [{jogador.Defesa - 10}] -> [{jogador.Defesa}])");
        }
    }
    public void EquiparArma(Arma arma, Jogador jogador)
    {
        jogador.ArmaEquipada = arma;

        Console.WriteLine($"Você equipou: {arma.Nome}");
    }
    public void DescartarItem(Item item)
    {
        Itens.Remove(item);
    }
    public bool DescartarItemPorNome(string nome)
    {
        Item? item = Itens.FirstOrDefault(i => i.Nome == nome);

        if (item == null)
        {
            return false;
        }

        Itens.Remove(item);

        return true;
    }
    public int RetirarMunicao(TipoMunicao tipo, int quantidadeNecessaria)
    {
        int quantidadeRestante = quantidadeNecessaria;

        for (int i = Itens.Count - 1; i >= 0; i--)
        {
            if (Itens[i] is Municao municao && municao.TipoMunicao == tipo)
            {
                int quantidadeRetirada = municao.Consumir(quantidadeRestante);

                quantidadeRestante -= quantidadeRetirada;

                if (municao.Quantidade == 0)
                {
                    Itens.RemoveAt(i);
                }

                if (quantidadeRestante == 0)
                {
                    break;
                }
            }
        }

        return quantidadeNecessaria - quantidadeRestante;
    }
}