using System;
using System.Collections.Generic;
using System.Text;

namespace Diakok
{
    public class Nev
    {
        public string keresztnev { get; set; }
        public string vezeteknev { get; set; }



        public Nev(string keresztnev, string vezeteknev)
        {
            this.keresztnev = keresztnev;
            this.vezeteknev = vezeteknev;
        }
    }
    internal class Diak
    {
        /*
        "név": { "keresztnév": "Anna", "vezetéknév": "Nagy" },
        "telefonszám": "+36301234567",
        "emailcím": "anna.nagy@example.com",
        "zsebpénz": 5000,
        "telefonTípus": "android"
        */

        public Nev név { get; set; }
        public string telefonszám { get; set; }
        public string emailcím { get; set; }
        public int zsebpénz { get; set; }
        public string telefonTípus { get; set; }

        public Diak(Nev név, string telefonszám, string emailcím, int zsebpénz, string telefonTípus)
        {
            this.név = név;
            this.telefonszám = telefonszám;
            this.emailcím = emailcím;
            this.zsebpénz = zsebpénz;
            this.telefonTípus = telefonTípus;
        }
    }
}
