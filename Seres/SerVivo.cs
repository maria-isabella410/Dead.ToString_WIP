namespace rpgSerVivo;

public class SerVivo
{
    public int VidaMaxima {get; protected set;}
    public int Vida {get; protected set;}
    public int Ataque {get; protected set;}
    public int Defesa {get; protected set;}
    public int Agilidade {get; protected set;}
    public string? DescricaoFisica {get; protected set;}

    public SerVivo(int vidamaxima, int vida, int ataque, int defesa, int agilidade, string? descricaofisica)
    {
        this.VidaMaxima = vidamaxima;
        this.Vida = vida;
        this.Ataque = ataque;
        this.Defesa = defesa;
        this.Agilidade = agilidade;
        this.DescricaoFisica = descricaofisica;
    }

    public void TomarDano(int dano)
    {
        Vida = Math.Max(0, Vida - dano);
    }
    public bool EstaVivo()
    {
        if (Vida <= 0)
        {
            
            return false;
        }
        else
        {
            return true;
        }
    }
}