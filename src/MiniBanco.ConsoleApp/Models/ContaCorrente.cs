using MiniBanco.ConsoleApp.Exceptions;

namespace MiniBanco.ConsoleApp.Models
{
    public class ContaCorrente : Conta
    {
        public decimal LimiteChequeEspecial { get; }

        public ContaCorrente(string titular, int numero, decimal saldoInicial, decimal limiteChequeEspecial)
            : base(titular, numero, saldoInicial)
        {
            if (limiteChequeEspecial < 0)
            {
                throw new ArgumentException("O limite de cheque especial não pode ser negativo.");
            }

            this.LimiteChequeEspecial = limiteChequeEspecial;
        }

        public override void Sacar(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("O valor do saque deve ser maior que zero.");
            }

            if (valor > this.Saldo + this.LimiteChequeEspecial)
            {
                throw new SaldoInsuficienteException("Saldo e limite de cheque especial insuficientes para o saque.");
            }

            this.Saldo -= valor;
            RegistrarTransacao("Saque", "Saque", valor);
        }

        public override void AplicarFechamentoMensal()
        {
            decimal tarifa = 10.00m;
            this.Saldo -= tarifa;
            RegistrarTransacao("Tarifa de manutenção", "Tarifa", tarifa);
        }
    }
}