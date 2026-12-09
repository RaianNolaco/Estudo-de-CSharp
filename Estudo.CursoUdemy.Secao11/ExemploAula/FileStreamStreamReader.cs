using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao11.ExemploAula
{
    public static class FileStreamStreamReader
    {
        public static void executar()
        {
            string path = @"c:\temp\file1.txt";
            FileStream fs = null;
            StreamReader sr = null;
            try
            {
                // FileStream abre o arquivo como um fluxo de bytes. StreamReader interpreta os bytes como texto.
                fs = new FileStream(path, FileMode.Open); // File.OpenRead(path);
                sr = new StreamReader(fs);
                // ReadLine lê só a primeira linha e devolve null se o arquivo estiver vazio.
                string line = sr.ReadLine();
                Console.WriteLine(line);
            }
            // O catch mostra a mensagem de falhas de entrada e saída, como arquivo ausente.
            catch (IOException e)
            {
                Console.WriteLine("An error occurred");
                Console.WriteLine(e.Message);
            }
            // O finally fecha os recursos que chegaram a ser abertos, inclusive se a leitura falhar.
            finally
            {
                if (sr != null) sr.Close();
                if (fs != null) fs.Close();
            }
        }
    }
}
