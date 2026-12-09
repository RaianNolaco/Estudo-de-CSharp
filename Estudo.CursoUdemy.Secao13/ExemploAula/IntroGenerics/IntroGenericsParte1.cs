using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao13.ExemploAula.IntroGenerics
{
    public static class IntroGenericsParte1
    {
        public static void executar()
        {
            // O argumento de tipo int define quais valores esta instância aceita.
            PrintServiceGeneric<int> print = new PrintServiceGeneric<int>();

            Console.Write("How many values? ");
            int qntValues = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < qntValues; i++) {
                int value = Convert.ToInt32(Console.ReadLine());
                print.addValue(value);
            }

            print.print();
            print.first();

            // A mesma classe é usada com um vetor de strings nesta instância.
            PrintServiceGeneric<string> printString = new PrintServiceGeneric<string>();

            Console.Write("How many values? ");
            int qntValues2 = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < qntValues; i++) {
                // Este laço usa qntValues da primeira leitura, embora o programa peça uma segunda quantidade.
                string value = Console.ReadLine();
                printString.addValue(value);
            }

            printString.print();
            printString.first();

            print.dataType(); 
            printString.dataType();
        }
    }
}
