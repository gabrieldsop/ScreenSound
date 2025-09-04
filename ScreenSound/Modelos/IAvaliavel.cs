namespace ScreenSound.Modelos;

internal interface IAvaliavel
{
    void AdicionarNota(Avaliacao nota); //Não há execução de código dentro da inteface
    double Media { get; }
}
