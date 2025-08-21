//
//Seção do Programa Principal
//

List<int> codigos = new List<int>(); //int codigos[10];
List<string> titulos = new List<string>();
List<string> autores = new List<string>();
List<int> paginas = new List<int>();
List<double> precos = new List<double>();

int op;

while (true)
{
    Console.Clear(); // system("cls");
    Console.WriteLine("---=== Menu ===---"); // Printf ("..\n");
    Console.WriteLine("1 - Cadastrar Livro");
    Console.WriteLine("2 - Consultar Livro");
    Console.WriteLine("3 - Excluir Livro");
    Console.WriteLine("4 - Relatório de Livros");
    Console.WriteLine("0 - Sair");
    Console.Write("Opção desejada : ");
    op = int.Parse(Console.ReadLine());           //scanf      

    if (op == 0) break;
    if (op == 1) CadastrarLivro();
    if (op == 2) ConsultarLivro();
    if (op == 3) ExcluirLivro();
    if (op == 4) EmitirRelatorio();
}

/**************************************************************
***                     Seção das Funções                   ***
**************************************************************/

void CadastrarLivro()
{
    string titulo, autor, resp;
    int numPag, codigo;
    double preco;

    Console.Clear();
    Console.WriteLine("---=== Cadastro de Livro ===---");

    Console.Write("Codigo do Livro : ");
    codigo = int.Parse(Console.ReadLine());

    Console.Write("Titulo do Livro : ");
    titulo = Console.ReadLine();

    Console.Write("Nome do Autor : ");
    autor = Console.ReadLine();

    Console.Write("Numero de paginas : ");
    numPag = int.Parse(Console.ReadLine());

    Console.Write("Preco do Livro : ");
    preco = double.Parse(Console.ReadLine());

    Console.Write("Confirma o cadastro (S/N) : ");
    resp = Console.ReadLine();
    if (resp == "s" || resp == "S")
    {
        codigos.Add(codigo);
        titulos.Add(titulo);
        autores.Add(autor);
        paginas.Add(numPag);
        precos.Add(preco);
    }

}
void ConsultarLivro()
{

}
void ExcluirLivro()
{

}
void EmitirRelatorio()
{
    int linha;

    Console.Clear();
    Console.WriteLine("---=== Relatorio dos Livros ===---");

    Console.SetCursorPosition(0, 2);
    Console.Write("Codigo");
    Console.SetCursorPosition(8, 2);
    Console.Write("Titulo");
    Console.SetCursorPosition(40, 2);
    Console.Write("Autor");
    Console.SetCursorPosition(60, 2);
    Console.Write("Num  Pags");
    Console.SetCursorPosition(69, 2);
    Console.Write("Preço");

    linha = 4;
    for (int i = 0; i < codigos.Count; i++)
    {
        Console.SetCursorPosition(0, linha);
        Console.Write(codigos[i]);
        Console.SetCursorPosition(8, linha);
        Console.Write(titulos[i]);
        Console.SetCursorPosition(40, linha);
        Console.Write(autores[i]);
        Console.SetCursorPosition(60, linha);
        Console.Write(paginas[i]);
        Console.SetCursorPosition(69, linha);
        Console.Write(precos[i]);
        linha++;
    }
    Console.WriteLine("\n --- Pressione uma tecla para continuar ---");
    Console.ReadKey();
}