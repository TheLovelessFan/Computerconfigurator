using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class Festplatte
    {

        private string _name;
        private string _kind;
        private int _capacity;
        private double _prize;

        public Festplatte(string name, string kind,double prize, int capacity )
        {
            Name = name;
            Kind = kind;
            Capacity = capacity;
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

        public string Kind
        {
            get
            {
                return _kind;
            }

            set
            {
                if (value == "M2" || value == "SATA")
                {
                    _kind = value;
                }
                else { throw new Exception("Bitte passende Festplattenart angeben! (M2 oder SATA"); }
            }
        }

        public int Capacity
        {
            get
            {
                return _capacity;
            }

            set
            {
                if (value == 128 || value == 256 || value == 512 || value == 1024 || value == 2048)
                {
                    _capacity = value;
                }
                else
                { throw new Exception("Bitte Gültige Größe eingeben! Angabe in GB! (250, 500, 1000, 2000 "); }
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
