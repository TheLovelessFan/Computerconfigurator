using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class Prozessor
    {

        private string _name;
        private string _socket;
        private uint _tdp;
        private double _prize;


        public Prozessor(string name, double prize, string socket, uint tdp)
        {
            Name = name;
            Socket = socket;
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

        public string Socket
        {
            get
            {
                return _socket;
            }

            set
            {
                if (Mainboard.Erlaubtesockel.Contains(value))
                {
                    _socket = value;
                }
                else 
                {
                    throw new Exception("Bitte Gültigen Sockel angeben! (AM4 , AM5, LGA1700, LGA1800");
                }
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
