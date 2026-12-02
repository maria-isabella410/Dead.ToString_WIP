using rpgJogador;
using rpgItem;
using rpgArma;
using rpgConsumivel;
using rpgMenuInventario;
using rpgValidacaoInput;

namespace rpgInteracaoInventario;

public class InteracaoInventario
{
    private Jogador jogador;
    private MenuInventario menuInventario;
    private ValidacaoInput validacaoInput = new ValidacaoInput();

    public InteracaoInventario(Jogador jogador)
    {
        this.jogador = jogador;
        menuInventario = new MenuInventario(jogador);
    }
    public Boolean EquiparArma()
    {
        while (true)
        {                                   
            List<Arma> armas = jogador.Inventario.ListarArmas();

            if(armas.Count == 0)
            {
                Console.WriteLine("Você não possui armas em seu inventário.\n");

                return false;
            }

            if(jogador.ArmaEquipada != null)
            {
                Boolean mesmaArmaEquipada = armas.Contains(jogador.ArmaEquipada);
                if(mesmaArmaEquipada && armas.Count == 1)
                {
                    Console.WriteLine("Sua única arma já está equipada!");

                    return false;
                }
            }

            for(int i = 0; i < armas.Count; i++)
            {
                Console.WriteLine($"— {i + 1} — {armas[i].Nome}");
            }

            Console.WriteLine("\nQual arma deseja equipar? (0 para Voltar)");

            int opcaoArma = validacaoInput.OpcaoValidada(armas.Count);

            if(opcaoArma == 0)
            {
                return false;
            }

            if(jogador.ArmaEquipada != null)
            {
                if(armas[opcaoArma - 1] == jogador.ArmaEquipada)
                {
                    Console.WriteLine("Essa arma já está equipada!");

                    return false;
                }
            }            

            jogador.Inventario.EquiparArma(armas[opcaoArma - 1], jogador);

            if(jogador.ArmaEquipada != null)
            {
                return true;
            }             
        }

    }
    public Boolean AbrirInventario()
    {
        while (true)
        {   
            var itens = jogador.Inventario.ListarItens(); 

            Console.WriteLine($"Inventário: [{jogador.Inventario.EspacosOcupados} / {jogador.Inventario.Capacidade}]\n");

            if(itens.Count == 0)
            {
                Console.WriteLine("Você não possui itens em seu inventário.");

                return false;
            }

            for(int i = 0; i < itens.Count; i++)
            {
                Console.WriteLine($"— {i + 1} — {itens[i].Nome}");
            }

            menuInventario.MostrarMenuInventario();

            opcoesInventario escolha = menuInventario.ReceberOpcao();
            
            if(escolha == 0)
            {
                return false;
            }

            switch (escolha)
            {
                case opcoesInventario.InspecionarItem:
                    for(int i = 0; i < itens.Count; i++)
                    {
                        Console.WriteLine($"— {i + 1} — {itens[i].Nome}");
                    }

                    Console.WriteLine("\nQual item deseja inspecionar? (0 para Voltar)");

                    int idInspecao = validacaoInput.OpcaoValidada(itens.Count);

                    if(idInspecao == 0)
                    {
                        break;
                    }

                    jogador.Inventario.InspecionarItem(itens[idInspecao - 1]);

                    break;
                case opcoesInventario.ConsumirItem:
                    List<Consumivel> consumiveis = jogador.Inventario.ListarConsumiveis();
                    
                    if(consumiveis.Count == 0)
                    {
                        Console.WriteLine("\nVocê não possui nenhum consumível em seu inventário.");
                        
                        break;
                    }
                    
                    Boolean contemAntidoto = false;

                    foreach(Consumivel consumivel in consumiveis)
                    {
                        if(consumivel.tipoItem == rpgTipoItem.TipoItem.ConsumivelAntidoto)
                        {
                            contemAntidoto = true;
                        }
                    }

                    if (jogador.Vida.Equals(jogador.VidaMaxima) && !contemAntidoto)
                    {
                        Console.WriteLine("\nSua vida está cheia, você não precisa consumir nenhum item.");

                        break;
                    }
                    
                    if (jogador.Vida.Equals(jogador.VidaMaxima) && contemAntidoto)
                    {
                        Console.WriteLine("\nSua vida está cheia, mas você ainda pode usar o antidoto.");
                    }

                    for(int i = 0; i < consumiveis.Count; i++)
                    {
                        Console.WriteLine($"— {i + 1} — {consumiveis[i].Nome}");
                    }

                    Console.WriteLine("\nQual item deseja consumir? (0 para Voltar)");

                    int escolhaConsumivel = validacaoInput.OpcaoValidada(consumiveis.Count);

                    if(escolhaConsumivel == 0)
                    {
                        break;
                    }

                    Consumivel consumivelEscolhido = consumiveis[escolhaConsumivel - 1];
                    Boolean ehAntidoto = consumivelEscolhido.tipoItem == rpgTipoItem.TipoItem.ConsumivelAntidoto;

                    if (!ehAntidoto && jogador.Vida == jogador.VidaMaxima)
                    {
                        Console.WriteLine("\nSua vida está cheia, você não precisa consumir esse item agora.");
                        break;
                    }

                    if (ehAntidoto)
                    {
                        jogador.ConseguiuCura = true;
                        jogador.VidaMaxima = 100;
                        jogador.Vida = jogador.VidaMaxima;

                        Console.WriteLine($"Você usou o {consumivelEscolhido.Nome}!");
                        Console.WriteLine($"\nVida atual: [{jogador.Vida} / {jogador.VidaMaxima}]");

                        return true;          
                    }

                    int vidaRecuperada = jogador.SeCurar(consumivelEscolhido);
                    jogador.Inventario.DescartarItem(consumivelEscolhido);

                    Console.WriteLine($"Você consumiu: {consumivelEscolhido.Nome} (+{vidaRecuperada} HP!)");
                    Console.WriteLine($"\nVida atual: [{jogador.Vida} / {jogador.VidaMaxima}]");

                    return true;
                case opcoesInventario.DescartarItem:
                    for(int i = 0; i < itens.Count; i++)
                    {
                        Console.WriteLine($"— {i + 1} — {itens[i].Nome}");
                    }

                    Console.WriteLine("\nQual item deseja descartar? (0 para Voltar)");

                    int idDescarte = validacaoInput.OpcaoValidada(itens.Count);

                    if(idDescarte == 0)
                    {
                        break;
                    }

                    Item item = itens[idDescarte - 1];

                    jogador.Inventario.DescartarItem(item);

                    Console.WriteLine($"O item {item.Nome} foi descartado!");
                    
                    Console.WriteLine($"\nInventário: [{jogador.Inventario.EspacosOcupados} / {jogador.Inventario.Capacidade}]\n");

                    return false;
                case opcoesInventario.EquiparArma:
                    if (EquiparArma())
                    {
                        return true;
                    }

                    break;
                    
                case opcoesInventario.DesequiparArma:
                    if(jogador.ArmaEquipada == null)
                    {
                        Console.WriteLine("Não é possível desequipar uma arma, pois você não está empunhando nenhuma.");

                        return false;
                    }
                    jogador.ArmaEquipada = null;

                    Console.WriteLine("Você desequipou sua arma.");
                    return true;
            }           
        }
        
    }    
}