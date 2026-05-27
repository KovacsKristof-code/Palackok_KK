using System;
using System.Collections.Generic;
using System.Text;

namespace Palackok
{
    internal class Rekesz
    {
        double max_teherbiras;
        List<Palack> palackok;

        public Rekesz(double max_teherbiras)
        {
            this.max_teherbiras = max_teherbiras;
            this.palackok = new List<Palack>();
        }

        public double Suly()
        {
            if (palackok.Count == 0) return 0;

            double osszSuly = 0;
            foreach (Palack p in palackok)
            {
                osszSuly += p.Suly();
            }
            return osszSuly;
        }

        public void Uj_palack(Palack palack)
        {
            if (Suly() + palack.Suly() <= max_teherbiras)
            {
                palackok.Add(palack);
            }
        }

        public int Osszes_penz()
        {
            int osszeg = 0;
            foreach (Palack p in palackok)
            {
                if (p is ViszavalthatoPalack vp)
                {
                    osszeg += vp.PalackDií;
                }                
            }
            return osszeg;
        }
    }
}
