Produto item1 = new Produto();
item1.nome = "Teclado";
item1.descricao = "Modelo compacto silencioso";
item1.preco = 150.00m;
item1.estoque = 15;

Console.WriteLine("Informacoes dos Produtos");
Console.WriteLine($"Nome: {item1.nome}");
Console.WriteLine($"Descricao {item1.descricao}");
Console.WriteLine($"Preco: {item1.preco}");
Console.WriteLine($"Estoque: {item1.estoque}");

Console.WriteLine("\n");

if (item1.VerificarEstoque())
{
    Console.WriteLine("Produto em estoque");
    Console.WriteLine($"Estoque: {item1.estoque}");
}
else
{
    Console.WriteLine("Produto sem estoque");
}

item1.AlterarPrecoComDesconto(0.20m);

Console.WriteLine("Informacoes dos Produtos");
Console.WriteLine($"Nome: {item1.nome}");
Console.WriteLine($"Descricao {item1.descricao}");
Console.WriteLine($"Preco com Desconto: {item1.preco}");
Console.WriteLine($"Estoque: {item1.estoque}");