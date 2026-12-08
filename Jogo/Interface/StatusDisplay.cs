using rpgJogador;

namespace rpgStatusDisplay;

public class StatusDisplay
{
    private readonly Jogador _jogador;

    public StatusDisplay(Jogador jogador)
    {
        this._jogador = jogador;
    }
    public void MostrarStatus()
    {
        string textoMissoesConcluidas = _jogador.MissoesConcluidas.Count == 0 ? "Não há missões concluídas" : string.Join(", ", _jogador.MissoesConcluidas.Select(missao => $"< {missao.NomeDaMissao} >"));

        Console.WriteLine("\n= = = = = = = = = = = = = = = = = = = = = = =\n");
        Console.WriteLine($"Jogador: {_jogador.Nome}" );
        Console.WriteLine($"HP: [{_jogador.Vida} / {_jogador.VidaMaxima}]");
        Console.WriteLine($"Ataque: {_jogador.Ataque}");
        Console.WriteLine($"Defesa: {_jogador.Defesa}");
        Console.WriteLine($"Agilidade: {_jogador.Agilidade}");
        if(_jogador.MissaoAtual != null)
        {
            Console.WriteLine($"Missão atual: {_jogador.MissaoAtual.NomeDaMissao}");
        }
        if(_jogador.ArmaEquipada != null)
        {
            Console.WriteLine($"Arma equipada: {_jogador.ArmaEquipada.Nome}");
            if(_jogador.ArmaEquipada.PodeRecarregar())
            {
                Console.WriteLine($"Munição: [{_jogador.ArmaEquipada.Municao} / {_jogador.ArmaEquipada.CapacidadeMunicao}]"); 
            }
        }
        Console.WriteLine($"Missões concluidas: {textoMissoesConcluidas}");  
        Console.WriteLine("\n= = = = = = = = = = = = = = = = = = = = = = =\n");
    }    
}