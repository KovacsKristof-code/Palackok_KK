using System;

namespace Palackok
{
    internal class Palack
    {
        public string ital;
        public double maxUrtartalom;
        public double jelenlegiUrtartalom;

        public Palack(string ital, double maxUrtartalom, double jelenlegiUrtartalom = 1)
        {
            this.ital = ital;
            this.maxUrtartalom = maxUrtartalom;
            this.JelenlegiUrtartalom = jelenlegiUrtartalom;
        }

        public string Ital
        {
            get => ital;
            set
            {
                ital = value;
            }
        }

        public double MaxUrtartalom
        {
            get => maxUrtartalom;
            set
            {
                maxUrtartalom = value;
            }
        }

        public double JelenlegiUrtartalom
        {
            get => jelenlegiUrtartalom;
            set
            {
                if (value > maxUrtartalom)
                    jelenlegiUrtartalom = maxUrtartalom;
                else if (value <= 0)
                    jelenlegiUrtartalom = 0;
                else
                    jelenlegiUrtartalom = value;
            }
        }

        public double Suly()
        {
            return maxUrtartalom / 35 + jelenlegiUrtartalom;
        }

        public override string ToString()
        {
            return $"Palack, benne levo ital: {ital}, jelenleg {jelenlegiUrtartalom} ml van benne, maximum {maxUrtartalom} ml fer bele.";
        }

        public bool EgyenlosegVizsgalo(Palack masik)
        {
            return this.ital == masik.ital &&
                   this.maxUrtartalom == masik.maxUrtartalom &&
                   this.jelenlegiUrtartalom == masik.jelenlegiUrtartalom;
        }

        public void HozzaOnt(Palack masik)
        {
            if (masik.ital == this.ital)
            {
                this.JelenlegiUrtartalom += masik.jelenlegiUrtartalom;
            }
            else
            {
                this.ital = "keverek";

                if (this.jelenlegiUrtartalom == 0)
                {
                    this.ital = masik.ital;
                }

                this.JelenlegiUrtartalom += masik.jelenlegiUrtartalom;
            }
        }
    }
}