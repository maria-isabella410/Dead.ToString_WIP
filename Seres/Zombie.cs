using rpgItem;
using rpgItensDoJogo;
using rpgSerVivo;
using rpgTipoZombie;

namespace rpgZombie;

public class Zombie : SerVivo
{
    public TipoZombie ClasseZombie {get; set;}
    public string Tipo {get; set;}
    List<string> DescricoesAtaque = new List<string>();

    public Zombie(int vidamaxima, int vida, int ataque, int defesa, int agilidade, string? descricaofisica, TipoZombie classezombie, string tipo, List<string> descricoesataque) : base(vidamaxima, vida, ataque, defesa, agilidade, descricaofisica)
    {
        this.ClasseZombie = classezombie;
        this.Tipo = tipo;
        this.DescricoesAtaque = descricoesataque;
    }

    public Item? GerarLoot(Random random)
    {
        int rolagem = random.Next(100);

        return ClasseZombie switch
        {
            TipoZombie.ComumFraco => rolagem < 60 ? ItensDoJogo.CriaAgua() : null,
            TipoZombie.ComumForte => rolagem < 60 ? ItensDoJogo.CriaBandagem() : null,
            TipoZombie.Jumper => rolagem < 60 ? ItensDoJogo.CriaMunicaoPistola() : null,
            TipoZombie.Tank => rolagem < 60 ? ItensDoJogo.CriaMunicaoShotgun() : null,
            _ => null
        };
    }

    public string ObterDescAtaque(Random random)
    {
        if (DescricoesAtaque.Count == 0) return "O zombie te ataca";
        return DescricoesAtaque[random.Next(DescricoesAtaque.Count)];
    }
}