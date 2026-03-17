using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MesterEmberProjekt
{
    internal class VizvezetekSzerelo : Mesterember
    {
        private int tapasztalat;

        public VizvezetekSzerelo(string nev, int napiDij, int tapasztalat) : base(nev, napiDij)
        {
            this.tapasztalat = tapasztalat;
        }

        public int Tapasztalat { get => tapasztalat; set => tapasztalat = value; }

        public override bool MunkatVallal(int nap)
        {
            bool szabadE = false;
            if (nap != 1 || nap != 31)
            {
                szabadE = !this.foglaltNapok[nap - 2] && !this.foglaltNapok[nap - 1] && !this.foglaltNapok[nap];
            }
            return szabadE;
        }
    }
}
