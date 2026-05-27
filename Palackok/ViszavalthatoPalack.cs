using System;
using System.Collections.Generic;
using System.Text;

namespace Palackok
{
    internal class ViszavalthatoPalack: Palack
    {
        int palackDií;

        public ViszavalthatoPalack(string ital, double maxUrtartalom, double jelenlegiUrtartalom = 1, int palackDií = 25) : base(ital, maxUrtartalom, jelenlegiUrtartalom)
        {
            this.palackDií = palackDií;
        }

        public int PalackDií { get => palackDií; set => palackDií = value; }

        public override string ToString()
        {
            return $"VisszavalthatoPalack, benne levo ital: {Ital}, jelenleg {JelenlegiUrtartalom} ml van benne, maximum {MaxUrtartalom} ml fer bele.";
        }
    }
}
