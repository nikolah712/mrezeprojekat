using System;

namespace Common
{
    //šalje se igračima preko TCP-a pre početka meča
    [Serializable]
    public class ObavestenjeOMecu
    {
        public int RedniBroj { get; set; }
        public int UkupnoMeceva { get; set; }
        public int UdpPort { get; set; }        // port namenjen baš igraču koji prima poruku
        public int Strana { get; set; }         // 1 = levo, 2 = desno
        public int PoenaZaPobedu { get; set; }
        public Igrac Igrac1 { get; set; }       // levi igrač
        public Igrac Igrac2 { get; set; }       // desni igrač
    }
}
