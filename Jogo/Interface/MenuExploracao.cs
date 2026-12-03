using rpgValidacaoInput;

namespace rpgMenuExploracao;

public enum OpcoesExplorar
{
    ProcurarItens = 1,
    ChecarArredores = 2,
    ProcurarSobreviventes = 3
}
public class MenuExploracao
{
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();
    public void MostrarMenuExploracao()
    {
        Console.WriteLine("\nO que quer fazer?\n");
        Console.WriteLine("[1] Procurar itens");
        Console.WriteLine("[2] Checar os arredores por zombies");
        Console.WriteLine("[3] Procurar sobreviventes");
        Console.WriteLine("[0] Voltar");
    }

    public OpcoesExplorar ReceberOpcao()
    {
        int opcao = _validacaoInput.OpcaoValidada(3);

        return (OpcoesExplorar)opcao;
    }
}