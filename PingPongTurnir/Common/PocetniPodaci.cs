using System;
using System.Collections.Generic;

namespace Common
{
    //podaci koje server šalje klijentima posle svake prijave
    [Serializable]
    public class PocetniPodaci
    {
        public List<Igrac> Igraci { get; set; }
        public Mec Mec { get; set; }
    }
}
