using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Task07
{
    internal class Complex
    {
        #region Properties
        public int Real { get; set; }
        public int Imaginary { get; set; }
        #endregion

        #region Overloading Methods
        public static Complex operator +(Complex left, Complex right)
        {
            return new Complex()
            {
                Real = (left?.Real ?? 0 ) + (right?.Real ?? 0),
                Imaginary = (left?.Imaginary ?? 0) + (right?.Imaginary ?? 0)
            };
        }

        public static Complex operator -(Complex left, Complex right)
        {
            return new Complex()
            {
                Real = (left?.Real ?? 0) - (right?.Real ?? 0),
                Imaginary = (left?.Imaginary ?? 0) - (right?.Imaginary ?? 0)
            };
        }
        #endregion

        #region Display Method
        public override string ToString()
        {
            return $"Complex Number = {Real} + {Imaginary}i .";
        }
        #endregion

    }
}
