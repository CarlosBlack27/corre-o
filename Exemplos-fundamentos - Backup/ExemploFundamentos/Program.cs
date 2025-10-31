using System.Diagnostics.Contracts;
using ExemploFundamentos.Common.Models;



Pessoa pessoa1 = new Pessoa();




// string opcao;
// bool exibirMenu = true;

// while (exibirMenu)
// {
//     Console.Clear();
//     Console.WriteLine("Digite a sua opção");
//     Console.WriteLine("1 - Cadastrar cliente");
//     Console.WriteLine("2 - Buscar cliente");
//     Console.WriteLine("3 - Apagar cliente");
//     Console.WriteLine("4 - Encerrar");

//     opcao = Console.ReadLine();

//     switch (opcao)
//     {
//         case "1":
//             Console.WriteLine("Cadastro de cliente");
//             break;
//         case "2":
//             Console.WriteLine("Busca de cliente");
//             break;
//         case "3":
//             Console.WriteLine("Apagar cliente");
//             break;
//         case "4":
//             Console.WriteLine("Encerrar");
//             exibirMenu = false;
//             break;

//         default:
//             Console.WriteLine("Opção Invalida");
//             break;
//     }
// }

// Console.WriteLine("O programa se encerrou");




























// int soma = 0, numero = 0;

// do
// {
//     Console.WriteLine("Digite um numero (0 para parar)");
//     numero = Convert.ToInt32(Console.ReadLine());

//     soma += numero;

// } while (numero != 0);

// Console.WriteLine($"Total da soma dos numeros digitados e: {soma}");










// int numero = 5;
// int contador = 0;

// while (contador <= 10)
// {
//     Console.WriteLine($"{contador + 1}* Execução: {numero} x {contador} = {numero * contador}");
//     contador++;

//     if (contador == 6)
//     {
//         break;
//     }
// }















// int numero = 5;

// for (int contador = 0; contador <= 10; contador++)
// {
//     Console.WriteLine($"({numero} x {contador} = {numero * contador})");
// }















//Calculadora calc = new Calculadora();

// calc.Somar(10, 30);
// calc.Subtrair(10, 50);
// calc.Multiplicar(15, 45);
// calc.Dividir(2, 2);
// calc.potencia(3, 3);
// calc.Seno(30);
// calc.Cosseno(30);
// calc.Tangente(30);
// calc.RaizQuadrada(9);

// int numeroIncremento = 10;

// Console.WriteLine(numeroIncremento);

// Console.WriteLine("Incrementando o 10");
// numeroIncremento++;

// Console.WriteLine(numeroIncremento);

// int numeroDecrementando = 20;
// Console.WriteLine("Decrementando o 10");
// numeroDecrementando--;


// Console.WriteLine(numeroDecrementando);



















// bool choveu = false;
// bool estaTarde = false;

// if (!choveu && !estaTarde)
// {
//     Console.WriteLine("Vou pedalar");
// }
// else
// {
//     Console.WriteLine("Vou pedalar outro dia");
// }




















// bool possuiPresencaMinima = true;
// double media = 7.5;

// if (possuiPresencaMinima && media >= 7)
// {
//     Console.WriteLine("Aprovado");
// }
// else
// {
//     Console.WriteLine("Reprovado");
// }









// bool ehMaiorDeIdade = true;
// bool possuiAutorizaçaoDoResponsavel = false;

// if (ehMaiorDeIdade || possuiAutorizaçaoDoResponsavel)
// {
//     Console.WriteLine("Entrada liberada");
// }
// else
// {
//     Console.WriteLine("Entrada não liberada");
// }










// Console.WriteLine("Digite uma Letra");
// string letra = Console.ReadLine();

// switch (letra)
// {
//     case "a":
//     case "e":
//     case "i":
//     case "o":
//     case "u":
//         Console.WriteLine("E uma vogal");
//         break;

//     default:
//         Console.WriteLine("Não e uma vogal");
//         break;
// }

// int quantidadeEmEstoque = 3;
// int quantidadeCompra = 0;
// bool possivelVenda = quantidadeCompra > 0 && quantidadeEmEstoque >= quantidadeCompra;


// Console.WriteLine($"Quantidade em estoque: {quantidadeEmEstoque}");
// Console.WriteLine($"Quantidade em estoque: {quantidadeCompra}");
// Console.WriteLine($"E possivel realizar a venda? {possivelVenda}");

// if (quantidadeCompra == 0)
// {
//     Console.WriteLine("Venda Invalida");
// }
// else if (possivelVenda)
// {
//     Console.WriteLine("Venda Realizada");
// }
// else
// {
//     Console.WriteLine("Desculpe não temos a quantidade desejada em estoque");
// }


// double a = 4 / (2 + 2);

// Console.WriteLine(a);




// int a = 5;
// double b = a;

// Console.WriteLine(b);






















// int inteiro = 5;
// string a = inteiro.ToString();

// Console.WriteLine(5);
















// cast - Casting
// int a = Convert.ToInt32("5");
// int a = int.Parse("5");

// Console.WriteLine(a);







// int a = 10;
// int b = 20;

// int c = a + b;

// c = c + 5;
// c = c - 5;
// c = c * 5;
// c = c / 5;

// c +=  5;
// c -=  5;
// c *=  5;
// c /=  5;

// Console.WriteLine(c);


// DateTime dataAtual = DateTime.Now;
// Console.WriteLine(dataAtual); 




//  string apresentacao = "Ola seja bem vindo";

//  int quantidade = 1;
//  quantidade = 10

//  double altura = 1.80;

//  decimal preco = 1.80m;

//  bool condicao = true;

//  Console.WriteLine(apresentacao);
//  Console.WriteLine("Valor da variavel quantidade: " + quantidade);
//  Console.WriteLine("Valor da variavel altura: " + altura.ToString("0.00"));
//  Console.WriteLine("Valor da variavel preço: " + preco);
//  Console.WriteLine("Valor da variavel condição: " + condicao);


// Pessoa pessoa1 = new Pessoa();

// pessoa1.Nome = "Carlos";
// pessoa1.Idade = 22;
// pessoa1.Apresentar();