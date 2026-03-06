using System.Collections.Generic;
List<string> historico = new List<string>();

while (true)
{
Console.Clear();

Console.WriteLine("--------------------");
Console.WriteLine("Calculadora!");
Console.WriteLine("--------------------");

System.Console.WriteLine("1 - Adicao");
System.Console.WriteLine("2 - Subtracao");
System.Console.WriteLine("3 - Multiplicacao");
System.Console.WriteLine("4 - Divisao");
System.Console.WriteLine("5 - Tabuada");
System.Console.WriteLine("6 - Ver historico");

System.Console.WriteLine("Digite a operacao desejada: ");
string? opcao = Console.ReadLine();

    if (opcao == "5")
    {
        System.Console.Write("Digite o numero para a tabuada: ");
        int tabuada = Convert.ToInt32(Console.ReadLine());

        for(int i = 1; i <= 10; i++)
        {
            System.Console.WriteLine($"{tabuada} X {i} = {tabuada * i}");
        }
        Console.ReadLine();
        continue;
    }
    if(opcao == "6")
    {
        foreach(string i in historico)
        {
            System.Console.WriteLine(i);
        }
        Console.ReadLine();
        continue;
    }

System.Console.WriteLine();
Console.WriteLine("Digite o primeiro numero: ");
string? strprimeiroNumero = Console.ReadLine();

Console.WriteLine("Digite o segundo numero: ");
string? strsegundoNumero = Console.ReadLine();

bool primeiroNumVazio = string.IsNullOrEmpty(strprimeiroNumero);
bool segundoNumVazio = string.IsNullOrEmpty(strsegundoNumero);

if(primeiroNumVazio || segundoNumVazio)
    {
        System.Console.WriteLine("Digite um numero valido!");
        Console.ReadLine();
        continue;
    }

decimal primeiroNumero = Convert.ToDecimal(strprimeiroNumero);
decimal segundoNumero = Convert.ToDecimal(strsegundoNumero);

decimal resultado;

switch (opcao)
{
    case "1":
    {
        resultado = primeiroNumero + segundoNumero;
        historico.Add(primeiroNumero + "+" + segundoNumero + "=" + resultado);
        break;
    }

    case "2":
    {
        resultado = primeiroNumero - segundoNumero;
         historico.Add(primeiroNumero + "-" + segundoNumero + "=" + resultado);
        break;
    }

    case "3":
    {
        resultado = primeiroNumero * segundoNumero;
         historico.Add(primeiroNumero + "*" + segundoNumero + "=" + resultado);
        break;
    }

    case "4":
    {
        if (segundoNumero == 0)
        {
            Console.WriteLine("Nao e possivel dividir por ZERO!");
            return;
        }

        resultado = primeiroNumero / segundoNumero;
        historico.Add(primeiroNumero + "/" + segundoNumero + "=" + resultado);
        break;
    }

    default:
    {
        Console.WriteLine("Digite uma opcao VALIDA!");
        Console.ReadLine(); 
        continue;
    }
} 

Console.WriteLine($"Resultado: {resultado}");

System.Console.WriteLine("Deseja fazer o calculo novamente? (S/N)");
if(Console.ReadLine().ToLower() != "s")
    {
        break;
    }
}
