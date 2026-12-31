using System;
using Common;

namespace Server
{
    // Kretanje loptice i reketa, bez ikakve mreže.
    // Reketi zauzimaju kolone 0-1 i 38-39, a loptica se kreće od 2 do 37.
    internal class SimulacijaMeca
    {
        private static readonly Random random = new Random();

        private readonly Mec mec;
        private readonly int poenaZaPobedu;
        private readonly bool trening;          // true = desnu stranu glumi zid
        private int brzinaX;
        private int brzinaY;

        public SimulacijaMeca(Mec mec, int poenaZaPobedu, bool trening)
        {
            this.mec = mec;
            this.poenaZaPobedu = poenaZaPobedu;
            this.trening = trening;
            PostaviLopticu(1);
        }

        // Loptica na sredini terena, reketi na sredini svojih strana
        public static Mec PocetnoStanje()
        {
            int sredinaReketa = (Konstante.VISINA - Konstante.VISINA_REKETA) / 2;
            return new Mec
            {
                LopticaX = Konstante.SIRINA / 2,
                LopticaY = Konstante.VISINA / 2,
                Reket1Y = sredinaReketa,
                Reket2Y = sredinaReketa,
                Status = StatusIgre.CekaSe
            };
        }

        // strana: 1 = levi, 2 = desni; pomeraj: -1 = gore, 1 = dole
        public void PomeriReket(int strana, int pomeraj)
        {
            if (strana == 1)
                mec.Reket1Y = OgraniciReket(mec.Reket1Y + pomeraj);
            else
                mec.Reket2Y = OgraniciReket(mec.Reket2Y + pomeraj);
        }

        // Jedan ciklus igre: loptica prelazi jedno polje dijagonalno
        public void PomeriLopticu()
        {
            int y = mec.LopticaY + brzinaY;
            if (y < 0 || y >= Konstante.VISINA)
            {
                brzinaY = -brzinaY;
                y = mec.LopticaY + brzinaY;
            }

            int x = mec.LopticaX + brzinaX;
            bool levo = x == 1;
            bool desno = x == Konstante.SIRINA - 2;
            if (levo || desno)
            {
                bool odbijena = levo ? ReketPokriva(mec.Reket1Y, y) : trening || ReketPokriva(mec.Reket2Y, y);
                if (!odbijena)
                {
                    DodajPoen(levo ? 2 : 1);
                    return;
                }

                if (trening && levo)
                    mec.Poeni1++;               // u treningu Poeni1 broji odbijene loptice

                brzinaX = -brzinaX;
                x = mec.LopticaX + brzinaX;
            }

            mec.LopticaX = x;
            mec.LopticaY = y;
        }

        private void DodajPoen(int strana)
        {
            if (strana == 1)
                mec.Poeni1++;
            else
                mec.Poeni2++;                   // u treningu Poeni2 broji promašene loptice

            // Trening traje do zadatog broja promašaja, bez obzira na broj odbijenih loptica
            if (mec.Poeni2 >= poenaZaPobedu || (!trening && mec.Poeni1 >= poenaZaPobedu))
                mec.Status = StatusIgre.Zavrsen;

            // Loptica kreće ka igraču koji je osvojio poen; u treningu je to zid
            PostaviLopticu(strana == 1 ? -1 : 1);
        }

        private void PostaviLopticu(int smerX)
        {
            mec.LopticaX = Konstante.SIRINA / 2;
            mec.LopticaY = Konstante.VISINA / 2;
            brzinaX = smerX;
            brzinaY = random.Next(2) == 0 ? -1 : 1;
        }

        private static bool ReketPokriva(int reketY, int y)
        {
            return y >= reketY && y < reketY + Konstante.VISINA_REKETA;
        }

        private static int OgraniciReket(int y)
        {
            return Math.Max(0, Math.Min(Konstante.VISINA - Konstante.VISINA_REKETA, y));
        }
    }
}
