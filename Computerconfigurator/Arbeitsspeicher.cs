using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class Arbeitsspeicher
    {

        private string _name;
        private int _ram;
        private double _prize;

        public Arbeitsspeicher(string name,  double prize,int ram)
        {
            Name = name;
            Ram = ram;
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

        public int Ram
        {
            get
            {
                return _ram;
            }

            set
            {
                if (Mainboard.Ramgen.Contains(value))
                {
                    _ram = value;
                }
                else
                {
                    throw new Exception("Bitte Passende Generation angeben! (3, 4 oder 5)");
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
    }
}
