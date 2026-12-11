# MiniBanco .NET - Motor de Gestão de Contas Bancárias

**Desenvolvedor(a):** [Seu Nome Completo]  
**Curso / Módulo:** Desenvolvedor Back-End .NET [T2] - Módulo 2 (Semana 07)  
**Vídeo de Apresentação:** [Cole aqui o link do Google Drive ou YouTube após gravar]

---

## 1. Objetivo do Projeto
O **MiniBanco.ConsoleApp** é uma aplicação de console desenvolvida em C# (.NET) que simula o motor de processamento de um banco digital. O sistema gerencia diferentes tipos de contas bancárias, registra movimentações financeiras, aplica regras específicas de fechamento mensal e calcula o índice de saúde financeira de cada conta para orientar ações da gerência.

## 2. Funcionalidades
- **Abertura de Contas:** Cadastro de Conta Corrente, Conta Poupança e Conta Salário com validação de dados e bloqueio de números de conta duplicados.
- **Movimentações Financeiras:** Registro de depósitos e saques respeitando as regras e limites de cada modalidade de conta.
- **Fechamento Mensal (Polimorfismo):** Aplicação automática de tarifa de manutenção (Conta Corrente), rendimento mensal (Conta Poupança) ou zeragem do contador de saques (Conta Salário).
- **Motor de Análise e Relatório:** Cálculo da pontuação por transação, índice de saúde (%), classificação do cliente (*Saudável*, *Em Atenção* ou *Em Risco*) e listagem de pendências críticas e recomendações para a gerência.
- **Tratamento de Exceções:** Proteção contra entradas inválidas (`FormatException`), regras de negócio violadas (`ArgumentException`) e saldo insuficiente (`SaldoInsuficienteException`).

## 3. Regras de Negócio Implementadas
- **Conta Corrente:** Permite saque utilizando saldo + limite de cheque especial; cobra tarifa fixa de R$ 10,00 no fechamento mensal.
- **Conta Poupança:** Possui taxa de rendimento mensal (%) e dia de aniversário; credita rendimento proporcional ao saldo positivo no fechamento mensal.
- **Conta Salário:** Possui empregador e limite gratuito de saques mensais; cobra tarifa de R$ 5,00 por saque excedente e zera a contagem no fechamento mensal.
- **Pontuação:** Depósito = 10 pts | Saque = 5 pts | Tarifa = 0 pts.
- **Classificação:** 90% a 100% (*Conta Saudável*) | 60% a 89% (*Conta em Atenção*) | 0% a 59% (*Conta em Risco*).

## 4. Estrutura da Solução
```text
minibanco-dotnet/
├── src/
│   └── MiniBanco.ConsoleApp/
│       ├── Exceptions/
│       │   └── SaldoInsuficienteException.cs
│       ├── Models/
│       │   ├── Conta.cs
│       │   ├── ContaCorrente.cs
│       │   ├── ContaPoupanca.cs
│       │   ├── ContaSalario.cs
│       │   └── Transacao.cs
│       ├── Services/
│       │   └── MotorAnalise.cs
│       ├── MiniBanco.ConsoleApp.csproj
│       └── Program.cs
├── .gitignore
└── README.md
```

## 5. Como Executar o Projeto
**Pré-requisitos:** Ter o [.NET SDK](https://dotnet.microsoft.com/download) instalado na máquina.

1. Clone este repositório:
   ```bash
   git clone [https://github.com/SEU-USUARIO/minibanco-dotnet.git](https://github.com/SEU-USUARIO/minibanco-dotnet.git)
   ```
2. Acesse a pasta do projeto:
   ```bash
   cd minibanco-dotnet
   ```
3. Execute a aplicação via terminal:
   ```bash
   dotnet run --project src/MiniBanco.ConsoleApp
   ```

## 6. Limitações e Melhorias Futuras
- **Persistência em Memória:** Os dados das contas e transações ficam armazenados apenas na memória (`List<T>`) durante a execução e são apagados ao encerrar o programa. Como melhoria futura, pode-se implementar gravação em arquivos JSON/CSV ou integração com banco de dados relacional.
- **Transferências entre Contas:** Atualmente as movimentações são individuais (depósito e saque); uma evolução natural é adicionar transferências diretas entre duas contas cadastradas.