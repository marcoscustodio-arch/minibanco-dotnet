using MiniBanco.ConsoleApp.Exceptions;

namespace MiniBanco.ConsoleApp.Models
{
    public abstract class Conta
    {
        public string Titular { get; }
        public int Numero { get; }
        public decimal Saldo { get; protected set; }
        public List<Transacao> Extrato { get; }

        public Conta(string titular, int numero, decimal saldoInicial)
        {
            if (string.IsNullOrWhiteSpace(titular))
            {
                throw new ArgumentException("O nome do titular não pode ser vazio.");
            }

            if (numero <= 0)
            {
                throw new ArgumentException("O número da conta deve ser maior que zero.");
            }

            if (saldoInicial < 0)
            {
                throw new ArgumentException("O saldo inicial não pode ser negativo.");
            }

            this.Titular = titular;
            this.Numero = numero;
            this.Saldo = saldoInicial;
            this.Extrato = new List<Transacao>();
        }

        protected void RegistrarTransacao(string descricao, string tipo, decimal valor)
        {
            Transacao novaTransacao = new Transacao(descricao, tipo, valor);
            this.Extrato.Add(novaTransacao);
        }

        public void Depositar(decimal valor, string descricao = "Depósito")
        {
            RegistrarTransacao(descricao, "Deposito", valor);
            this.Saldo += valor;
        }

        public virtual void Sacar(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("O valor do saque deve ser maior que zero.");
            }

            if (valor > this.Saldo)
            {
                throw new SaldoInsuficienteException("Saldo insuficiente para realizar o saque.");
            }

            this.Saldo -= valor;
            RegistrarTransacao("Saque", "Saque", valor);
        }

        public virtual void AplicarFechamentoMensal()
        {
            // Cada subclasse sobrescreverá este método com sua regra específica.
        }
    }
}