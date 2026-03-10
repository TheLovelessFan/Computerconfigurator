using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class Computer
    {
        Festplatte _harddrive;
        Prozessor _prozessor;
        Arbeitsspeicher _arbeitsspeicher;
        Netzteil _netzteil;
        Grafikkarte _grafikkarte;
        Mainboard _mainboard;
        Gehaeuse _gehäuse;
         
        public Computer()
        {

        }

        internal Festplatte Harddrive
        {
            get
            {
                return _harddrive;
            }

            set
            {
                if (value == null)
                    _harddrive = null;
                else if (_mainboard != null)
                {
                    if (_mainboard.M2 > 0 && value.Kind == "M2")
                    {
                        _harddrive = value;
                    }
                    else if (_mainboard.Sata > 0 && value.Kind == "SATA")
                    {
                        _harddrive = value;
                    }
                    else
                    {
                        throw new Exception("Falsche Festplattenart oder keine Festplatte angegeben!");
                    }
                }
                else
                {
                    throw new Exception("Bitte zuerst ein Mainboard angeben");
                }
            }

        }

        internal Prozessor Prozessor
        {
            get
            {

                return _prozessor;
            }

            set
            {
                if (Mainboard == null)
                    throw new Exception("Bitte zuerst ein Mainboard angeben");

                if (value != null)
                {
                    if (value.Socket == Mainboard.Socket)
                        _prozessor = value;
                    else
                        throw new Exception($"CPU passt nicht! Sockel {Mainboard.Socket}  benötigt!");
                }
                else
                    _prozessor = null;


            }
        }

        internal Arbeitsspeicher Arbeitsspeicher
        {
            get
            {
                return _arbeitsspeicher;
            }

            set
            {
                if (Mainboard == null)
                    throw new Exception("Bitte zuerst ein Mainboard angeben");

                if (value != null)
                {
                    if (value.Ram == Mainboard.Ram)
                        _arbeitsspeicher = value;
                    else
                        throw new Exception($"RAM passt nicht! {Mainboard.Ram} Generation benötigt!");

                }
                else
                    _arbeitsspeicher = null;


            }
        }
        internal Netzteil Netzteil
        {
            get
            {
                return _netzteil;
            }

            set
            {
                _netzteil = value;
            }
        }

        internal Grafikkarte Grafikkarte
        {
            get
            {
                return _grafikkarte;
            }

            set
            {
                if (value == null)
                    _grafikkarte = null;
                else if (_mainboard != null)
                {
                    if (_mainboard.Pcie == value.Pcie && value != null)
                        _grafikkarte = value;
                    else
                        throw new Exception($"Bitte auf die PCIE-Generation achten! {_mainboard.Pcie}");
                }
                else
                    throw new Exception("Bitte zuerst ein Mainboard angeben");

            }

        }

        internal Mainboard Mainboard
        {
            get
            {
                return _mainboard;
            }

            set
            {
                if (value != null)
                {
                    if (Gehäuse != null && Gehäuse.MsizeInt < value.MsizeInt)
                    {
                        throw new Exception($"Mainboardgröße unpassend für Computer.\nErwartete Größe: {Gehäuse.Msize}");
                    }

                    if (Grafikkarte != null && Grafikkarte.Pcie != value.Pcie)
                    {
                        throw new Exception($"Mainboard unpassend für Computer.\nErwartete PCIE Gen: {Grafikkarte.Pcie}");
                    }

                    if (Arbeitsspeicher != null && Arbeitsspeicher.Ram != value.Ram)
                    {
                        throw new Exception($"Mainboard unpassend für Computer.\nErwartete RAM Gen: {Arbeitsspeicher.Ram}");
                    }

                    if (Prozessor != null && Prozessor.Socket != value.Socket)
                    {
                        throw new Exception($"Mainboard unpassend für Computer.\nErwarteter Sockel: {Prozessor.Socket}");
                    }
                }

                _mainboard = value;

            }

        }



        internal Gehaeuse Gehäuse
        {
            get
            {
                return _gehäuse;
            }

            set
            {
                if (value == null)
                { _gehäuse = null; }
                else if (_mainboard == null)
                    throw new Exception("Bitte zuerst ein Mainboard angeben");
                if (value.MsizeInt >= Mainboard.MsizeInt)
                    _gehäuse = value;
                else throw new Exception($"Bitte auf die Mainboardgröße achten! {Mainboard.Msize} benötigt!");
            }
        }

        public bool Anmachen()
        {
            bool enoughpower;

            if (_mainboard == null)
            { throw new Exception("SCHEISS MAINBOARD(NE) VERGESSNE"); }
            if (_grafikkarte == null)
            { throw new Exception("SCHEISS GRAFIKARTNE VERGESSNE"); }
            if (_arbeitsspeicher == null)
            { throw new Exception("SCHEISS ARBEITSSPEICHER(NE) VERGESSNE"); }
            if (_gehäuse == null)
            { throw new Exception("SCHEISS GEHÄUSNE VERGESSNE"); }
            if (_harddrive == null)
            { throw new Exception("SCHEISS FESTPLATTNE VERGESSNE"); }
            if (_prozessor == null)
            { throw new Exception("SCHEISS PROZESSOR(NE) VERGESSNE"); }
            if (_netzteil == null)
            { throw new Exception("SCHEISS NETZTEIL(NE) VERGESSNE"); }


            uint powerdraw = _mainboard.Tdp + _grafikkarte.Tdp + _prozessor.Tdp;

            if (powerdraw < _netzteil.Power)
            {

                enoughpower = true;

            }
            else
            {
                enoughpower = false;

            }
            return enoughpower;
        }
        public double PreisBerechnen()
        {
            double preis = 0;
            preis += _arbeitsspeicher?.Prize??0;
            preis += _gehäuse?.Prize??0;
            preis += _harddrive?.Prize??0;
            preis += _prozessor?.Prize??0;
            preis += _grafikkarte?.Prize??0;
            preis += _mainboard?.Prize??0;
            preis += _netzteil?.Prize??0;

            return preis;

        }
        public string Anzeigen()
        {

            //? ----> vielleicht null ?? -----> Wenn Null dann
            string alleKomponenten = (_mainboard?.Name ?? "Kein Mainboard") + "\n";  
            alleKomponenten += (_grafikkarte?.Name ?? "Keine Grafikkarte") + "\n";
            alleKomponenten += (_harddrive?.Name ?? "Keine Festplatte") + "\n";
            alleKomponenten += (_arbeitsspeicher?.Name ?? "Kein Arbeitsspeicher") + "\n";
            alleKomponenten += (_netzteil?.Name ?? "Kein Netzteil") + "\n";
            alleKomponenten += (_prozessor?.Name ?? "Kein Prozessor") + "\n";
            alleKomponenten += (_gehäuse?.Name ?? "Kein Gehäuse") + "\n";
            

            return alleKomponenten;




        }


    }
}

