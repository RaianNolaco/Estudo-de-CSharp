namespace Estudo.CursoUdemy.Secao10.ExemploAula.ExemploHeranca
{
    internal class BusinessAccount : Account
    {

        public double LoanLimit { get; set; }

        public BusinessAccount()
        {
        }

        // O construtor chama base para inicializar os dados herdados da conta.
        public BusinessAccount(int number, string holder, double balance, double loanLimit) 
            : base(number, holder, balance) 
        {
            LoanLimit = loanLimit;
        }
        
        // A conta empresarial acrescenta a operação de empréstimo limitada por LoanLimit.
        public void loan(double amount)
        {
            if (amount <= LoanLimit)
                Balance += amount;
            else
                Console.WriteLine("Limite indisponivel");

        }
    }
}
