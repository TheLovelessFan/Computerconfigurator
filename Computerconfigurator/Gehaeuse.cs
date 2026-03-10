using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class Gehaeuse
    {
        private string _name;
        private string _msize;
        private double _prize;

        public Gehaeuse(string name, string msize, double prize)
        {
            Name = name;
            Msize = msize;
            Prize = prize;
        }

        public string Name
        {
            get
            {
                return _name;
            }

            set
            {
                _name = value;
            }
        }

        public string Msize
        {
            get
            {
                return _msize;
            }

            set
            {
                if (Mainboard.Erlaubtegroessen.Contains(value))
                { _msize = value; }
                else
                {
                    throw new Exception("Ungültige Größe! Bitte ATX, mATX, EATX oder ITX eingeben!");

                }
            }
        }

        public double Prize
        {
            get
            {
                return _prize;
            }

            set
            {
                _prize = value;
            }
        }
        public int MsizeInt
        {

            get

            {
                string size = _msize;
                int sizeINT;

                if (size == "ATX")
                {
                    sizeINT = 3;
                }
                else if (size == "Micro-ATX")
                { sizeINT = 2; }
                else if (size == "Mini-ITX")
                { sizeINT = 1; }
                else
                { sizeINT = 4; }
                return sizeINT;


            }
        }
    }
}
