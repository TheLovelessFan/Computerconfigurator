using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class Grafikkarte
    {

        private string _name;
        private uint _tdp;
        private double _prize;
        private int _pcie;

        public Grafikkarte(string name,double prize,int pcie, uint tdp )
        {
            Name = name;
            Tdp = tdp;
            Prize = prize;
            Pcie = pcie;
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

        public int Pcie
        {
            get
            {
                return _pcie;
            }

            set
            {
                if (Mainboard.Erlaubtepciegens.Contains(value))
                {
                    _pcie = value;
                }
                else 
                {
                    throw new Exception("Bitte Passende Generation angeben! (3, 4 oder 5)");
                }
            }
        }
    }
}
