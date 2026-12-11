using System.Text;
using MiniBanco.ConsoleApp.Exceptions;
using MiniBanco.ConsoleApp.Models;
using MiniBanco.ConsoleApp.Services;

namespace MiniBanco.ConsoleApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Garante que acentos e emojis (🔴, 🟡, 🟢) apareçam corretamente no terminal
            Console.OutputEncoding = Encoding.UTF8;

            List<Conta> contas = new List<Conta>();
            MotorAnalise motorAnalise = new MotorAnalise();
            bool executando = true;

            while (executando)
            {
                Console.WriteLine("\n==========================================");
                Console.WriteLine("       MINIBANCO .NET - MENU PRINCIPAL    ");
                Console.WriteLine("==========================================");
                Console.WriteLine("1 - Abrir Nova Conta");
                Console.WriteLine("2 - Registrar Movimentação");
                Console.WriteLine("3 - Aplicar Fechamento Mensal");
                Console.WriteLine("4 - Exibir Relatório das Contas");
                Console.WriteLine("0 - Sair");
                Console.Write("Escolha uma opção: ");

                string opcao = Console.ReadLine() ?? "";
                Console.WriteLine();

                try
                {
                    switch (opcao)
                    {
                        case "1":
                            AbrirNovaConta(contas);
                            break;

                        case "2":
                            RegistrarMovimentacao(contas);
                            break;

                        case "3":
                            AplicarFechamentoGeral(contas);
                            break;

                        case "4":
                            if (contas.Count == 0)
                            {
                                Console.WriteLine("Nenhuma conta aberta até o momento.");
                            }
                            else
                            {
                                motorAnalise.GerarRelatorioGeral(contas);
                            }
                            break;

                        case "0":
                            executando = false;
                            Console.WriteLine("Encerrando o MiniBanco .NET. Até logo!");
                            break;

                        default:
                            Console.WriteLine("Opção inválida. Digite um número de 0 a 4.");
                            break;
                    }
                }
                catch (SaldoInsuficienteException ex)
                {
                    Console.WriteLine($"[OPERAÇÃO NEGADA] {ex.Message}");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"[DADO INVÁLIDO] {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("[ERRO DE FORMATO] Você digitou um texto onde era esperado um número. Tente novamente.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[ERRO INESPERADO] {ex.Message}");
                }
            }
        }

        private static void AbrirNovaConta(List<Conta> contas)
        {
            Console.WriteLine("--- ABRIR NOVA CONTA ---");
            Console.WriteLine("Selecione o tipo de conta:");
            Console.WriteLine("1 - Conta Corrente");
            Console.WriteLine("2 - Conta Poupança");
            Console.WriteLine("3 - Conta Salário");
            Console.Write("Tipo: ");
            string tipoConta = Console.ReadLine() ?? "";

            if (tipoConta != "1" && tipoConta != "2" && tipoConta != "3")
            {
                throw new ArgumentException("Tipo de conta inválido. Escolha 1, 2 ou 3.");
            }

            Console.Write("Nome do Titular: ");
            string titular = Console.ReadLine() ?? "";

            Console.Write("Número da Conta (apenas números inteiros): ");
            int numero = int.Parse(Console.ReadLine() ?? "");

            // Verifica com laço tradicional (sem LINQ) se o número da conta já existe
            foreach (Conta c in contas)
            {
                if (c.Numero == numero)
                {
                    throw new ArgumentException($"Já existe uma conta cadastrada com o número {numero}.");
                }
            }

            Console.Write("Saldo Inicial (R$): ");
            decimal saldoInicial = decimal.Parse(Console.ReadLine() ?? "");

            Conta novaConta;

            if (tipoConta == "1")
            {
                Console.Write("Limite de Cheque Especial (R$): ");
                decimal limite = decimal.Parse(Console.ReadLine() ?? "");
                novaConta = new ContaCorrente(titular, numero, saldoInicial, limite);
            }
            else if (tipoConta == "2")
            {
                Console.Write("Taxa de Rendimento Mensal (%): ");
                double taxa = double.Parse(Console.ReadLine() ?? "");

                Console.Write("Dia de Aniversário (1 a 31): ");
                int diaAniversario = int.Parse(Console.ReadLine() ?? "");
                novaConta = new ContaPoupanca(titular, numero, saldoInicial, taxa, diaAniversario);
            }
            else
            {
                Console.Write("Nome do Empregador: ");
                string empregador = Console.ReadLine() ?? "";

                Console.Write("Limite de Saques Mensais: ");
                int limiteSaques = int.Parse(Console.ReadLine() ?? "");
                novaConta = new ContaSalario(titular, numero, saldoInicial, empregador, limiteSaques);
            }

            contas.Add(novaConta);
            Console.WriteLine($"Conta nº {novaConta.Numero} ({novaConta.Titular}) aberta com sucesso!");
        }

        private static void RegistrarMovimentacao(List<Conta> contas)
        {
            if (contas.Count == 0)
            {
                Console.WriteLine("Nenhuma conta aberta até o momento.");
                return;
            }

            Console.WriteLine("--- REGISTRAR MOVIMENTAÇÃO ---");
            Console.Write("Digite o número da conta: ");
            int numeroBusca = int.Parse(Console.ReadLine() ?? "");

            // Busca tradicional na lista sem LINQ (RF09 e RF11)
            Conta? contaEncontrada = null;
            foreach (Conta c in contas)
            {
                if (c.Numero == numeroBusca)
                {
                    contaEncontrada = c;
                    break;
                }
            }

            if (contaEncontrada == null)
            {
                Console.WriteLine($"Conta nº {numeroBusca} não encontrada.");
                return;
            }

            Console.WriteLine($"Conta selecionada: {contaEncontrada.Titular} | Saldo atual: R$ {contaEncontrada.Saldo:F2}");
            Console.WriteLine("1 - Depósito");
            Console.WriteLine("2 - Saque");
            Console.Write("Operação: ");
            string operacao = Console.ReadLine() ?? "";

            if (operacao == "1")
            {
                Console.Write("Valor do Depósito (R$): ");
                decimal valor = decimal.Parse(Console.ReadLine() ?? "");

                Console.Write("Descrição (opcional, aperte Enter para padrão): ");
                string descricao = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(descricao))
                {
                    contaEncontrada.Depositar(valor);
                }
                else
                {
                    contaEncontrada.Depositar(valor, descricao);
                }

                Console.WriteLine($"Depósito realizado! Novo saldo: R$ {contaEncontrada.Saldo:F2}");
            }
            else if (operacao == "2")
            {
                Console.Write("Valor do Saque (R$): ");
                decimal valor = decimal.Parse(Console.ReadLine() ?? "");

                contaEncontrada.Sacar(valor);
                Console.WriteLine($"Saque realizado! Novo saldo: R$ {contaEncontrada.Saldo:F2}");
            }
            else
            {
                throw new ArgumentException("Operação inválida. Digite 1 para Depósito ou 2 para Saque.");
            }
        }

        private static void AplicarFechamentoGeral(List<Conta> contas)
        {
            if (contas.Count == 0)
            {
                Console.WriteLine("Nenhuma conta aberta até o momento.");
                return;
            }

            // Polimorfismo puro (RF11 - item 3): chama o mesmo método sem verificar o tipo da conta
            foreach (Conta conta in contas)
            {
                conta.AplicarFechamentoMensal();
            }

            Console.WriteLine($"Fechamento mensal aplicado com sucesso em {contas.Count} conta(s)!");
        }
    }
}