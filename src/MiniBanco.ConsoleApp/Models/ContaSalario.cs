using MiniBanco.ConsoleApp.Exceptions;

namespace MiniBanco.ConsoleApp.Models
{
    public class ContaSalario : Conta
    {
        public string Empregador { get; }
        public int LimiteSaquesMensais { get; }
        private int _saquesRealizadosNoMes;

        public ContaSalario(string titular, int numero, decimal saldoInicial, string empregador, int limiteSaquesMensais)
            : base(titular, numero, saldoInicial)
        {
            if (string.IsNullOrWhiteSpace(empregador))
            {
                throw new ArgumentException("O nome do empregador não pode ser vazio.");
            }

            if (limiteSaquesMensais < 0)
            {
                throw new ArgumentException("O limite de saques mensais não pode ser negativo.");
            }

            this.Empregador = empregador;
            this.LimiteSaquesMensais = limiteSaquesMensais;
            this._saquesRealizadosNoMes = 0;
        }

        public override void Sacar(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("O valor do saque deve ser maior que zero.");
            }

            bool excedeuLimite = (this._saquesRealizadosNoMes + 1) > this.LimiteSaquesMensais;
            decimal tarifa = excedeuLimite ? 5.00m : 0m;

            if (valor + tarifa > this.Saldo)
            {
                throw new SaldoInsuficienteException("Saldo insuficiente para realizar o saque e cobrir eventuais tarifas.");
            }

            this.Saldo -= valor;
            RegistrarTransacao("Saque", "Saque", valor);
            this._saquesRealizadosNoMes++;

            if (excedeuLimite)
            {
                this.Saldo -= tarifa;
                RegistrarTransacao("Tarifa excedente de saque", "Tarifa", tarifa);
            }
        }

        public override void AplicarFechamentoMensal()
        {
            this._saquesRealizadosNoMes = 0;
        }
    }
}