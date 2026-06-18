public class Program
{
    public static (
        List<string> Atendidos,
        List<string> FilaRestante
    )
        Simula(List<(char Tipo, string? Nome)> eventos)
    {
        Queue<string> fila = new Queue<string>();
        List<string> atendidos = new List<string>();

        foreach (var evento in eventos)
        {
            if (evento.Tipo == 'C')            // cliente entrando na fila
            {
                fila.Enqueue(evento.Nome!);
            }
            else if (evento.Tipo == 'A')       // chamando próximo cliente
            {
                if (fila.Count == 0)
                {
                    throw new InvalidOperationException("Não é possível atender porque a fila está vazia.");
                }

                string clienteAtendido = fila.Dequeue();
                atendidos.Add(clienteAtendido);
            }
            else
            {
                throw new ArgumentException($"Evento desconhecido: {evento.Tipo}");
            }
        }

        return (atendidos, fila.ToList());
    }

    public static void Main()
    {
        var eventos = new List<(char Tipo, string? Nome)>
        {
            ('C', "ana"),
            ('C', "bia"),
            ('A', null),
            ('C', "caio"),
            ('A', null),
            ('A', null),
            ('C', null),
            ('C', "diego"),
            ('C', "esdras"),
            ('A', null)
        };

        var resultado = Simula(eventos);

        Console.WriteLine($"Atendidos: {string.Join(", ", resultado.Atendidos)}");
        Console.WriteLine($"Fila restante: {string.Join(", ", resultado.FilaRestante)}");
    }
}