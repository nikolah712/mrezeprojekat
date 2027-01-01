using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.Serialization;
using Common;

namespace Server
{
    // TCP osluškivač i prijava igrača
    internal class PrijavaIgraca
    {
        private const int CEKANJE_US = 1000000;         // 1 s, u mikrosekundama
        private const int NAJMANJE_IGRACA = 2;

        private readonly List<PovezaniIgrac> klijenti = new List<PovezaniIgrac>();
        private int sledeciId = 1;

        // Prima prijave dok se ne pritisne taster S, pa vraća prijavljene igrače
        public List<PovezaniIgrac> PrimiIgrace()
        {
            Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                serverSocket.Bind(new IPEndPoint(IPAddress.Any, Konstante.TCP_PORT));
                serverSocket.Listen(10);
                serverSocket.Blocking = false;

                Console.WriteLine("Server čeka igrače na TCP portu {0}.", Konstante.TCP_PORT);
                Console.WriteLine("Taster T pokreće trening (dovoljan je jedan igrač).");
                Console.WriteLine("Taster S pokreće turnir (najmanje {0} igrača).", NAJMANJE_IGRACA);

                while (!PokretanjeZatrazeno())
                    ObradiDogadjaje(serverSocket);
            }
            finally
            {
                serverSocket.Close();
            }

            // Povezani klijenti koji nisu poslali prijavu ne učestvuju u turniru
            foreach (PovezaniIgrac klijent in klijenti.Where(k => k.Igrac == null).ToList())
                Ukloni(klijent);

            return klijenti;
        }

        private void ObradiDogadjaje(Socket serverSocket)
        {
            // Select iz liste izbacuje utičnice bez događaja, zato se lista pravi u svakom krugu
            List<Socket> zaCitanje = new List<Socket> { serverSocket };
            foreach (PovezaniIgrac klijent in klijenti)
                zaCitanje.Add(klijent.Uticnica);

            Socket.Select(zaCitanje, null, null, CEKANJE_US);

            foreach (Socket uticnica in zaCitanje)
            {
                if (uticnica == serverSocket)
                {
                    PrihvatiVezu(serverSocket);
                    continue;
                }

                // null ako je klijent uklonjen ranije u ovom istom krugu
                PovezaniIgrac klijent = klijenti.Find(k => k.Uticnica == uticnica);
                if (klijent != null)
                    ObradiKlijenta(klijent);
            }
        }

        private void PrihvatiVezu(Socket serverSocket)
        {
            try
            {
                Socket uticnica = serverSocket.Accept();
                uticnica.Blocking = false;
                klijenti.Add(new PovezaniIgrac(uticnica));
                Console.WriteLine("Povezan klijent {0}.", uticnica.RemoteEndPoint);
            }
            catch (SocketException e)
            {
                Console.WriteLine("Veza nije prihvaćena: {0}", e.SocketErrorCode);
            }
        }

        private void ObradiKlijenta(PovezaniIgrac klijent)
        {
            Poruka poruka;
            try
            {
                poruka = TcpKomunikacija.Primi(klijent.Uticnica);
            }
            catch (Exception e) when (e is SocketException || e is InvalidDataException
                                   || e is SerializationException || e is InvalidCastException)
            {
                Console.WriteLine("Greška u prijemu: {0}", e.Message);
                Ukloni(klijent);
                return;
            }

            if (poruka == null)                         // klijent je zatvorio vezu
                Ukloni(klijent);
            else if (poruka.Tip == TipPoruke.Prijava && klijent.Igrac == null)
                Prijavi(klijent, poruka.Sadrzaj as Igrac);
        }

        private void Prijavi(PovezaniIgrac klijent, Igrac podaci)
        {
            if (podaci == null || string.IsNullOrWhiteSpace(podaci.Ime) || string.IsNullOrWhiteSpace(podaci.Prezime))
            {
                klijent.Posalji(new Poruka { Tip = TipPoruke.PrijavaOdbijena, Sadrzaj = "Ime i prezime su obavezni." });
                Ukloni(klijent);
                return;
            }

            // Novi objekat: od klijenta se uzimaju samo ime i prezime, a Id i rezultate vodi server
            klijent.Igrac = new Igrac { Id = sledeciId++, Ime = podaci.Ime.Trim(), Prezime = podaci.Prezime.Trim() };
            Console.WriteLine("Prijavljen igrač {0}: {1} {2} ({3})",
                klijent.Igrac.Id, klijent.Igrac.Ime, klijent.Igrac.Prezime, klijent.Uticnica.RemoteEndPoint);

            klijent.Posalji(new Poruka { Tip = TipPoruke.PotvrdaPrijave, Sadrzaj = klijent.Igrac });
            PosaljiPocetnePodatke();
        }

        // Lista igrača i početno stanje meča, svima posle svake prijave
        private void PosaljiPocetnePodatke()
        {
            List<PovezaniIgrac> prijavljeni = klijenti.Where(k => k.Igrac != null).ToList();

            Poruka poruka = new Poruka
            {
                Tip = TipPoruke.PocetniPodaci,
                Sadrzaj = new PocetniPodaci
                {
                    Igraci = prijavljeni.Select(k => k.Igrac).ToList(),
                    Mec = SimulacijaMeca.PocetnoStanje()
                }
            };

            foreach (PovezaniIgrac klijent in prijavljeni)
            {
                if (!klijent.Posalji(poruka))
                    Ukloni(klijent);
            }
        }

        private bool PokretanjeZatrazeno()
        {
            while (Console.KeyAvailable)
            {
                ConsoleKey taster = Console.ReadKey(true).Key;
                if (taster == ConsoleKey.T)
                    PokreniTrening();
                if (taster != ConsoleKey.S)
                    continue;

                int prijavljeno = klijenti.Count(k => k.Igrac != null);
                if (prijavljeno >= NAJMANJE_IGRACA)
                    return true;

                Console.WriteLine("Potrebno je najmanje {0} igrača, prijavljeno: {1}.", NAJMANJE_IGRACA, prijavljeno);
            }
            return false;
        }

        // Prvi prijavljeni igrač igra protiv zida, a posle toga se prijava nastavlja
        private void PokreniTrening()
        {
            PovezaniIgrac igrac = klijenti.Find(k => k.Igrac != null);
            if (igrac == null)
            {
                Console.WriteLine("Za trening je potreban bar jedan prijavljen igrač.");
                return;
            }

            try
            {
                new Turnir(Konstante.POENA_ZA_POBEDU).OdigrajMec(igrac, null, 1, 1);
            }
            catch (SocketException e)
            {
                Console.WriteLine("Trening nije uspeo: {0}", e.SocketErrorCode);
            }
            Console.WriteLine("Prijava se nastavlja (T = trening, S = turnir).");
        }

        private void Ukloni(PovezaniIgrac klijent)
        {
            if (klijent.Igrac == null)
                Console.WriteLine("Klijent bez prijave je uklonjen.");
            else
                Console.WriteLine("Igrač {0} {1} je napustio server.", klijent.Igrac.Ime, klijent.Igrac.Prezime);

            klijenti.Remove(klijent);
            klijent.Zatvori();
        }
    }
}
