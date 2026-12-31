using System;
using Common;

namespace Server
{
    // Stefan. Zadaci 4 i 6: UDP utičnice i petlja igre (Faze 3 i 4)
    //
    // KOSTUR: dogovoreni su samo konstruktor i Odigraj(), jer ih poziva Turnir.OdigrajMec.
    // Za Fazu 3 ostaje da se uradi:
    //  1. U konstruktoru otvoriti UDP utičnicu na portu port1 (Bind, Blocking = false),
    //     da se zauzet port otkrije pre nego što igrač dobije obaveštenje o meču.
    //  2. U Odigraj() čekati SPREMAN i zapamtiti adresu klijenta iz ReceiveFrom,
    //     pa postaviti mec.Status = StatusIgre.UToku.
    //  3. Svakih CIKLUS_MS: primiti GORE (pomeraj -1) i DOLE (pomeraj 1), PomeriLopticu(),
    //     povećati RedniBrojStanja, poslati mec igraču i ispisati poziciju i rezultat.
    //  4. Status Zavrsen postavlja simulacija. Ako igrač zatvori TCP vezu, postaviti Prekinut,
    //     inače petlja nikada ne bi stala.
    //  5. Na kraju zatvoriti UDP utičnicu, jer sledeći trening koristi isti port.
    internal class MecServer
    {
        private readonly PovezaniIgrac igrac1;
        private readonly PovezaniIgrac igrac2;          // null u treningu
        private readonly Mec mec;
        private readonly SimulacijaMeca simulacija;

        public MecServer(PovezaniIgrac igrac1, PovezaniIgrac igrac2, int port1, int port2, int poenaZaPobedu)
        {
            this.igrac1 = igrac1;
            this.igrac2 = igrac2;
            mec = SimulacijaMeca.PocetnoStanje();
            simulacija = new SimulacijaMeca(mec, poenaZaPobedu, igrac2 == null);
        }

        // Igra meč do kraja i vraća završno stanje
        public Mec Odigraj()
        {
            Console.WriteLine("MecServer još nije napisan, meč se prekida.");
            mec.Status = StatusIgre.Prekinut;
            return mec;
        }
    }
}
