using System.Linq;
using System.Runtime.Intrinsics.Arm;

string mensagemDeBoasVindas = "\nBoas vindas ao Screen Sound";
//List<string> bandasCadastradas = new List<string> { "U2", "The Beatles", "Ado", "Arctic Monkeys", "Red Hot Chili Peppers","Radwimps" };
Dictionary<string, List<int>> bandasRegistradas = new Dictionary<string, List<int>> {
    { "Arctic Monkeys", new List<int> { 10, 10, 9, 8, 5 } },
    { "Linkin Park", new List<int> { 2, 3, 5, 6, 7 } },
    { "The Beatles", new List<int> { 10, 8, 7, 6, 6 } },
    { "Red Hot Chili Peppers", new List<int> { 9, 5, 6, 5, 8 } },
    { "Ado", new List<int> { 7, 6, 9, 8, 10 } }
};

bandasRegistradas.Add("Creepy Nuts", new List<int> { 10, 7, 8 });
bandasRegistradas.Add("Harry Styles", new List<int>());
bandasRegistradas.Add("Radwimps", new List<int> { 9, 8 });
bandasRegistradas.Add("U2", new List<int> { 10, 8 });

void Welcome()
{
    Console.WriteLine(@"
░██████╗░█████╗░██████╗░███████╗███████╗███╗░░██╗  ░██████╗░█████╗░██╗░░░██╗███╗░░██╗██████╗░
██╔════╝██╔══██╗██╔══██╗██╔════╝██╔════╝████╗░██║  ██╔════╝██╔══██╗██║░░░██║████╗░██║██╔══██╗
╚█████╗░██║░░╚═╝██████╔╝█████╗░░█████╗░░██╔██╗██║  ╚█████╗░██║░░██║██║░░░██║██╔██╗██║██║░░██║
░╚═══██╗██║░░██╗██╔══██╗██╔══╝░░██╔══╝░░██║╚████║  ░╚═══██╗██║░░██║██║░░░██║██║╚████║██║░░██║
██████╔╝╚█████╔╝██║░░██║███████╗███████╗██║░╚███║  ██████╔╝╚█████╔╝╚██████╔╝██║░╚███║██████╔╝
╚═════╝░░╚════╝░╚═╝░░╚═╝╚══════╝╚══════╝╚═╝░░╚══╝  ╚═════╝░░╚════╝░░╚═════╝░╚═╝░░╚══╝╚═════╝░");
    Console.WriteLine(mensagemDeBoasVindas);
}

void ExibirOpcoesMenu()
{
    Console.Clear();
    Welcome();
    Console.WriteLine("\nDigite 1 para registrar uma banda");
    Console.WriteLine("Digite 2 para mostrar bandas");
    Console.WriteLine("Digite 3 para avaliar uma banda");
    Console.WriteLine("Digite 4 para exibir a média");
    Console.WriteLine("Digite 0 para sair\n");
    string escolhaMenu = Console.ReadLine()!;
    int choice = int.Parse(escolhaMenu);
    
    switch (choice)
    {
        case 0: Console.WriteLine("\nAté mais");
            break;
        case 1: Console.WriteLine("\nCadastrar nova banda");
            Thread.Sleep(900);
            RegistrarBanda();
            break;
        case 2: Console.WriteLine("\nExibindo bandas");
            Thread.Sleep(900);
            MostrarBandas();
            break;
        case 3: Console.WriteLine("\nDeixe sua avaliação");
            Thread.Sleep(900);
            AvaliarBanda();
            break;
        case 4: Console.WriteLine("\nA média de avaliação");
            Thread.Sleep(900);
            MediaDaBanda();
            break;
        default: Console.WriteLine("\nOpção inválida");
            Thread.Sleep(700);
            ExibirOpcoesMenu();
            break;
    }
}

void RegistrarBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao(@"
░█████╗░░█████╗░██████╗░░█████╗░░██████╗████████╗██████╗░░█████╗░██████╗░  ██████╗░░█████╗░███╗░░██╗██████╗░░█████╗░
██╔══██╗██╔══██╗██╔══██╗██╔══██╗██╔════╝╚══██╔══╝██╔══██╗██╔══██╗██╔══██╗  ██╔══██╗██╔══██╗████╗░██║██╔══██╗██╔══██╗
██║░░╚═╝███████║██║░░██║███████║╚█████╗░░░░██║░░░██████╔╝███████║██████╔╝  ██████╦╝███████║██╔██╗██║██║░░██║███████║
██║░░██╗██╔══██║██║░░██║██╔══██║░╚═══██╗░░░██║░░░██╔══██╗██╔══██║██╔══██╗  ██╔══██╗██╔══██║██║╚████║██║░░██║██╔══██║
╚█████╔╝██║░░██║██████╔╝██║░░██║██████╔╝░░░██║░░░██║░░██║██║░░██║██║░░██║  ██████╦╝██║░░██║██║░╚███║██████╔╝██║░░██║
░╚════╝░╚═╝░░╚═╝╚═════╝░╚═╝░░╚═╝╚═════╝░░░░╚═╝░░░╚═╝░░╚═╝╚═╝░░╚═╝╚═╝░░╚═╝  ╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═════╝░╚═╝░░╚═╝");
    Console.Write("\nDigite o nome da sua banda: ");
    string nomeBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeBanda))
    {
        Console.WriteLine($"\nA banda {nomeBanda} já consta cadastrada.");
        Thread.Sleep(1000);
        RegistrarBanda();
    }
    else {
        Console.WriteLine($"\nA banda {nomeBanda} foi registrada");
        bandasRegistradas.Add(nomeBanda, new List<int>());
        Thread.Sleep(2000);
        Console.Clear();
        ExibirOpcoesMenu();
    }
}

void MostrarBandas()
{
    Console.Clear();
    ExibirTituloDaOpcao(@"
██████╗░░█████╗░███╗░░██╗██████╗░░█████╗░░██████╗
██╔══██╗██╔══██╗████╗░██║██╔══██╗██╔══██╗██╔════╝
██████╦╝███████║██╔██╗██║██║░░██║███████║╚█████╗░
██╔══██╗██╔══██║██║╚████║██║░░██║██╔══██║░╚═══██╗
██████╦╝██║░░██║██║░╚███║██████╔╝██║░░██║██████╔╝
╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═════╝░╚═╝░░╚═╝╚═════╝░");
    
    //for (int i = 0; i < bandasCadastradas.Count; i++)
    //{
    //    Console.WriteLine($"Banda: {bandasCadastradas[i]}");
    //}
   
    foreach (string banda in bandasRegistradas.Keys)
    {
        Console.WriteLine($"Banda: {banda}");
    }

    Console.WriteLine("\nDigite uma tecla para voltar ao menu principal");
    Console.ReadKey();
    Console.Clear();
    ExibirOpcoesMenu();
}

void AvaliarBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao(@"
░█████╗░██╗░░░██╗░█████╗░██╗░░░░░██╗░█████╗░██████╗░  ██████╗░░█████╗░███╗░░██╗██████╗░░█████╗░
██╔══██╗██║░░░██║██╔══██╗██║░░░░░██║██╔══██╗██╔══██╗  ██╔══██╗██╔══██╗████╗░██║██╔══██╗██╔══██╗
███████║╚██╗░██╔╝███████║██║░░░░░██║███████║██████╔╝  ██████╦╝███████║██╔██╗██║██║░░██║███████║
██╔══██║░╚████╔╝░██╔══██║██║░░░░░██║██╔══██║██╔══██╗  ██╔══██╗██╔══██║██║╚████║██║░░██║██╔══██║
██║░░██║░░╚██╔╝░░██║░░██║███████╗██║██║░░██║██║░░██║  ██████╦╝██║░░██║██║░╚███║██████╔╝██║░░██║
╚═╝░░╚═╝░░░╚═╝░░░╚═╝░░╚═╝╚══════╝╚═╝╚═╝░░╚═╝╚═╝░░╚═╝  ╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═════╝░╚═╝░░╚═╝");
    Console.Write("Digite o nome da banda que desejar avaliar: ");
    string nomeDaBanda = Console.ReadLine()!;
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        Console.WriteLine($"\nQual a nota você dá para {nomeDaBanda}?\n");
        int nota = int.Parse(Console.ReadLine()!);
        bandasRegistradas[nomeDaBanda].Add(nota);
        Console.WriteLine("\nAvaliação registrada.");
        Console.WriteLine("Obrigado pela sua avaliação.\n");
        Console.WriteLine("Digite 1 se deseja avaliar uma nova banda ou qualquer coisa para voltar ao menu.");
        string confirmacao = Console.ReadLine()!;
        if (confirmacao == "1")
        {
            AvaliarBanda();
        }
        else
        {
            ExibirOpcoesMenu();
        }
    } else {
        Console.WriteLine($"\nA banda{nomeDaBanda} não está cadastrada");
        Thread.Sleep(700);
        AvaliarBanda();
    }
}

void MediaDaBanda()
{
    Console.Clear();
    ExibirTituloDaOpcao(@"
███╗░░██╗░█████╗░████████╗░█████╗░  ██████╗░░█████╗░  ██████╗░░█████╗░███╗░░██╗██████╗░░█████╗░
████╗░██║██╔══██╗╚══██╔══╝██╔══██╗  ██╔══██╗██╔══██╗  ██╔══██╗██╔══██╗████╗░██║██╔══██╗██╔══██╗
██╔██╗██║██║░░██║░░░██║░░░███████║  ██║░░██║███████║  ██████╦╝███████║██╔██╗██║██║░░██║███████║
██║╚████║██║░░██║░░░██║░░░██╔══██║  ██║░░██║██╔══██║  ██╔══██╗██╔══██║██║╚████║██║░░██║██╔══██║
██║░╚███║╚█████╔╝░░░██║░░░██║░░██║  ██████╔╝██║░░██║  ██████╦╝██║░░██║██║░╚███║██████╔╝██║░░██║
╚═╝░░╚══╝░╚════╝░░░░╚═╝░░░╚═╝░░╚═╝  ╚═════╝░╚═╝░░╚═╝  ╚═════╝░╚═╝░░╚═╝╚═╝░░╚══╝╚═════╝░╚═╝░░╚═╝");
    Console.Write("Qual banda você gostaria de saber a média? ");
    string nomeDaBanda = Console.ReadLine()!;
    List<int> notasDaBanda = bandasRegistradas[nomeDaBanda];
    double mediaFormat = Math.Round(notasDaBanda.Average(), 2);
    if (bandasRegistradas.ContainsKey(nomeDaBanda))
    {
        Console.WriteLine($"\nA média da {nomeDaBanda} é {mediaFormat}.");
        Console.WriteLine("Para ver a media de outra banda digite 1 ou qualquer coisa para voltar.\n");
        string confirmcao = Console.ReadLine()!;
        if (confirmcao == "1")
        {
            MediaDaBanda();
        } else
        {
            ExibirOpcoesMenu();
        }
    }
    else {
        Console.WriteLine($"A banda {nomeDaBanda} não está cadastrada.");
        Thread.Sleep(1000);
        MediaDaBanda();
    }
}

void ExibirTituloDaOpcao(string titulo)
{
    int quantidadeDeLetras = titulo.Length / 6 - 2;
    string asteriscos = string.Empty.PadLeft(quantidadeDeLetras, '*');
    Console.WriteLine(titulo);
    Console.WriteLine(asteriscos + "\n");
}

ExibirOpcoesMenu();