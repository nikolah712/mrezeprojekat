using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Common;

namespace Client
{
    // UDP petlja i tastatura
    internal class IgraKlijent
    {
        private const int PONAVLJANJE_MS = 500;         // koliko često se šalje SPREMAN
        private const int PAUZA_MS = 10;                // manja potrošnja procesora

        private readonly Socket tcpSocket;
        private readonly ObavestenjeOMecu obavestenje;
        private readonly EndPoint serverEP;
        private readonly byte[] bafer = new byte[1024];
        private Socket udpSocket;
        private Mec stanje;                             // najnovije primljeno stanje, null pre prvog

        public IgraKlijent(Socket tcpSocket, ObavestenjeOMecu obavestenje)
        {
            this.tcpSocket = tcpSocket;
            this.obavestenje = obavestenje;

            // Adresa servera je poznata iz TCP veze, a UDP port iz obaveštenja
            IPAddress adresa = ((IPEndPoint)tcpSocket.RemoteEndPoint).Address;
            serverEP = new IPEndPoint(adresa, obavestenje.UdpPort);
        }

        // Vraća false ako je server prekinuo vezu tokom meča
        public bool Igraj()
        {
            Console.WriteLine();
            Console.WriteLine("Meč {0}/{1}: {2} {3} - {4} {5}", obavestenje.RedniBroj, obavestenje.UkupnoMeceva,
                obavestenje.Igrac1.Ime, obavestenje.Igrac1.Prezime, obavestenje.Igrac2.Ime, obavestenje.Igrac2.Prezime);
            Console.WriteLine("Vi ste {0} igrač. Reket se pomera strelicama gore i dole.",
                obavestenje.Strana == 1 ? "levi" : "desni");

            // Tasteri pritisnuti pre meča ne smeju da pomere reket
            while (Console.KeyAvailable)
                Console.ReadKey(true);

            udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            try
            {
                udpSocket.Bind(new IPEndPoint(IPAddress.Any, 0));       // 0 = bilo koji slobodan port
                udpSocket.Blocking = false;
                return Petlja();
            }
            finally
            {
                udpSocket.Close();
            }
        }

        private bool Petlja()
        {
            Stopwatch odSlanja = new Stopwatch();

            while (true)
            {
                // Datagram može da se izgubi, zato se SPREMAN ponavlja do prvog stanja
                if (stanje == null && (!odSlanja.IsRunning || odSlanja.ElapsedMilliseconds >= PONAVLJANJE_MS))
                {
                    PosaljiKomandu("SPREMAN");
                    odSlanja.Restart();
                }

                ProcitajTastaturu();

                if (PrimiStanja())
                    PrikaziStanje(stanje);

                // Kraj meča stiže preko TCP-a, jer bi se UDP poruka mogla izgubiti
                if (TcpKomunikacija.ImaPoruke(tcpSocket))
                {
                    Poruka poruka = TcpKomunikacija.Primi(tcpSocket);
                    if (poruka == null)
                    {
                        Console.WriteLine();
                        return false;
                    }
                    if (poruka.Tip == TipPoruke.KrajMeca)
                    {
                        PrikaziKraj((Mec)poruka.Sadrzaj);
                        return true;
                    }
                }

                Thread.Sleep(PAUZA_MS);
            }
        }

        // KeyAvailable proverava taster bez čekanja, pa petlja ne staje kada igrač ništa ne pritiska
        private void ProcitajTastaturu()
        {
            while (Console.KeyAvailable)
            {
                ConsoleKey taster = Console.ReadKey(true).Key;
                if (taster == ConsoleKey.UpArrow)
                    PosaljiKomandu("GORE");
                else if (taster == ConsoleKey.DownArrow)
                    PosaljiKomandu("DOLE");
            }
        }

        private void PosaljiKomandu(string komanda)
        {
            try
            {
                udpSocket.SendTo(Encoding.UTF8.GetBytes(komanda), serverEP);
            }
            catch (SocketException e) when (JePrivremena(e))
            {
                // komanda je izgubljena, kao da je izgubljen datagram
            }
        }

        // Čita sve pristigle datagrame i čuva samo najnovije stanje. Vraća true ako ima novog stanja.
        private bool PrimiStanja()
        {
            bool novo = false;
            while (udpSocket.Poll(0, SelectMode.SelectRead))
            {
                try
                {
                    EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
                    int primljeno = udpSocket.ReceiveFrom(bafer, ref posiljalac);
                    Mec primljenoStanje = (Mec)Serijalizacija.IzBajtova(bafer, primljeno);

                    // Datagrami mogu stići preko reda, pa se starije stanje odbacuje
                    if (stanje == null || primljenoStanje.RedniBrojStanja > stanje.RedniBrojStanja)
                    {
                        stanje = primljenoStanje;
                        novo = true;
                    }
                }
                catch (SocketException e) when (JePrivremena(e))
                {
                    // Windows ovako javlja da UDP port na serveru nije (ili više nije) otvoren
                }
            }
            return novo;
        }

        private static bool JePrivremena(SocketException e)
        {
            return e.SocketErrorCode == SocketError.ConnectionReset || e.SocketErrorCode == SocketError.WouldBlock;
        }

        private void PrikaziStanje(Mec mec)
        {
            // \r vraća kursor na početak reda, pa se ispis osvežava u istom redu
            Console.Write("\rLoptica: ({0,2}, {1,2})  Reket: {2,2}  Rezultat: {3} : {4}   ", mec.LopticaX, mec.LopticaY,
                obavestenje.Strana == 1 ? mec.Reket1Y : mec.Reket2Y, mec.Poeni1, mec.Poeni2);
        }

        private static void PrikaziKraj(Mec mec)
        {
            Console.WriteLine();
            Console.WriteLine("{0} Rezultat: {1} : {2}",
                mec.Status == StatusIgre.Prekinut ? "Meč je prekinut." : "Kraj meča.", mec.Poeni1, mec.Poeni2);
        }
    }
}
