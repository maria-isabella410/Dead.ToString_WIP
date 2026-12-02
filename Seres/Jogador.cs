using rpgArma;
using rpgInventario;
using rpgPessoa;
using rpgMissao;
using rpgLocal;
using rpgConsumivel;
using rpgSala;
using rpgNpc;

namespace rpgJogador;

public class Jogador : Pessoa
{
    public Inventario Inventario {get; private set;}
    public Arma? ArmaEquipada {get; set;} = null;
    public Boolean MochilaEquipada {get; set;} = false;
    public Boolean ColeteEquipado {get; set;} = false;
    public Boolean ContemMapa {get; set;} = false;
    public Boolean BillyEncontrado {get; set;} = false;
    public Boolean MaryEncontrada {get; set;} = false;
    public Missao? MissaoAtual {get; set;}
    public Local LocalAtual {get; set;}
    public List<Npc> NpcsConhecidos = new List<Npc>();
    public Sala? SalaAtual {get; set;}
    public Boolean AceitouMissao {get; set;} = false;
    public List<Missao> MissoesConcluidas = new List<Missao>();
    public Boolean ConseguiuCura = false;
    public Boolean MatouBoss = false;

    public Jogador(int vidamaxima, int vida, int ataque, int defesa, int agilidade, String? descricaofisica, String nome, Local localatual, Sala? salaatual) : base(vidamaxima, vida, ataque, defesa, agilidade, descricaofisica, nome)
    {
        this.Inventario = new Inventario(10);
        this.LocalAtual = localatual;
        this.SalaAtual = salaatual;
    }
    public void EquiparArma(Arma arma)
    {
        this.ArmaEquipada = arma;
    }
    public void EquiparMochila()
    {
        this.MochilaEquipada = true;
    }
    public void EquiparColete()
    {
        this.ColeteEquipado = true;

        Defesa += 10;
    }
    public void GuardarMapa()
    {
        this.ContemMapa = true;
    }
    public int SeCurar(Consumivel consumivel)
    {
        int vidaAnterior = Vida;

        this.Vida = Math.Min(Vida + consumivel.QtdVidaRecuperada, VidaMaxima);

        return Vida - vidaAnterior;
    }
    public void ConheceNpc(Npc npc)
    {
        NpcsConhecidos.Add(npc);
    }
    public bool FinalizouJogo(Boolean matouBoss)
    {
        return matouBoss;
    }
}