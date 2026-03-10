using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Diagnostics;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class Menü
    {
        private static Computer _pc = new Computer();

        public static void Interface()
        {
            int auswahl = 0;

            while (auswahl != 9)
            {
                Console.Clear();
                Console.OutputEncoding = Encoding.UTF8;
                Console.WriteLine("PC-Konfigurator");
                Console.WriteLine();
                Console.WriteLine("1. Komponenten auswählen");
                Console.WriteLine("2. PC Anschalten");
                Console.WriteLine("3. Ausgewählte Komponenten anzeigen");
                Console.WriteLine("4. Preis Berechnen");
                Console.WriteLine("5. Komponenten ändern");
                Console.WriteLine();
                Console.WriteLine("9. Programm beenden");
                Console.WriteLine();
                auswahl = Helfer.Help.EingabeInt("Bitte wählen sie eine Option:");
                Console.Clear();

                switch (auswahl)
                {
                    case 1:
                        ChooseMOBO();
                        Console.Clear();
                        ChoosePSU();
                        Console.Clear();
                        ChooseCASE();
                        Console.Clear();
                        ChooseCPU();
                        Console.Clear();
                        ChooseDRIVE();
                        Console.Clear();
                        ChooseRAM();
                        Console.Clear();
                        ChooseGPU();
                        Console.Clear();
                        break;
                    case 2:
                        Anmachen();

                        break;
                    case 3:
                        Console.WriteLine(_pc.Anzeigen());
                        Console.ReadKey();
                        break;

                    case 4:
                        Console.WriteLine($"Der Gesamtpreis beträgt: {_pc.PreisBerechnen()} €");
                        Console.ReadKey();
                        break;

                    case 5:
                        ChooseCOMP();
                        break;

                    case 6:
                        Auflisten();
                        Console.ReadKey();
                        break;
                }



            }
        }

        static void Anmachen()
        {
            try
            {
                if (_pc.Anmachen() == true)
                {
                    Console.WriteLine("PC startet");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("Netzteil ist zu schwach!");
                    Console.ReadKey();
                }
            }
            catch
            {

                Console.WriteLine("Eine oder mehrere Komponenten Fehlen!");
                Console.WriteLine();
                Console.WriteLine(_pc.Anzeigen());
                Console.ReadKey();
            }
        }
        static void ChoosePSU()
        {

            int what = 0;
            Console.WriteLine($"{"Nummer",10} | {"Name",-50} | {"Preis",10} | {"Watt",4}");
            for (int i = 0; i < 92; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();
            for (int i = 0; i < TestDaten.Netzteile.Length; i++)
            {
                Netzteil p = TestDaten.Netzteile[i];
                Console.WriteLine($"{i + 1,10} | {p.Name,-50} | {p.Prize + "€",10} | {p.Power,-4}");
            }
            Console.WriteLine();
            what = Helfer.Help.EingabeInt("Bitte wählen sie das Netzteil Anhand der Nummer:");
            what = what - 1;
            while (true)
            {
                if (what >= 0 && what < TestDaten.Netzteile.Length)
                {
                    break;

                }
                else
                {
                    Console.WriteLine("Bitte Gültige Eingabe");
                    what = Helfer.Help.EingabeInt("Bitte wählen sie das Netzteil Anhand der Nummer:");
                }
            }

            try
            {
                _pc.Netzteil = TestDaten.Netzteile[what];

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Enter Drücken zum neu eingeben!");
                Console.ReadKey();

                Console.Clear();
                ChoosePSU();
            }


        }
        static void ChooseMOBO()
        {

            int what = 0;
            Console.WriteLine($"{"Nummer",10} | {"Name",-50} | {"Preis",12} | {"Formfaktor",12} | {"PCIE Gen",9} | {"Sockel",8} | {"RAM Gen",7}");
            for (int i = 0; i < 142; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();
            for (int i = 0; i < TestDaten.Mainboards.Length; i++)
            {
                Mainboard p = TestDaten.Mainboards[i];

                Console.WriteLine($"{i + 1,10} | {p.Name,-50} | {p.Prize + "€",-12} | {p.Msize,-12} | {p.Pcie,-9} | {p.Socket,-8} | {p.Ram,-7}");
            }
            Console.WriteLine();
            what = Helfer.Help.EingabeInt("Bitte wählen sie das Mainboard Anhand der Nummer:");
            what = what - 1;
            while (true)
            {
                if (what >= 0 && what < TestDaten.Mainboards.Length)
                {
                    break;

                }
                else
                {
                    Console.WriteLine("Bitte Gültige Eingabe");
                    what = Helfer.Help.EingabeInt("Bitte wählen sie das Mainboard Anhand der Nummer:");
                }
            }

            try
            {
                _pc.Mainboard = TestDaten.Mainboards[what];

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Enter Drücken zum neu eingeben!");
                Console.ReadKey();

                Console.Clear();
                ChooseMOBO();
            }


        }
        static void ChooseRAM()
        {

            int what = 0;


            Console.WriteLine($"{"Nummer",10} | {"Name",-50} | {"Preis",10} | {"Gen",3}");
            for (int i = 0; i < 92; i++)
            {
                Console.Write("-");
            }

            Console.WriteLine();
            for (int i = 0; i < TestDaten.Arbeitsspeicher.Length; i++)
            {
                string notcomp = "X";
                Arbeitsspeicher p = TestDaten.Arbeitsspeicher[i];
                if (_pc.Mainboard != null && _pc.Mainboard.Ram == p.Ram)
                {
                    notcomp = (i + 1).ToString();
                }
                Console.WriteLine($"{notcomp,10} | {p.Name,-50} | {p.Prize + "€",10} | {p.Ram,3}");
 
            }
            if (_pc.Mainboard == null)
            {
                Console.WriteLine();
                Console.WriteLine("Bitte wählen sie zuerst ein Mainboard!");
                Console.ReadKey();
                return;
            }
            what = Helfer.Help.EingabeInt("Bitte wählen sie den Arbeitsspeicher Anhand der Nummer:");
            what = what - 1;
            while (true)
            {
                if (what >= 0 && what < TestDaten.Arbeitsspeicher.Length)
                {
                    break;

                }
                else
                {
                    Console.WriteLine("Bitte Gültige Eingabe");
                    what = Helfer.Help.EingabeInt("Bitte wählen sie den Arbeitsspeicher Anhand der Nummer:");
                }
            }

            try
            {
                _pc.Arbeitsspeicher = TestDaten.Arbeitsspeicher[what];

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Enter Drücken zum neu eingeben!");
                Console.ReadKey();

                Console.Clear();
                ChooseRAM();
            }


        }
        static void ChooseCASE()
        {

            int what = 0;
            Console.WriteLine($"{"Nummer",10} | {"Name",-50} | {"Preis",10} | {"Formfaktor",12}");
            for (int i = 0; i < 92; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();
            for (int i = 0; i < TestDaten.Gehaeuse.Length; i++)
            {
                string notcomp = "X";
                Gehaeuse p = TestDaten.Gehaeuse[i];
                if (_pc.Mainboard != null && _pc.Mainboard.MsizeInt <= p.MsizeInt)
                {
                    notcomp = (i + 1).ToString();
                }
                Console.WriteLine($"{notcomp,10} | {p.Name,-50} | {p.Prize + "€",10} | {p.Msize,-12}");

            }
            if (_pc.Mainboard == null)
            {
                Console.WriteLine();
                Console.WriteLine("Bitte wählen sie zuerst ein Mainboard!");
                Console.ReadKey();
                return;
            }

            Console.WriteLine();
            what = Helfer.Help.EingabeInt("Bitte wählen sie das Gehäuse Anhand der Nummer:");
            what = what - 1;
            while (true)
            {
                if (what >= 0 && what < TestDaten.Gehaeuse.Length)
                {
                    break;

                }
                else
                {
                    Console.WriteLine("Bitte Gültige Eingabe");
                    what = Helfer.Help.EingabeInt("Bitte wählen sie das Gehäuse Anhand der Nummer:");
                }
            }

            try
            {
                _pc.Gehäuse = TestDaten.Gehaeuse[what];

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Enter Drücken zum neu eingeben!");
                Console.ReadKey();

                Console.Clear();
                ChooseCASE();
            }


        }
        static void ChooseGPU()
        {

            int what = 0;
            Console.WriteLine($"{"Nummer",10} | {"Name",-50} | {"Preis",10} | {"PCIE Gen",9}");
            for (int i = 0; i < 92; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();
            for (int i = 0; i < TestDaten.Grafikkarten.Length; i++)
            {
                string notcomp = "X";
                Grafikkarte p = TestDaten.Grafikkarten[i];
                if (_pc.Mainboard != null && _pc.Mainboard.Pcie == p.Pcie)
                {
                    notcomp = (i + 1).ToString();
                }
                Console.WriteLine($"{notcomp,10} | {p.Name,-50} | {p.Prize + "€",10} | {p.Pcie,-9}");

            }
            if (_pc.Mainboard == null)
            {
                Console.WriteLine();
                Console.WriteLine("Bitte wählen sie zuerst ein Mainboard!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine();
            what = Helfer.Help.EingabeInt("Bitte wählen sie das Grafikkarte Anhand der Nummer:");
            what = what - 1;
            while (true)
            {
                if (what >= 0 && what < TestDaten.Grafikkarten.Length)
                {
                    break;

                }
                else
                {
                    Console.WriteLine("Bitte Gültige Eingabe");
                    what = Helfer.Help.EingabeInt("Bitte wählen sie das Grafikkarte Anhand der Nummer:");
                }
            }

            try
            {
                _pc.Grafikkarte = TestDaten.Grafikkarten[what];

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Enter Drücken zum neu eingeben!");
                Console.ReadKey();

                Console.Clear();
                ChooseGPU();
            }


        }
        static void ChooseCPU()
        {

            int what = 0;
            Console.WriteLine($"{"Nummer",10} | {"Name",-50} | {"Preis",10} | {"Sockel",8}");
            for (int i = 0; i < 92; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();
            for (int i = 0; i < TestDaten.Prozessor.Length; i++)
            {
                Prozessor p = TestDaten.Prozessor[i];
                string notcomp = "X";
                if (_pc.Mainboard != null && _pc.Mainboard.Socket == p.Socket)
                {
                    notcomp = (i + 1).ToString();
                }
                Console.WriteLine($"{notcomp,10} | {p.Name,-50} | {p.Prize + "€",-10} | {p.Socket,-8}");


     
            }
            if (_pc.Mainboard == null)
            {
                Console.WriteLine();
                Console.WriteLine("Bitte wählen sie zuerst ein Mainboard!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine();
            what = Helfer.Help.EingabeInt("Bitte wählen sie das Prozessor Anhand der Nummer:");
            what = what - 1;
            while (true)
            {
                if (what >= 0 && what < TestDaten.Prozessor.Length)
                {
                    break;

                }
                else
                {
                    Console.WriteLine("Bitte Gültige Eingabe");
                    what = Helfer.Help.EingabeInt("Bitte wählen sie das Prozessor Anhand der Nummer:");
                }
            }

            try
            {
                _pc.Prozessor = TestDaten.Prozessor[what];

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Enter Drücken zum neu eingeben!");
                Console.ReadKey();

                Console.Clear();
                ChooseCPU();
            }


        }
        static void ChooseDRIVE()
        {

            int what = 0;
            Console.WriteLine($"{"Nummer",10} | {"Name",-50} | {"Preis",10} | {"Art",-5} | {"Größe",8}");
            for (int i = 0; i < 97; i++)
            {
                Console.Write("-");
            }
            Console.WriteLine();
            for (int i = 0; i < TestDaten.Festplatten.Length; i++)
            {
                string notcomp = "X";
                Festplatte p = TestDaten.Festplatten[i];
                if (_pc.Mainboard != null && _pc.Mainboard.M2 > 0 && p.Kind == "M2")
                {
                    notcomp = (i + 1).ToString();
                }
                else if (_pc.Mainboard != null && _pc.Mainboard.Sata > 0 && p.Kind == "SATA")
                {
                    notcomp = (i + 1).ToString();
                }
                Console.WriteLine($"{notcomp,10} | {p.Name,-50} | {p.Prize + "€",-10} | {p.Kind,-5} | {p.Capacity,-8}");
            }
            if (_pc.Mainboard == null)
            {
                Console.WriteLine();
                Console.WriteLine("Bitte wählen sie zuerst ein Mainboard!");
                Console.ReadKey();
                return;
            }
            Console.WriteLine();
            what = Helfer.Help.EingabeInt("Bitte wählen sie das Festplatten Anhand der Nummer:");
            what = what - 1;
            while (true)
            {
                if (what >= 0 && what < TestDaten.Festplatten.Length)
                {
                    break;

                }
                else
                {
                    Console.WriteLine("Bitte Gültige Eingabe");
                    what = Helfer.Help.EingabeInt("Bitte wählen sie das Festplatten Anhand der Nummer:");
                }
            }

            try
            {
                _pc.Harddrive = TestDaten.Festplatten[what];

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                Console.WriteLine("Enter Drücken zum neu eingeben!");
                Console.ReadKey();

                Console.Clear();
                ChooseDRIVE();
            }


        }

        static void ChooseCOMP()
        {
            int choose = 1;
            while (choose != 9)
            {
                Console.WriteLine(_pc.Anzeigen());
                Console.WriteLine();
                Console.WriteLine("1. Mainboard");
                Console.WriteLine("2. Grafikkarte");
                Console.WriteLine("3. Festplatte");
                Console.WriteLine("4. Arbeitsspeicher");
                Console.WriteLine("5. Netzteil");
                Console.WriteLine("6. Prozessor");
                Console.WriteLine("7. Gehäuse");
                Console.WriteLine();
                Console.WriteLine("9. Abbrechen");
                Console.WriteLine();
                Console.WriteLine("Bitte immer zuerst Mainboard wählen, falls nicht vorhanden!");
                Console.WriteLine();
                choose = Helfer.Help.EingabeInt("Wähle die zu tauschende Komponente aus:");
                switch (choose)
                {
                    case 1:
                        ChooseMOBO();
                        Console.Clear();
                        break;
                    case 2:
                        ChooseGPU();
                        Console.Clear();
                        break;
                    case 3:
                        ChooseDRIVE();
                        Console.Clear();
                        break;
                    case 4:
                        ChooseRAM();
                        Console.Clear();
                        break;
                    case 5:
                        ChoosePSU();
                        Console.Clear();
                        break;
                    case 6:
                        ChooseCPU();
                        Console.Clear();
                        break;
                    case 7:
                        ChooseCASE();
                        Console.Clear();
                        break;
                }

            }
        }
        static void Auflisten()
        {
            List<string> l = Komponenten.LadeKomponenten("Daten/cases_detailed.csv");

            for (int i = 0; i < l.Count; i++)
            {
                Console.WriteLine(l[i]);
                Console.WriteLine();

            }
        }
    }
}
