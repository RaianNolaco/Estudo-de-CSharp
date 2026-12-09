namespace Estudo.CursoUdemy.Secao10.ExemploAula.ExemploSobreposicaoEtc
{
    internal class BusinessAccount : Account
    {

        public double LoanLimit { get; set; }

        public BusinessAccount()
        {
        }

        public BusinessAccount(int number, string holder, double balance, double loanLimit) 
            : base(number, holder, balance) 
        {
            LoanLimit = loanLimit;
        }
        
        // O empréstimo pertence à conta empresarial. O saque desta classe é herdado de Account.
        public void loan(double amount)
        {
            if (amount <= LoanLimit)
                Balance += amount;
            else
                Console.WriteLine("Limite indisponivel");

        }

    }
}
