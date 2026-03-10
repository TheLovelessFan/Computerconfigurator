using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class Mainboard
    {
        private string _name;
        private string _msize;
        private string _socket;
        private int _pcie;
        private int _sata;
        private int _m2;
        private int _ram;
        private uint _tdp;
        private double _prize;
        private static string[] _erlaubtegroessen = ["ATX", "Micro-ATX", "Mini-ITX", "eATX"];
        private static string[] _erlaubtesockel = ["AM4", "AM5", "LGA 1700", "LGA 1851"];
        private static int[] _erlaubtepciegens = [3, 4, 5];
        private static int[] _ramgen = [3, 4, 5];



        public static int[] Ramgen
        {
            get
            {
                return _ramgen;
            }
        }
        public static int[] Erlaubtepciegens
        {
            get
            {
                return _erlaubtepciegens;
            }
        }
        public static string[] Erlaubtesockel
        {
            get
            {
                return _erlaubtesockel;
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
        public static string[] Erlaubtegroessen
        {
            get
            {
                return _erlaubtegroessen;
            }

        }
        public Mainboard(string name, string msize, double prize, string socket, int pcie, int ram, int alt, int sata, int m2, uint tdp)
        {
            Name = name;
            Msize = msize;
            Socket = socket;
            Pcie = pcie;
            Sata = sata;
            M2 = m2;
            Ram = ram;
            Tdp = tdp;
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
                if (_erlaubtegroessen.Contains(value))
                { _msize = value; }
                else
                {
                    throw new Exception("Ungültige Größe! Bitte ATX, mATX, EATX oder ITX eingeben!");

                }
            }
        }

        public string Socket
        {
            get
            {
                return _socket;
            }

            set
            {
                if (_erlaubtesockel.Contains(value))
                { _socket = value; }
                else
                {
                    throw new Exception("Bitte Gültigen Sockel angeben! (AM4 , AM5, LGA1700, LGA1800");
                }



            }
        }

        public int Pcie
        {
            get
            {
                return _pcie;
            }

            set
            {
                if (_erlaubtepciegens.Contains(value))
                { _pcie = value; }
                else
                {
                    throw new Exception(
                        "Bitte Passende Generation angeben! (3, 4 oder 5)");
                }
            }
        }

        public int Sata
        {
            get
            {
                return _sata;
            }

            set
            {
                _sata = value;
            }
        }

        public int M2
        {
            get
            {
                return _m2;
            }

            set
            {
                _m2 = value;
            }
        }

        public int Ram
        {
            get
            {
                return _ram;
            }

            set
            {
                if (_ramgen.Contains(value))
                { _ram = value; }
                else { throw new Exception("Bitte Passende Generation angeben! (3, 4 oder 5)"); }
            }
        }

        public uint Tdp
        {
            get
            {
                return _tdp;
            }

            set
            {
                _tdp = value;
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
    }
}
