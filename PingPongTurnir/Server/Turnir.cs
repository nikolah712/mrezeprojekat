using System;
using Common;

namespace Server
{
    // Tok jednog meča
    internal class Turnir
    {
        private readonly int poenaZaPobedu;

        public Turnir(int poenaZaPobedu)
        {
            this.poenaZaPobedu = poenaZaPobedu;
        }

        // igrac2 == null znači trening: jedan igrač protiv zida
        public Mec OdigrajMec(PovezaniIgrac igrac1, PovezaniIgrac igrac2, int redniBroj, int ukupnoMeceva)
        {
            // Svaki meč ima svoj par portova: 15001 i 15002, 15003 i 15004...
            int port1 = Konstante.UDP_PORT_OSNOVA + 2 * redniBroj - 1;
            int port2 = Konstante.UDP_PORT_OSNOVA + 2 * redniBroj;

            Igrac levi = igrac1.Igrac;
            Igrac desni = igrac2 == null ? new Igrac { Ime = "Zid", Prezime = "" } : igrac2.Igrac;

            // MecServer se pravi pre obaveštenja, da igrači ne dobiju port koji server nije otvorio
            MecServer mecServer = new MecServer(igrac1, igrac2, port1, port2, poenaZaPobedu);

            Console.WriteLine("Meč {0}/{1}: {2} {3} - {4} {5}", redniBroj, ukupnoMeceva,
                levi.Ime, levi.Prezime, desni.Ime, desni.Prezime);

            PosaljiPocetak(igrac1, 1, port1, redniBroj, ukupnoMeceva, levi, desni);
            if (igrac2 != null)
                PosaljiPocetak(igrac2, 2, port2, redniBroj, ukupnoMeceva, levi, desni);

            Mec mec = mecServer.Odigraj();

            Poruka kraj = new Poruka { Tip = TipPoruke.KrajMeca, Sadrzaj = mec };
            igrac1.Posalji(kraj);
            if (igrac2 != null)
                igrac2.Posalji(kraj);

            Console.WriteLine();
            Console.WriteLine("Kraj meča ({0}), rezultat {1} : {2}", mec.Status, mec.Poeni1, mec.Poeni2);
            return mec;
        }

        private void PosaljiPocetak(PovezaniIgrac igrac, int strana, int port, int redniBroj, int ukupnoMeceva,
                                    Igrac levi, Igrac desni)
        {
            igrac.Posalji(new Poruka
            {
                Tip = TipPoruke.PocetakMeca,
                Sadrzaj = new ObavestenjeOMecu
                {
                    RedniBroj = redniBroj,
                    UkupnoMeceva = ukupnoMeceva,
                    UdpPort = port,
                    Strana = strana,
                    PoenaZaPobedu = poenaZaPobedu,
                    Igrac1 = levi,
                    Igrac2 = desni
                }
            });
        }
    }
}
