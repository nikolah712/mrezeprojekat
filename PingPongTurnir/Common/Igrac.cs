using System;

namespace Common
{
    //podaci o igraču
    [Serializable]
    public class Igrac
    {
        public int Id { get; set; }             // dodeljuje ga server pri prijavi
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public int BrojPobeda { get; set; }
        public int BrojBodova { get; set; }
    }
}
