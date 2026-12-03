using rpgJogador;
using rpgValidacaoInput;

namespace rpgMenuInventario;

public enum OpcoesInventario
{
    InspecionarItem = 1,
    ConsumirItem = 2,
    DescartarItem = 3,
    EquiparArma = 4,
    DesequiparArma = 5
} 
public class MenuInventario
{
    private readonly Jogador _jogador;
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();

    public MenuInventario(Jogador jogador)
    {
        this._jogador = jogador;
    }
    public void MostrarMenuInventario()
    {      
        Console.WriteLine("\nO que quer fazer?\n");
        Console.WriteLine("[1] Inspecionar item");
        Console.WriteLine("[2] Consumir item");
        Console.WriteLine("[3] Descartar item");
        if(_jogador.ArmaEquipada == null) Console.WriteLine("[4] Equipar arma");
        else
        {
            Console.WriteLine("[4] Equipar outra arma");
            Console.WriteLine("[5] Desequipar arma");
        } 
        Console.WriteLine("[0] Voltar");
    }
    public OpcoesInventario ReceberOpcao()
    {
        if(_jogador.ArmaEquipada != null)
        {
            int opcao = _validacaoInput.OpcaoValidada(5);

            return (OpcoesInventario)opcao;
        }
        else
        {
            int opcao = _validacaoInput.OpcaoValidada(4);

            return (OpcoesInventario)opcao;
        }
    }
}