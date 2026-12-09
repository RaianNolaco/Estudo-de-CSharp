using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao13.Extantisons
{
    public static class StringExtensions
    {
        // O parâmetro this string permite chamar Cut diretamente sobre uma string.
        public static string Cut(this string obj, int count)
        {
            // Textos dentro do limite são devolvidos inteiros. Os demais são cortados e ganham reticências.
            if(obj.Length <= count)
                return obj;

            return obj.Substring(0, count) + "...";
        }
    }
}
