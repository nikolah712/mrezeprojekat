using System;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Common;

namespace Server
{
    // UDP utičnica i petlja igre (za sada trening: jedan igrač protiv zida)
    internal class MecServer
    {
        private const int CEKANJE_SPREMAN_MS = 10000;   // koliko se čeka da se igrač javi

        private readonly PovezaniIgrac igrac1;
        private readonly PovezaniIgrac igrac2;          // null u treningu
        private readonly Mec mec;
        private readonly SimulacijaMeca simulacija;
        private readonly Socket udpSocket1;
        private EndPoint adresa1;                       // null dok igrač ne pošalje SPREMAN

        public MecServer(PovezaniIgrac igrac1, PovezaniIgrac igrac2, int port1, int port2, int poenaZaPobedu)
        {
            this.igrac1 = igrac1;
            this.igrac2 = igrac2;
            mec = SimulacijaMeca.PocetnoStanje();
            simulacija = new SimulacijaMeca(mec, poenaZaPobedu, igrac2 == null);
            udpSocket1 = OtvoriUticnicu(port1);
        }

        // Igra meč do kraja i vraća završno stanje
        public Mec Odigraj()
        {
            try
            {
                if (SacekajIgraca())
                {
                    mec.Status = StatusIgre.UToku;
                    Petlja();
                }
                else
                {
                    mec.Status = StatusIgre.Prekinut;
                }
            }
            finally
            {
                udpSocket1.Close();                     // sledeći trening koristi isti port
            }
            return mec;
        }

        private static Socket OtvoriUticnicu(int port)
        {
            Socket udpSocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            try
            {
                udpSocket.Bind(new IPEndPoint(IPAddress.Any, port));
                udpSocket.Blocking = false;
                return udpSocket;
            }
            catch (SocketException)
            {
                udpSocket.Close();
                throw;
            }
        }

        // Vraća false ako se igrač ne javi na vreme ili prekine vezu
        private bool SacekajIgraca()
        {
            Stopwatch sat = Stopwatch.StartNew();
            while (sat.ElapsedMilliseconds < CEKANJE_SPREMAN_MS)
            {
                PrimiKomande();
                if (adresa1 != null)
                    return true;
                if (VezaPrekinuta(igrac1))
                    return false;
                Thread.Sleep(10);
            }
            return false;
        }

        private void Petlja()
        {
            Stopwatch sat = Stopwatch.StartNew();
            while (mec.Status == StatusIgre.UToku)
            {
                long pocetak = sat.ElapsedMilliseconds;

                PrimiKomande();
                simulacija.PomeriLopticu();             // postavlja Zavrsen na kraju meča
                if (VezaPrekinuta(igrac1))
                    mec.Status = StatusIgre.Prekinut;

                mec.RedniBrojStanja++;
                PosaljiStanje();
                Prikazi();

                int preostalo = Konstante.CIKLUS_MS - (int)(sat.ElapsedMilliseconds - pocetak);
                if (preostalo > 0)
                    Thread.Sleep(preostalo);            // manja potrošnja procesora
            }
        }

        // Čita sve pristigle komande, bez čekanja
        private void PrimiKomande()
        {
            byte[] bafer = new byte[512];
            while (udpSocket1.Poll(0, SelectMode.SelectRead))
            {
                try
                {
                    EndPoint posiljalac = new IPEndPoint(IPAddress.Any, 0);
                    int primljeno = udpSocket1.ReceiveFrom(bafer, ref posiljalac);
                    string komanda = Encoding.UTF8.GetString(bafer, 0, primljeno);

                    if (komanda == "SPREMAN" && adresa1 == null)
                        adresa1 = posiljalac;           // od sada znamo gde šaljemo stanje
                    else if (komanda == "GORE" && posiljalac.Equals(adresa1))
                        simulacija.PomeriReket(1, -1);
                    else if (komanda == "DOLE" && posiljalac.Equals(adresa1))
                        simulacija.PomeriReket(1, 1);
                }
                catch (SocketException e) when (e.SocketErrorCode == SocketError.ConnectionReset
                                             || e.SocketErrorCode == SocketError.MessageSize)
                {
                    // klijent je zatvorio utičnicu ili je datagram prevelik, nastavljamo
                }
            }
        }

        private void PosaljiStanje()
        {
            try
            {
                udpSocket1.SendTo(Serijalizacija.UBajtove(mec), adresa1);
            }
            catch (SocketException)
            {
                // izgubljeno stanje nije problem, sledeće stiže za 80 ms
            }
        }

        // Spremna za čitanje, a nema podataka = druga strana je zatvorila TCP vezu
        private static bool VezaPrekinuta(PovezaniIgrac igrac)
        {
            try
            {
                return igrac.Uticnica.Poll(0, SelectMode.SelectRead) && igrac.Uticnica.Available == 0;
            }
            catch (SocketException)
            {
                return true;
            }
        }

        private void Prikazi()
        {
            Console.Write("\rLoptica: ({0,2}, {1,2})  Reket: {2,2}  Rezultat: {3} : {4}   ",
                mec.LopticaX, mec.LopticaY, mec.Reket1Y, mec.Poeni1, mec.Poeni2);
        }
    }
}