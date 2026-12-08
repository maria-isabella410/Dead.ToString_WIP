using rpgValidacaoInput;
using rpgJogador;

namespace rpgMenuCombate;

public enum OpcoesCombate
{
    Atacar = 1,
    AbrirInventario = 2,
    EquiparArma = 3,
    Recarregar = 4,
}
public class MenuCombate
{
    private readonly Jogador _jogador;
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();
    
    public MenuCombate(Jogador jogador)
    {
        this._jogador = jogador;
    }

    public void MostrarMenuCombate()
    {
        Console.WriteLine("O que quer fazer? (0 para Fugir)\n");
        Console.WriteLine("[1] Atacar");
        Console.WriteLine("[2] Abrir inventário");
        if(_jogador.ArmaEquipada != null)
        {
            Console.WriteLine("[3] Equipar outra arma");
            Console.WriteLine("[4] Recarregar");            
        }
        else
        {
            Console.WriteLine("[3] Equipar arma");
        }
        Console.WriteLine("[0] Tentar fugir");
    }
    public OpcoesCombate ReceberOpcao()
    {
        int opcao;

        if(_jogador.ArmaEquipada != null)
        {
            opcao = _validacaoInput.OpcaoValidada(4);
        }
        else
        {
            opcao = _validacaoInput.OpcaoValidada(3);
        }

        return (OpcoesCombate)opcao;
    }
}