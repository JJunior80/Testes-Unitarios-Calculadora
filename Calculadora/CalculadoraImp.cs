using System;
using System.Collections.Generic;

namespace Calculadora.Services  // O teste procura por ESTE namespace
{
    public class CalculadoraImp // O teste procura por ESTA classe
    {
        private List<string> listaHistorico;
        private string data;

        public CalculadoraImp(string data)
        {
            listaHistorico = new List<string>();
            this.data = data;
        }

        public int Somar(int val1, int val2)
        {
            int res = val1 + val2;
            listaHistorico.Insert(0, "Res: " + res + " - data: " + data);
            return res;
        }

        public int Subtrair(int val1, int val2)
        {
            int res = val1 - val2;
            listaHistorico.Insert(0, "Res: " + res + " - data: " + data);
            return res;
        }

        public int Multiplicar(int val1, int val2)
        {
            int res = val1 * val2;
            listaHistorico.Insert(0, "Res: " + res + " - data: " + data);
            return res;
        }

        public int Dividir(int val1, int val2)
        {
            if (val2 == 0)
            {
                throw new DivideByZeroException();
            }
            int res = val1 / val2;
            listaHistorico.Insert(0, "Res: " + res + " - data: " + data);
            return res;
        }

        public List<string> Historico()
        {
            if (listaHistorico.Count > 3)
            {
                listaHistorico.RemoveRange(3, listaHistorico.Count - 3);
            }
            return listaHistorico;
        }
    }
}