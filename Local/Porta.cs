using rpgChave;
using rpgItem;
using rpgLocal;
using rpgSala;

namespace rpgPorta;

public class Porta
{
    public Local? LocalPertencente {get; private set;}
    public Sala? SalaPertencente {get; private set;}
    public Chave? ChaveNecessaria {get; private set;}
    public Item? ItemNecessario {get; private set;}
    public bool Aberta {get; private set;} = false;

    public Porta(Local? localpertencente, Sala? salapertencente, Chave? chavenecessaria, Item? itemnecessario)
    {
        this.LocalPertencente = localpertencente;
        this.SalaPertencente = salapertencente;
        this.ChaveNecessaria = chavenecessaria;
        this.ItemNecessario = itemnecessario;
    }
    
    public bool Abrir(Chave chave)
    {
        if(ChaveNecessaria != null)
        {
            if(chave.Tipo == ChaveNecessaria.Tipo) return true;
            else return false;
        }

        return false;
    }
    public void MarcarPortaAberta()
    {
        this.Aberta = true;
    }
}