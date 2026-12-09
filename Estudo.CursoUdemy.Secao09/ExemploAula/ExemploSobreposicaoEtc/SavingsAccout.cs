using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao10.ExemploAula.ExemploSobreposicaoEtc
{
    public class SavingsAccout : Account
    {

        public double InterestRate { get; set; }

        public SavingsAccout()
        {
        }

        public SavingsAccout(int number, string holder, double balance, double interestRate)
            :base(number,holder,balance)
        {
            InterestRate = interestRate;
        }

        public void UpDateBalance()
        {
            Balance += Balance * InterestRate;
        }

        // override fornece uma implementação de saque específica para SavingsAccout.
        public override void Withdraw(double amount)
        {
            // A poupança reaproveita o saque da conta base e depois desconta mais 2.
            base.Withdraw(amount);
            Balance -= 2;
        }

    }
}
