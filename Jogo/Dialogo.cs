namespace rpgDialogo;

public class Dialogo
{
    public String Saudacao {get; private set;}
    public String Cumprimento {get; private set;}
    public String? Introducao {get; private set;}
    public String Historia {get; private set;}
    public String? HistoriaContinuacao {get; private set;}
    public String? Missao {get; private set;}
    public String? DespedidaMissaoAceitada {get; private set;}
    public String? DespedidaMissaoRecusada {get; private set;}
    public String? AgradecimentoMissao {get; private set;}
    public String? MissaoConcluida {get; private set;}

    public Dialogo(String saudacao, String cumprimento, String? introducao, String historia, String? historiacontinuacao, String? missao, String? despedidamissaoaceitada, String? despedidamissaorecusada, String? agrecimentomissao, String? missaococluida)
    {
        this.Saudacao = saudacao;
        this.Cumprimento = cumprimento;
        this.Introducao = introducao;
        this.Historia = historia;
        this.HistoriaContinuacao = historiacontinuacao;
        this.Missao = missao;
        this.DespedidaMissaoAceitada= despedidamissaoaceitada;
        this.DespedidaMissaoRecusada = despedidamissaorecusada;
        this.AgradecimentoMissao = agrecimentomissao;
        this.MissaoConcluida = missaococluida;
    }
}