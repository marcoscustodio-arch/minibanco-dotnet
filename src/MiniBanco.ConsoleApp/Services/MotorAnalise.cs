using System.Globalization;
using MiniBanco.ConsoleApp.Models;

namespace MiniBanco.ConsoleApp.Services
{
    public class MotorAnalise
    {
        public void GerarRelatorioGeral(List<Conta> contas)
        {
            CultureInfo culturaBr = new CultureInfo("pt-BR");

            Console.WriteLine("====================================================================");
            Console.WriteLine("        MINIBANCO .NET - MOTOR DE GESTÃO DE CONTAS");
            Console.WriteLine("====================================================================\n");

            for (int i = 0; i < contas.Count; i++)
            {
                Conta conta = contas[i];

                Console.WriteLine($"[{i + 1}/{contas.Count}] PROCESSANDO CONTA");
                Console.WriteLine("--------------------------------------------------------------------");
                Console.WriteLine("> DADOS DA CONTA:");

                // Identifica o tipo da conta e seus atributos específicos (RF03 e RF10)
                if (conta is ContaCorrente cc)
                {
                    Console.WriteLine("  - Tipo: Conta Corrente");
                    Console.WriteLine($"  - Titular: {cc.Titular} | Conta: {cc.Numero}");
                    Console.WriteLine($"  - Atributo Específico: Limite Cheque Especial: {cc.LimiteChequeEspecial.ToString("C2", culturaBr)}");
                }
                else if (conta is ContaPoupanca cp)
                {
                    Console.WriteLine("  - Tipo: Conta Poupança");
                    Console.WriteLine($"  - Titular: {cp.Titular} | Conta: {cp.Numero}");
                    Console.WriteLine($"  - Atributo Específico: Rendimento: {cp.TaxaRendimentoMensal}% ao mês | Aniversário: dia {cp.DiaAniversario}");
                }
                else if (conta is ContaSalario cs)
                {
                    Console.WriteLine("  - Tipo: Conta Salário");
                    Console.WriteLine($"  - Titular: {cs.Titular} | Conta: {cs.Numero}");
                    Console.WriteLine($"  - Atributo Específico: Empregador: {cs.Empregador} | Limite de Saques: {cs.LimiteSaquesMensais}/mês");
                }

                Console.WriteLine($"  - Saldo Atual: {conta.Saldo.ToString("C2", culturaBr)}\n");

                // Varredura do extrato com laço tradicional (RF04, RF07 e RF09 - sem LINQ)
                int pontuacaoObtida = 0;
                List<Transacao> itensCriticos = new List<Transacao>();
                List<Transacao> itensAtencao = new List<Transacao>();

                Console.WriteLine($"> MOVIMENTAÇÕES REGISTRADAS ({conta.Extrato.Count} TRANSAÇÕES):");

                if (conta.Extrato.Count == 0)
                {
                    Console.WriteLine("  Nenhuma movimentação registrada nesta conta.");
                }
                else
                {
                    foreach (Transacao transacao in conta.Extrato)
                    {
                        int pontosTransacao = 0;
                        string icone = "[OK]";

                        if (transacao.Tipo == "Deposito")
                        {
                            pontosTransacao = 10;
                            icone = "[OK]";
                        }
                        else if (transacao.Tipo == "Saque")
                        {
                            pontosTransacao = 5;
                            icone = "[ ! ]";
                            itensAtencao.Add(transacao);
                        }
                        else if (transacao.Tipo == "Tarifa")
                        {
                            pontosTransacao = 0;
                            icone = "[ X ]";
                            itensCriticos.Add(transacao);
                        }

                        pontuacaoObtida += pontosTransacao;

                        string descFormatada = (transacao.Descricao + " ").PadRight(28, '-');
                        string valorFormatado = transacao.Valor.ToString("C2", culturaBr);
                        Console.WriteLine($"  {icone} {descFormatada} {transacao.Tipo}: {valorFormatado} ({pontosTransacao} pts)");
                    }
                }

                // Cálculo do Índice de Saúde com cast (double) e proteção contra divisão por zero (RF05)
                int pontuacaoMaxima = conta.Extrato.Count * 10;
                double indiceSaude = 0.0;

                if (pontuacaoMaxima > 0)
                {
                    indiceSaude = ((double)pontuacaoObtida / pontuacaoMaxima) * 100.0;
                }

                // Classificação da Conta e Ação Corporativa (RF06)
                string classificacao = "";
                string acaoCorporativa = "";

                if (indiceSaude >= 90.0)
                {
                    classificacao = "CONTA SAUDÁVEL";
                    acaoCorporativa = "Oferecer investimentos e avaliar aumento de limite.";
                }
                else if (indiceSaude >= 60.0)
                {
                    classificacao = "CONTA EM ATENÇÃO";
                    acaoCorporativa = "Contato da gerência para orientação financeira e revisão de tarifas.";
                }
                else
                {
                    classificacao = "CONTA EM RISCO";
                    acaoCorporativa = "Bloquear aumento de limite e abrir análise de crédito.";
                }

                Console.WriteLine("\n> RESUMO DA PONTUAÇÃO:");
                Console.WriteLine($"  - Pontuação Atingida: {pontuacaoObtida} de {pontuacaoMaxima} pontos possíveis");
                Console.WriteLine($"  - Índice de Saúde: {indiceSaude.ToString("F1", culturaBr)}%");
                Console.WriteLine($"  - Classificação Final: [ {classificacao} ]");

                // Relatório de Pendências e Recomendações da Gerência (RF07 e RF08)
                Console.WriteLine("\n> RELATÓRIO DE PENDÊNCIAS E RECOMENDAÇÕES DA GERÊNCIA:");
                Console.WriteLine($"  Diretriz Corporativa: {acaoCorporativa}");

                if (itensCriticos.Count == 0 && itensAtencao.Count == 0)
                {
                    Console.WriteLine("  🟢 Nenhuma pendência identificada. Oferecer produtos de investimento ao cliente.");
                }
                else
                {
                    if (itensCriticos.Count > 0)
                    {
                        Console.WriteLine("\n  🔴 ITENS CRÍTICOS (TARIFAS):");
                        foreach (Transacao tarifa in itensCriticos)
                        {
                            Console.WriteLine($"    - {tarifa.Descricao} ({tarifa.Valor.ToString("C2", culturaBr)}): Avaliar isenção ou migração para pacote de serviços.");
                        }
                    }

                    if (itensAtencao.Count > 0)
                    {
                        Console.WriteLine("\n  🟡 ITENS DE ATENÇÃO (SAQUES):");
                        foreach (Transacao saque in itensAtencao)
                        {
                            if (conta.Saldo < 0)
                            {
                                Console.WriteLine($"    - Saque de {saque.Valor.ToString("C2", culturaBr)}: Conta usando limite do cheque especial. Entrar em contato com o cliente.");
                            }
                            else
                            {
                                Console.WriteLine($"    - Saque de {saque.Valor.ToString("C2", culturaBr)}: Acompanhar frequência de retiradas e sugerir reserva financeira.");
                            }
                        }
                    }
                }

                Console.WriteLine("--------------------------------------------------------------------\n");
            }

            Console.WriteLine("====================================================================");
            Console.WriteLine("        FIM DO PROCESSAMENTO DE CONTAS");
            Console.WriteLine("====================================================================");
        }
    }
}