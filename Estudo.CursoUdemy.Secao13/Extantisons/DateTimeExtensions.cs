using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Estudo.CursoUdemy.Secao13.Extantisons
{
    public static class DateTimeExtensions
    {
        // O parâmetro this DateTime permite usar o método como extensão de DateTime.
        public static string ElapsedTime(this DateTime obj)
        {
            TimeSpan duration = DateTime.Now.Subtract(obj);

            // Para durações abaixo de 24 horas, o resultado é exibido em horas. As demais usam dias.
            if(duration.TotalHours < 24.0)
                return duration.TotalHours.ToString("F1", CultureInfo.InvariantCulture) + " hours";

            return duration.TotalDays.ToString("F1", CultureInfo.InvariantCulture) + " days";
        }
    }
}
