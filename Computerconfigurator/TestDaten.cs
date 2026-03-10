using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Computerconfigurator
{
    internal class TestDaten
    {
        //static damit wie Variable nutzbar
        // = methode für return
        private static Netzteil[] _netzteile = TestPSU();
        private static Grafikkarte[] _grafikkarten = TestGpus();
        private static Arbeitsspeicher[] _arbeitsspeicher = TestArbeitsspeicher();
        private static Festplatte[] _festplatten = TestFestplatten();
        private static Prozessor[] _processors = TestCPU();
        private static Gehaeuse[] _gehaeuse = TestGehaeuse();
        private static Mainboard[] _mainboards = TestMobos();


        public static Netzteil[] Netzteile
        {

            get
            {

                return _netzteile;
            }
        }
        public static Grafikkarte[] Grafikkarten
        {

            get
            {

                return _grafikkarten;
            }
        }

        internal static Arbeitsspeicher[] Arbeitsspeicher
        {
            get
            {
                return _arbeitsspeicher;
            }

        }

        internal static Festplatte[] Festplatten
        {
            get
            {
                return _festplatten;
            }


        }

        internal static Prozessor[] Prozessor
        {
            get
            {
                return _processors;
            }

        }

        internal static Gehaeuse[] Gehaeuse
        {
            get
            {
                return _gehaeuse;
            }

        }

        internal static Mainboard[] Mainboards
        {
            get
            {
                return _mainboards;
            }

        }

        private static Prozessor[] TestCPU()
        {
            return [
                new Prozessor("Intel i7  (1851)", 300.00, "LGA 1851", 200),
        new Prozessor("Intel i5 (1700)", 200.00, "LGA 1700", 100),
        new Prozessor("AMD 5700 (AM4)", 150.00, "AM4", 100),
        new Prozessor("AMD 7700 (AM5)", 300.00, "AM5", 150)
            ];
        }

        private static Netzteil[] TestPSU()
        {
            return [
                new Netzteil("Chinaböller 1000w", 20.00, 1000),
        new Netzteil("Be Quiet 800w", 80.00, 800),
        new Netzteil("Thermaltake 450w", 60.00, 450)
            ];
        }

        private static Mainboard[] TestMobos()
        {
            return [
                new Mainboard("ASUS Prime B550-PLUS", "ATX", 120.99, "AM4", 4, 4, 2, 6, 2, 35),
        new Mainboard("Gigabyte B450M DS3H", "Micro-ATX", 69.99, "AM4", 3, 4, 2, 4, 1, 30),
        new Mainboard("MSI MPG Z490 Gaming Edge WiFi", "ATX", 189.99, "LGA 1700", 3, 4, 3, 6, 2, 40),
        new Mainboard("ASRock Z590 Extreme", "eATX", 225.50, "LGA 1700", 4, 4, 3, 6, 3, 45),
        new Mainboard("ASUS ROG Strix X570-E Gaming", "ATX", 299.99, "AM4", 4, 4, 3, 6, 2, 50),
        new Mainboard("Gigabyte X570 Aorus Elite", "ATX", 179.99, "AM4", 4, 4, 3, 6, 2, 42),
        new Mainboard("MSI MAG B660M Mortar WiFi DDR4", "Micro-ATX", 159.99, "LGA 1700", 4, 4, 2, 4, 2, 35),
        new Mainboard("ASUS TUF Gaming B660-PLUS WiFi DDR5", "ATX", 199.99, "LGA 1700", 4, 5, 3, 4, 2, 40),
        new Mainboard("MSI Z690-A DDR5", "ATX", 239.99, "LGA 1700", 5, 5, 3, 6, 2, 45),
        new Mainboard("Gigabyte Z790 Gaming X", "ATX", 299.99, "LGA 1700", 5, 5, 3, 6, 3, 50),
        new Mainboard("MSI B550I Gaming Edge WiFi", "Mini-ITX", 179.99, "AM4", 4, 4, 1, 4, 1, 35),
        new Mainboard("MSI Z68A-GD80", "ATX", 89.99, "LGA 1700", 4, 3, 2, 6, 2, 35),
        new Mainboard("ASRock H97M-DGS", "Micro-ATX", 59.99, "LGA 1851", 3, 3, 2, 4, 1, 30),
        new Mainboard("ASUS ROG Crosshair VIII Hero", "ATX", 399.99, "AM4", 4, 4, 3, 6, 2, 55),
        new Mainboard("ASRock B450 Steel Legend", "ATX", 109.99, "AM4", 3, 4, 2, 6, 2, 32),
        new Mainboard("Gigabyte A520M S2H", "Micro-ATX", 64.99, "AM4", 3, 4, 2, 4, 1, 28),
        new Mainboard("ASUS Prime A320M-K", "Micro-ATX", 49.99, "AM4", 3, 4, 2, 4, 1, 20),
        new Mainboard("MSI X299 SLI PLUS", "ATX", 299.00, "LGA 1851", 3, 4, 3, 8, 2, 55),
        new Mainboard("ASUS ROG Strix TRX40-E Gaming", "ATX", 449.99, "AM4", 4, 4, 4, 8, 3, 60),
        new Mainboard("ASRock H610M-HVS", "Micro-ATX", 79.99, "LGA 1700", 4, 4, 2, 4, 1, 30),
        new Mainboard("MSI B650 Tomahawk WiFi", "ATX", 239.99, "AM5", 5, 5, 3, 6, 2, 45),
        new Mainboard("Gigabyte X670 Aorus Elite AX", "ATX", 279.99, "AM5", 5, 5, 3, 6, 3, 50),
        new Mainboard("ASUS P8H61-M LE/CSM", "ATX", 49.99, "AM4", 3, 3, 2, 4, 1, 25),
        new Mainboard("Gigabyte GA-H61M-S2PV", "Micro-ATX", 44.99, "AM4", 3, 3, 2, 4, 1, 24),
    ];
        }

        private static Grafikkarte[] TestGpus()
        {
            return [
                new Grafikkarte("RTX 5090", 2329.00, 5, 575),
        new Grafikkarte("GTX 1070", 100, 3, 150),
        new Grafikkarte("RTX 2080 Super", 280.98, 4, 250),
        new Grafikkarte("GTX 970", 130.00, 3, 145),
        new Grafikkarte("GTX 1060", 180.00, 3, 120),
        new Grafikkarte("RTX 3070", 499.99, 4, 220),
        new Grafikkarte("RTX 3080", 699.99, 4, 320),
        new Grafikkarte("RTX 4090", 1599.00, 5, 450),
        new Grafikkarte("Radeon RX 580", 150.00, 3, 185),
        new Grafikkarte("Radeon RX 590", 200.00, 3, 225),
        new Grafikkarte("Radeon RX 5700 XT", 399.99, 4, 225),
        new Grafikkarte("Radeon RX 6900 XT", 999.99, 4, 300),
        new Grafikkarte("Radeon RX 7900 XTX", 999.99, 5, 355),
    ];
        }

        private static Gehaeuse[] TestGehaeuse()
        {
            return [
                new Gehaeuse("Lian Li O11", "eATX", 170.00),
        new Gehaeuse("Jonsbo N2", "Mini-ITX", 140.00),
        new Gehaeuse("Asus AP201", "Micro-ATX", 80.00),
        new Gehaeuse("Sharkoon VS4-V", "ATX", 60.00),
    ];
        }

        private static Festplatte[] TestFestplatten()
        {
            return [
                new Festplatte("128GB HDD", "SATA", 20.00, 128),
        new Festplatte("512GB HDD", "SATA", 25.00, 512),
        new Festplatte("1TB HDD", "SATA", 40.00, 1024),
        new Festplatte("2TB HDD", "SATA", 50.00, 2048),

        new Festplatte("128GB M.2", "M2", 40.00, 128),
        new Festplatte("512GB M.2", "M2", 50.00, 512),
        new Festplatte("1TB M.2", "M2", 60.00, 1024),
        new Festplatte("2TB M.2", "M2", 95.00, 2048),
    ];
        }

        private static Arbeitsspeicher[] TestArbeitsspeicher()
        {
            return [
                new Arbeitsspeicher("4GB Crucial DDR3-1333", 20.00, 3),
        new Arbeitsspeicher("8GB G.Skill RipjawsX DDR3-1600", 34.90, 3),
        new Arbeitsspeicher("8GB Corsair Vengeance DDR3-1866", 39.99, 3),

        new Arbeitsspeicher("8GB Kingston ValueRAM DDR4-2400", 29.99, 4),
        new Arbeitsspeicher("16GB G.Skill Aegis DDR4-3200", 45.90, 4),
        new Arbeitsspeicher("16GB Corsair Vengeance LPX DDR4-3600", 54.99, 4),

        new Arbeitsspeicher("16GB Kingston Fury Beast DDR5-4800", 79.90, 5),
        new Arbeitsspeicher("32GB G.Skill Trident Z5 DDR5-6000", 154.99, 5),
        new Arbeitsspeicher("32GB Corsair Dominator Platinum DDR5-6200", 189.90, 5),
    ];
        }
    }

}
