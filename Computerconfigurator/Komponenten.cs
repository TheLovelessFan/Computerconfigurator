using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class Komponenten
    {

        public static List<string> LadeKomponenten(string dateiPfad)
        {
            List<string> komponents = new List<string>();

                using (StreamReader sr = new StreamReader(dateiPfad))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        komponents.Add(line);

                    }
                }
            return komponents;
        }
    }
}
