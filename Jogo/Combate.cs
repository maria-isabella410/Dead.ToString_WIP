using rpgArma;
using rpgJogador;
using rpgSerVivo;
using rpgZombie;
using rpgInteracaoInventario;
using rpgValidacaoInput;
using rpgTipoZombie;
using rpgItem;
using rpgMapa;

namespace rpgCombate;

public class Combate
{   
    private readonly Jogador _jogador;
    private readonly Zombie _zombie;
    private readonly Random _random;
    private readonly Mapa _mapa;
    private readonly ValidacaoInput _validacaoInput = new ValidacaoInput();
    private InteracaoInventario interacaoInventario = null!;

    public Combate(Jogador jogador, Zombie zombie, Random random, Mapa mapa)
    {
        this._jogador = jogador;
        this._zombie = zombie;
        this._random = random;
        this._mapa = mapa;
    }
    public bool IniciarCombate(bool emboscada = false)
    {
        this.interacaoInventario = new InteracaoInventario(_jogador);

        if(emboscada && _jogador.EstaVivo() && _zombie.EstaVivo())
        {
            Console.WriteLine("\nVocê não percebeu a tempo — o zombie partiu para cima primeiro!\n");

            TurnoZombie(_zombie);
        }

        while(_jogador.EstaVivo() && _zombie.EstaVivo())
        {
            bool fugiu = TurnoJogador();

            if(fugiu)
            {
                Console.WriteLine("\nVocê fugiu do combate!");
                return true;
            }

            Thread.Sleep(300);

            if (!_zombie.EstaVivo())
            {
                if(_zombie.ClasseZombie == TipoZombie.Final)
                {
                    _jogador.MarcarBossDerrotado();
                    
                    Console.WriteLine("Você matou o Zombie Final!");

                    return true;                
                }
                Console.WriteLine("Você matou o zombie!");

                Item? loot = _zombie.GerarLoot(_random);

                if(loot != null)
                {
                    bool guardou = _jogador.Inventario.GuardarItem(loot, _jogador);

                    if(guardou) Console.WriteLine($"\nO zombie deixou cair: [{loot.Nome}] (adicionado ao inventário)");
                    else
                    {
                        Console.WriteLine($"\nO zombie deixou cair [{loot.Nome}], mas seu inventário está cheio. O item continua no chão.");

                        if(_jogador.SalaAtual != null) _mapa.AdicionarLootNaSala(loot, _jogador.SalaAtual);
                        else _mapa.AdicionarLootNoLocal(loot, _jogador.LocalAtual);
                    }
                }

                return true;
            }

            TurnoZombie(_zombie);
        }

        return false;
    }
    private enum opcoesMenu
    {
        Atacar = 1,
        AbrirInventario = 2,
        EquiparArma = 3,
        Recarregar = 4,
    }

    private void StatusGeral()
    {
        Console.WriteLine($"Jogador: [{_jogador.Vida} / {_jogador.VidaMaxima}] HP");
        Console.WriteLine($"Zombie: [{_zombie.Vida} / {_zombie.VidaMaxima}] HP");
        if(_jogador.ArmaEquipada != null)
        {
            Console.WriteLine($"Arma equipada: {_jogador.ArmaEquipada.Nome}");

            if (_jogador.ArmaEquipada.PodeRecarregar())
            {
                Console.WriteLine($"Munição: [{_jogador.ArmaEquipada.Municao} / {_jogador.ArmaEquipada.CapacidadeMunicao}]");    
            }
        }
        
    }
    private void Menu()
    {
        Console.WriteLine("\nO que quer fazer? (0 para Fugir)\n");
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
    private bool TurnoJogador()
    {
        bool acaoValida = false;

        while (!acaoValida)
        {
            StatusGeral();

            Menu();

            int escolhaCombate = -1;

            if(_jogador.ArmaEquipada != null)
            {
                escolhaCombate = _validacaoInput.OpcaoValidada(4);
            }
            else
            {
                escolhaCombate = _validacaoInput.OpcaoValidada(3);
            }                        

            if(escolhaCombate == 0)
            {
                if(TentarFugir())
                {
                    return true;
                }

                Console.WriteLine("Você não conseguiu fugir!\n");

                acaoValida = true;

                break;
            }

            opcoesMenu escolha = (opcoesMenu)escolhaCombate;

            switch(escolha)
            {
                case opcoesMenu.Atacar:
                    if(_jogador.ArmaEquipada == null)
                    {
                        Console.WriteLine("Você está sem armas equipadas! Escolha 'Equipar Arma' primeiro.\n");

                        break;
                    }
                    if(_jogador.ArmaEquipada.PodeRecarregar() && !_jogador.ArmaEquipada.TemMunicao())
                    {
                        Console.WriteLine("A arma está sem munição! Você precisa recarregar.\n");

                        break;
                    }

                    if (_jogador.ArmaEquipada.PodeRecarregar()) _jogador.ArmaEquipada.GastarMunicao();              

                    int danoCausado = CalcularDano(_jogador.ArmaEquipada, _jogador, _zombie);

                    _zombie.TomarDano(danoCausado);

                    Console.WriteLine(_jogador.ArmaEquipada.ObterDescAtaque(_random) + $", causando {danoCausado} de dano!\n");
                    
                    acaoValida = true;

                    break;
                case opcoesMenu.EquiparArma:
                    bool jaTinhaArma = _jogador.ArmaEquipada != null;

                    if(interacaoInventario.EquiparArma())
                    {
                        if(jaTinhaArma) acaoValida = true;
                    }

                    break;
                case opcoesMenu.Recarregar:
                    if(_jogador.ArmaEquipada != null && _jogador.ArmaEquipada.PodeRecarregar())
                    {
                        if(_jogador.ArmaEquipada.Recarregar(_jogador.Inventario)){
                            acaoValida = true;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Não é possível recarregar!\n");
                    }

                    break;
                case opcoesMenu.AbrirInventario:
                    bool tinhaArmaAntesDoInventario = _jogador.ArmaEquipada != null;

                    if (interacaoInventario.AbrirInventario())
                    {
                        bool equipouPrimeiraArma = !tinhaArmaAntesDoInventario && _jogador.ArmaEquipada != null;

                        if(!equipouPrimeiraArma) acaoValida = true;
                    } 

                    break;
            }           
        }

        return false;
    }
    private void TurnoZombie(Zombie zombie)
    {
        int danoTomado = 0;

        danoTomado = CalcularDano(null, _zombie, _jogador);

        _jogador.TomarDano(danoTomado);

        Console.WriteLine(zombie.ObterDescAtaque(_random) + $", causando {danoTomado} de dano!\n");
    }
    private int CalcularDano(Arma? arma, SerVivo atacante, SerVivo defensor)
    {
        int danoBase = atacante.Ataque;

        if(arma != null)
        {
            int danoDaArma = _random.Next(arma.Dano / 2, arma.Dano + 1);

            danoBase += danoDaArma; 
        }

        //variabilidade de dano para nao ficar estatico
        danoBase += _random.Next(-3, 5);
        danoBase = Math.Max(1, danoBase);

        double reducaoPercentual = Math.Min(0.50, defensor.Defesa * 0.02);

        int danoFinal = (int)Math.Round(danoBase * (1.0 - reducaoPercentual));

        if(danoFinal > defensor.Vida)
        {
            return defensor.Vida;
        }

        return Math.Max(1, danoFinal);
    }
    private bool TentarFugir()
    {
        int chance = 50 + _jogador.Agilidade - _zombie.Agilidade;
        chance = Math.Clamp(chance, 10, 90);

        return _random.Next(100) < chance;
    }    
}