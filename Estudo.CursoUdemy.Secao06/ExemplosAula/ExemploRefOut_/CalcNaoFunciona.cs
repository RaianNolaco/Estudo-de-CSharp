namespace Estudo.CursoUdemy.Secao6.ExemplosAula.ExemploRefOut_
{
    static class CalcNaoFunciona
    {
        // Atribuir a x só muda a cópia local recebida pelo método.
        public static void Triple(int x)
        {
             x = x * 3;
        }

    }
}
