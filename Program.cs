using ChedERP.Entities;
using System;
using System.Runtime.Intrinsics.Arm;
using System.Security.AccessControl;
using System.Threading.Channels;
using System.Text.Json;

namespace ChedERP {
    public class Program {

        static void SalvarIngredientes(List<Ingrediente> ingredientes) {
            string json = JsonSerializer.Serialize(ingredientes);

            File.WriteAllText("ingredientes.json", json);
        }
        static void SalvarReceitas(List<Receita> receitas) {
            string json = JsonSerializer.Serialize(receitas);

            File.WriteAllText("Receitas.json", json);
        }

        static List<Ingrediente> CarregarIngredientes() {
            if (File.Exists("ingredientes.json")) {
                string json = File.ReadAllText("ingredientes.json");

                return JsonSerializer.Deserialize<List<Ingrediente>>(json)
                    ?? new List<Ingrediente>();
            }
            return new List<Ingrediente>();
        }

        static List<Receita> CarregarReceita() {
            if (File.Exists("Receitas.json")) {
                string json = File.ReadAllText("Receitas.json");

                return JsonSerializer.Deserialize<List<Receita>>(json)
                    ?? new List<Receita>();
            }
            return new List<Receita>();
        }
        static int LerInt() {
            int valor;

            while (!int.TryParse(Console.ReadLine(), out valor)) {
                Console.WriteLine("Valor inválido! Digite novamente:");
            }

            return valor;
        }
        static decimal LerDecimal() {
            decimal valor;

            while (!decimal.TryParse(Console.ReadLine(), out valor)) {
                Console.WriteLine("Valor inválido! Digite novamente:");
            }

            return valor;
        }
        static decimal LerDecimalPositivo()
        {
            decimal valor = LerDecimal();

            while (valor <= 0){
                Console.WriteLine("Digite um valor maior que zero: ");
                valor = LerDecimal();
            }
            return valor;
        }


        static void Pausar() {
            Console.WriteLine();
            Console.WriteLine("Pressione ENTER para continuar...");
            Console.ReadLine();
        }
        static void Main(string[] args) {
            List<Ingrediente> listIngred = CarregarIngredientes();
            List<Receita> listReceita = CarregarReceita();

            int opcao = -1;

            Console.Clear();

            Console.WriteLine("================================");
            Console.WriteLine("         CHED ERP");
            Console.WriteLine(" Sistema de Gestão de Receitas ");
            Console.WriteLine("================================");
            Console.WriteLine();

            Console.WriteLine("Pressione ENTER para iniciar...");
            Console.ReadLine();

            while (opcao != 0) {

                Console.Clear();

                Console.WriteLine("==== Menu ====");
                Console.WriteLine();
                Console.WriteLine("1 - Cadastrar ingrediente");
                Console.WriteLine("2 - Criar receita");
                Console.WriteLine("3 - Gerenciar ingredientes");
                Console.WriteLine("4 - Listar receitas");
                Console.WriteLine("5 - Calcular custo de receita");
                Console.WriteLine("0 - Sair");
                Console.WriteLine();
                Console.WriteLine("Escolha uma opção.");
                Console.WriteLine();


                if (int.TryParse(Console.ReadLine(), out opcao)) {
                    if (opcao >= 0 && opcao <= 5) {
                        switch (opcao) {
                            case 1:
                                Console.WriteLine("Cadastrar ingrediente");
                                Console.WriteLine("Qual ingrediente você quer cadastrar?");
                                string nomeIngrediente = Console.ReadLine();

                                bool ingredienteExiste = false;

                                foreach (Ingrediente item in listIngred) {
                                    if (item.Nome.ToUpper() == nomeIngrediente.ToUpper()) {
                                        ingredienteExiste = true;
                                    }
                                }
                                if (ingredienteExiste) {
                                    Console.WriteLine("Ingrediente já cadastrado!");
                                    break;
                                }

                                Console.WriteLine("Qual o peso total do ingrediente em gramas?");
                                decimal quantidadePacote = LerDecimalPositivo();

                                Console.WriteLine("Qual o valor pago do ingrediente?");
                                decimal precoIngrediente = LerDecimalPositivo();

                                Ingrediente ingrediente = new Ingrediente(
                                    nomeIngrediente,
                                    quantidadePacote,
                                    precoIngrediente
                                );


                                Console.WriteLine();
                                Console.WriteLine("Confirme os dados:");
                                Console.WriteLine($"Nome: {nomeIngrediente}");
                                Console.WriteLine($"Quantidade: {quantidadePacote}");
                                Console.WriteLine($"Preço R$ {precoIngrediente}");
                                Console.WriteLine();

                                Console.WriteLine("1 - Confirmar cadastro");
                                Console.WriteLine("2 - Cancelar cadastro");
                                int confirmar = LerInt();

                                if (confirmar == 1) {
                                    listIngred.Add(ingrediente);
                                    SalvarIngredientes(listIngred);

                                    Console.WriteLine("*** Ingrediente cadastro com sucesso! ***");
                                    Pausar();

                                }
                                else {
                                    Console.WriteLine("*** Cadastro cancelado! ***");
                                    Pausar();
                                }
                                Console.WriteLine();
                                break;

                            case 2:
                                Console.WriteLine("Criar receita");
                                Console.WriteLine("Qual o nome da receita?");
                                string nomeReceita = Console.ReadLine();

                                bool receitaExiste = false;

                                foreach (Receita item in listReceita) {
                                    if (item.Nome.ToUpper() == nomeReceita.ToUpper()) {
                                        receitaExiste = true;
                                    }
                                }

                                if (receitaExiste) {
                                    Console.WriteLine("Receita já cadastrada!");
                                    break;
                                }

                                Console.WriteLine("Qual o rendimento da receita");
                                int rendimentoReceita = LerInt();

                                if (listIngred.Count == 0) {
                                    Console.WriteLine("Nenhum ingrediente cadastrado!");
                                    Console.WriteLine("Volte ao item 1 para cadastrar os ingredientes.");
                                    Pausar();
                                }
                                else {
                                    Receita receita = new Receita(
                                        nomeReceita,
                                        rendimentoReceita
                                        );

                                    bool adicionarMaisIngredientes = true;

                                    while (adicionarMaisIngredientes) {

                                        Console.WriteLine("Ingredientes disponíveis: ");
                                        foreach (Ingrediente item in listIngred) {
                                            Console.WriteLine(item.Nome);
                                        }
                                        Console.WriteLine();
                                        Console.WriteLine("Qual ingrediente deseja adicionar?");
                                        string nomeIngredienteReceita = Console.ReadLine();

                                        Ingrediente ingredienteSelecionado = null;

                                        foreach (Ingrediente item in listIngred) {
                                            if (item.Nome.ToUpper() == nomeIngredienteReceita.ToUpper()) {
                                                ingredienteSelecionado = item;
                                            }
                                        }
                                        if (ingredienteSelecionado != null) {

                                            Console.WriteLine("ingrediente encontado!");

                                            Console.WriteLine("Quantas gramas serão utilizadas?");
                                            decimal quantidadeUsada = LerDecimal();

                                            ItemReceita itemReceita = new ItemReceita(
                                                ingredienteSelecionado,
                                                quantidadeUsada
                                            );

                                            receita.Itens.Add(itemReceita);

                                            Console.WriteLine("Ingrediente adicionado à receita!");

                                        }
                                        else {
                                            Console.WriteLine("Ingrediente não encontrado!");
                                        }
                                        Console.WriteLine();
                                        Console.WriteLine("1 - Adicionar outro ingrediente");
                                        Console.WriteLine("2 - Finalizar receita");
                                        string opcaoIngrediente = Console.ReadLine();

                                        if (opcaoIngrediente == "2") {
                                            adicionarMaisIngredientes = false;
                                        }
                                    }
                                    Console.WriteLine($"Itens na receita: {receita.Itens.Count}");

                                    listReceita.Add(receita);
                                    SalvarReceitas(listReceita);
                                    Console.WriteLine("*** Receita cadastrada com sucesso! ***");

                                }

                                break;

                            case 3:

                                if (listIngred.Count == 0) {
                                    Console.WriteLine("Nenhum ingrediente cadastrado!");
                                }
                                else {
                                    Console.WriteLine("Ingredientes disponíveis:");

                                    foreach (Ingrediente item in listIngred) {
                                        Console.WriteLine(item.Nome);
                                    }

                                    Console.WriteLine();
                                    Console.WriteLine("Digite o nome do ingrediente:");

                                    string nomeIngredienteSelecionado = Console.ReadLine();

                                    Ingrediente ingredienteSelecionado = null;

                                    foreach (Ingrediente item in listIngred) {
                                        if (item.Nome.ToUpper() == nomeIngredienteSelecionado.ToUpper()) {
                                            ingredienteSelecionado = item;
                                        }
                                    }

                                    if (ingredienteSelecionado != null) {
                                        Console.WriteLine($"Nome: {ingredienteSelecionado.Nome}");
                                        Console.WriteLine($"Quantidade: {ingredienteSelecionado.QntPacote}");
                                        Console.WriteLine($"Preço: R${ingredienteSelecionado.Preco}");

                                        Console.WriteLine();
                                        Console.WriteLine("1 - Excluir ingrediente");
                                        Console.WriteLine("2 - Voltar");

                                        string opcaoIngrediente = Console.ReadLine();

                                        if (opcaoIngrediente == "1") {
                                            Console.WriteLine();
                                            Console.WriteLine("ATENÇÃO!");
                                            Console.WriteLine("Este ingrediente será removido do sistema.");
                                            Console.WriteLine("1 - Confirmar");
                                            Console.WriteLine("2 - Cancelar");

                                            string confirmarExclusao = Console.ReadLine();

                                            if (confirmarExclusao == "1") {
                                                bool ingredienteEmUso = false;

                                                foreach (Receita receita in listReceita) {
                                                    foreach (ItemReceita item in receita.Itens) {
                                                        if (item.Ingrediente.Nome.ToUpper() == ingredienteSelecionado.Nome.ToUpper()) {
                                                            ingredienteEmUso = true;
                                                        }
                                                    }
                                                }
                                                if (ingredienteEmUso) {
                                                    Console.WriteLine("Não é possível excluir!");
                                                    Console.WriteLine("Este ingrediente está sendo utilizado em uma ou mais receitas.");
                                                }
                                                else {
                                                    listIngred.Remove(ingredienteSelecionado);

                                                    SalvarIngredientes(listIngred);

                                                    Console.WriteLine("Ingrediente excluído com sucesso!");
                                                }
                                            }
                                        }
                                    }

                                    else {
                                        Console.WriteLine("Ingrediente não encontrado!");
                                    }
                                }

                                break;
                            case 4:
                                if (listReceita.Count == 0) {
                                    Console.WriteLine("Nenhuma receita cadastrada!");
                                }
                                else {
                                    Console.WriteLine("Receitas disponíveis:");

                                    foreach (Receita item in listReceita) {
                                        Console.WriteLine(item.Nome);
                                    }
                                    Console.WriteLine();
                                    Console.WriteLine("Digite o nome da receita:");

                                    string nomeReceitaSelecionada = Console.ReadLine();

                                    Receita receitaSelecionada = null;



                                    foreach (Receita item in listReceita) {
                                        if (item.Nome.ToUpper() == nomeReceitaSelecionada.ToUpper()) {
                                            receitaSelecionada = item;
                                        }
                                    }
                                    if (receitaSelecionada != null) {
                                        Console.WriteLine($"Nome da receita: {receitaSelecionada.Nome}");
                                        Console.WriteLine($"Rendimento: {receitaSelecionada.Rendimento}");

                                        Console.WriteLine("===============");
                                        Console.WriteLine("Ingredientes:");

                                        foreach (ItemReceita ingredienteReceita in receitaSelecionada.Itens) {
                                            Console.WriteLine($"{ingredienteReceita.Ingrediente.Nome} - {ingredienteReceita.QuantidadeUsada}g");

                                        }
                                        Console.WriteLine("===============");


                                        Console.WriteLine();
                                        Console.WriteLine("1 - Adicionar ingrediente");
                                        Console.WriteLine("2 - Remover ingrediente");
                                        Console.WriteLine("3 - Excluir receita");
                                        Console.WriteLine("4 - Editar rendimento");
                                        Console.WriteLine("5 - Voltar");

                                        string opcaoReceita = Console.ReadLine();


                                        if (opcaoReceita == "1") {
                                            Console.WriteLine("Adicionar ingrediente");

                                            Console.WriteLine("Ingredientes disponíveis:");

                                            foreach (Ingrediente item in listIngred) {
                                                Console.WriteLine(item.Nome);
                                            }

                                            Console.WriteLine();
                                            Console.WriteLine("Qual ingrediente deseja adicionar?");

                                            string adicionarIngrediente = Console.ReadLine();

                                            Ingrediente ingredienteSelecionado = null;

                                            foreach (Ingrediente item in listIngred) {
                                                if (item.Nome.ToUpper() == adicionarIngrediente.ToUpper()) {
                                                    ingredienteSelecionado = item;
                                                }
                                            }
                                            if (ingredienteSelecionado != null) {
                                                Console.WriteLine("Quantas gramas serão utilizadas?");

                                                decimal quantidadeUsada = LerDecimal();

                                                ItemReceita itemReceita = new ItemReceita(ingredienteSelecionado, quantidadeUsada);

                                                receitaSelecionada.Itens.Add(itemReceita);
                                                SalvarReceitas(listReceita);

                                                Console.WriteLine("Ingrediente adicionado com sucesso!");
                                            }
                                            else {
                                                Console.WriteLine("Ingrediente não encontrado!");
                                            }

                                        }
                                        else if (opcaoReceita == "2") {
                                            Console.WriteLine("Qual ingrediente deseja remover?");
                                            foreach (ItemReceita item in receitaSelecionada.Itens) {
                                                Console.WriteLine(item.Ingrediente.Nome);
                                            }
                                            string ingredienteRemover = Console.ReadLine();

                                            ItemReceita itemRemover = null;

                                            foreach (ItemReceita item in receitaSelecionada.Itens) {
                                                if (item.Ingrediente.Nome.ToUpper() == ingredienteRemover.ToUpper()) {
                                                    itemRemover = item;
                                                }
                                            }
                                            if (itemRemover != null) {
                                                receitaSelecionada.Itens.Remove(itemRemover);
                                                SalvarReceitas(listReceita);

                                                Console.WriteLine("Ingrediente removido com sucesso!");
                                            }
                                            else {
                                                Console.WriteLine("Ingrediente não encontrado na receita!");
                                            }
                                        }
                                        else if (opcaoReceita == "3") {
                                            Console.WriteLine("Tem certeza?");
                                            Console.WriteLine("1 - Sim");
                                            Console.WriteLine("2 - Não");

                                            string confirmarExclusao = Console.ReadLine();

                                            if (confirmarExclusao == "1") {
                                                listReceita.Remove(receitaSelecionada);
                                                SalvarReceitas(listReceita);

                                                Console.WriteLine("Receita excluída com sucesso!");
                                                break;
                                            }
                                        }
                                        else if (opcaoReceita == "4") {
                                            Console.WriteLine("Novo rendimente:");

                                            int novoRendimento = LerInt();

                                            receitaSelecionada.Rendimento = novoRendimento;

                                            SalvarReceitas(listReceita);

                                            Console.WriteLine("Rendimento atualizado com sucesso!");
                                        }
                                    }
                                    else {
                                        Console.WriteLine("Receita não encontrada!");
                                    }
                                }
                                break;
                            case 5:
                                if (listReceita.Count == 0) {
                                    Console.WriteLine("Nenhuma receita cadastrada!");
                                }
                                else {
                                    Console.WriteLine("Receitas disponíveis: ");
                                    foreach (Receita item in listReceita) {
                                        Console.WriteLine(item.Nome);
                                    }
                                    Console.WriteLine();
                                    Console.WriteLine("Digite o nome da receita:");
                                    string nomeReceitaCalculo = Console.ReadLine();

                                    Console.WriteLine($"Você digitou: {nomeReceitaCalculo}");

                                    Receita receitaSelecionada = null;

                                    foreach (Receita item in listReceita) {

                                        Console.WriteLine($"Receita cadastrada: {item.Nome}");

                                        if (item.Nome.ToUpper() == nomeReceitaCalculo.ToUpper()) {
                                            receitaSelecionada = item;
                                        }
                                    }
                                    if (receitaSelecionada != null) {
                                        Console.WriteLine("Receita encontrada!");

                                        decimal custoTotal = receitaSelecionada.CalcularCustoTotal();

                                        Console.WriteLine();
                                        Console.WriteLine("===============");

                                        Console.WriteLine($"Receita: {receitaSelecionada.Nome}");
                                        Console.WriteLine($"Rendimento: {receitaSelecionada.Rendimento}");
                                        Console.WriteLine($"Custo total: R${custoTotal:F2}");

                                        Console.WriteLine();

                                        Console.WriteLine("Ingredientes utilizados:");
                                        Console.WriteLine();

                                        Console.WriteLine($"{"Ingrediente",-20} | {"Qtd (g)",8} | {"Custo",10}");
                                        Console.WriteLine(new string('-', 50));

                                        foreach (ItemReceita item in receitaSelecionada.Itens) {
                                            decimal custoIngrediente =
                                                item.Ingrediente.CustoUnitario * item.QuantidadeUsada;

                                            Console.WriteLine(
                                                $"{item.Ingrediente.Nome,-20} | {item.QuantidadeUsada,8:F0} | R$ {custoIngrediente,7:F2}");
                                        }

                                        Console.WriteLine("===============");
                                        if (receitaSelecionada.Rendimento > 0) {

                                            decimal custoPorUnidade
                                                    = custoTotal / receitaSelecionada.Rendimento;

                                            Console.WriteLine($"Custo por unidade: R${custoPorUnidade:F2}");
                                        }

                                        Console.WriteLine("===============");

                                    }
                                    else {
                                        Console.WriteLine("Receita não encontrada!");
                                    }
                                }
                                Pausar();
                                break;
                        }
                    }
                }
            }
        }
    }
}
