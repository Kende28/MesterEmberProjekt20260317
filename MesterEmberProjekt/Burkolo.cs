using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MesterEmberProjekt
{
    public enum Helyszin
    {
        Belső,
        Külső
    }

    internal class Burkolo : Mesterember
    {
        private Helyszin helyszin;


        public Burkolo(string nev, int napiDij, Helyszin helyszin) : base(nev, napiDij)
        {
            this.helyszin = helyszin;
        }
        public Helyszin Helyszin { get => helyszin; set => helyszin = value; }

        public int OsszesSzabadnap()
        {
            return this.foglaltNapok.Count(nap => !nap);
        }

        public override bool MunkatVallal(int nap)
        {
            if (!this.foglaltNapok[nap - 1])
            {
                this.foglaltNapok[nap - 1] = true;
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return base.ToString() + $"\n\t {this.helyszin}";
        }
    }
}
