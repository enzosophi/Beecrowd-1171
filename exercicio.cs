using System; 
using System.Linq;

class URI {
    static void Main(string[] args) {

        string inputFreq = Console.ReadLine();

        int freq = int.Parse(inputFreq.Trim());
        int[] listaFrequencia = new int[freq];


        for(int i = 0; i < freq; i++)
        {
            string linhaValor = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(linhaValor))
            {
                listaFrequencia[i] = int.Parse(linhaValor.Trim());
            }
        }
    
        var frequencia = listaFrequencia
            .GroupBy(n => n)
            .Select(g => new { Valor = g.Key, Quantidade = g.Count() })
            .OrderBy(res => res.Valor);

        foreach (var item in frequencia)
        {
            Console.WriteLine("{0} aparece {1} vez(es)", item.Valor, item.Quantidade);
        }
    }
}