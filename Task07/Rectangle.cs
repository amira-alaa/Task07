using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task07
{
    internal class Rectangle
    {
        #region Properties
        public int Width { get; set; }
        public int Height { get; set; }

        #endregion

        #region Constructors
        public Rectangle()
        {
            Width = 0;
            Height = 0;
        }

        public Rectangle(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public Rectangle(int val)
        {
            Width = Height = val;
        }

        #endregion

        #region Display Method
        public override string ToString()
        {
            return $"Width = {Width}, Height = {Height}";

        }
        #endregion


    }
}
