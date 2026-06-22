using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace CryptoCore
{
    public class Mensaje
    {
        private string _textoOriginal;

        public string TextoOriginal
        {
            get { return _textoOriginal; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value) &&
                    Regex.IsMatch(value, "^[a-zA-Z0-9 ]+$"))
                {
                    _textoOriginal = value;
                }
                else
                {
                    _textoOriginal = "MensajeInvalido";
                }
            }
        }

        public Mensaje(string textoOriginal)
        {
            TextoOriginal = textoOriginal;
        }

        public virtual string Cifrar()
        {
            return TextoOriginal;
        }
    }
}