using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MesterEmberProjekt
{
    internal abstract class Mesterember
    {
        protected string nev;
        protected int napiDij;
        protected bool[] foglaltNapok;


        public Mesterember(string nev, int napiDij)
        {
            this.nev = nev;
            this.napiDij = napiDij;
            this.foglaltNapok = new bool[31];
            for (int i = 0; i < foglaltNapok.Length; i++)
            {
                foglaltNapok[i] = false;
            }
        }
        public string Nev { get => nev; set => nev = value; }
        public int NapiDij { get => napiDij; set => napiDij = value; }
        public bool[] FoglaltNapok { get => foglaltNapok; set => foglaltNapok = value; }

        public abstract bool MunkatVallal(int nap);

        public override string ToString()
        {
            return $"{this.nev} {this.napiDij} {string.Join(", ", this.foglaltNapok)}";
        }
    }
}
