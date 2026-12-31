using System;

namespace Common
{
    public enum TipPoruke
    {
        Prijava, PotvrdaPrijave, PrijavaOdbijena, PocetniPodaci,
        PocetakMeca, Obavestenje, KrajMeca, RangLista, KrajTurnira
    }
    [Serializable]
    public class Poruka
    {
        public TipPoruke Tip { get; set; }
        public object Sadrzaj { get; set; }
    }
}
