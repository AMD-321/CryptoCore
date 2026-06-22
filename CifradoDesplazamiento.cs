using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text;

namespace CryptoCore
{
    public class CifradoDesplazamiento : Mensaje
    {
        public int ClaveNumerica { get; set; }

        public CifradoDesplazamiento(string textoOriginal, int claveNumerica)
            : base(textoOriginal)
        {
            ClaveNumerica = claveNumerica;
        }

        public override string Cifrar()
        {
            StringBuilder resultado = new StringBuilder();

            foreach (char c in TextoOriginal)
            {
                if (char.IsLetter(c))
                {
                    char baseLetra = char.IsUpper(c) ? 'A' : 'a';

                    char letraCifrada = (char)
                        ((c - baseLetra + ClaveNumerica) % 26 + baseLetra);

                    resultado.Append(letraCifrada);
                }
                else
                {
                    resultado.Append(c);
                }
            }

            return resultado.ToString();
        }
    }
}