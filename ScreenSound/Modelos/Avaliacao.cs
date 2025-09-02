using System.Drawing;

namespace ScreenSound.Modelos;

internal class Avaliacao // internal, apenas o projeto consegue enxergar
{
    public Avaliacao(int nota)
    {
        Nota = nota;
    }
    public int Nota { get; }

    public static Avaliacao Parse(string texto) // Anexar funções dentro de um tipo
    {
        int nota = int.Parse(texto);
        return new Avaliacao(nota);
    }
}
