using System;

namespace Common
{
    public enum StatusIgre { CekaSe, UToku, Zavrsen, Prekinut }
    [Serializable]
    public class Mec
    {
        public int LopticaX { get; set; }          // kolona, 0-39
        public int LopticaY { get; set; }          // red, 0-19
        public int Reket1Y { get; set; }           // gornji red levog reketa, 0-16
        public int Reket2Y { get; set; }           // gornji red desnog reketa, 0-16
        public int Poeni1 { get; set; }
        public int Poeni2 { get; set; }
        public int RedniBrojStanja { get; set; }   // raste svakog ciklusa
        public StatusIgre Status { get; set; }
    }

}
