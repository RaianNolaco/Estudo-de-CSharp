using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao15.ExemploAula.DelegateAula
{
    // O delegate aceita métodos com dois argumentos double e retorno double.
    delegate double BinaryNumericOperation(double n1, double n2);

    public static class DelegateAula
    {
        public static void executar()
        {
            double a = 10;
            double b = 12;

            var calc = new CalculationService();

            // Max é um método estático. Min é associado a uma instância de CalculationService.
            BinaryNumericOperation op = CalculationService.Max;
            BinaryNumericOperation op3 = calc.Min;
            // BinaryNumericOperation op = new BinaryNumericOperation(CalculationService.Max);
            //BinaryNumericOperation op2 = ;


            //double result = CalculationService.Square(a);
            // A chamada pelo delegate executa o método Max associado à variável op.
            double result = op(a,b);
            //double result = op.Invoke(a,b);
            Console.WriteLine(result);
        }
    }
}
