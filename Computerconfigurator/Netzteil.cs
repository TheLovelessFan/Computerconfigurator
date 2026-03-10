using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Computerconfigurator;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Computerconfigurator
{
    internal class Netzteil
    {

        private string _name;
        private double _prize;
        private uint _power;
        

        public Netzteil(string name, double prize, uint power)
        {
            Name = name;
            Prize = prize;
            Power = power;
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

        public uint Power
        {
            get
            {
                return _power;
            }

            set
            {
                _power = value;
            }
        }


    }
}

