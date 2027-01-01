using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Common;

namespace Client
{
    internal class ClientProgram
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;    // zbog č, ć, š, ž, đ

            Socket clientSocket = PrijavaKlijenta.PrijaviSe(args);
            if (clientSocket != null)
            {
                try
                {
                    PrimajPoruke(clientSocket);
                    clientSocket.Shutdown(SocketShutdown.Both);
                }
                catch (SocketException e)
                {
                    Console.WriteLine("Greška u komunikaciji: {0}", e.SocketErrorCode);
                }
                catch (InvalidDataException e)
                {
                    Console.WriteLine(e.Message);
                }
                clientSocket.Close();
            }

            Console.WriteLine("Pritisnite bilo koji taster za izlaz.");
            Console.ReadKey(true);
        }

 
        private static void PrimajPoruke(Socket clientSocket)
        {
            while (true)
            {
                if (TcpKomunikacija.ImaPoruke(clientSocket))
                {
                    Poruka poruka = TcpKomunikacija.Primi(clientSocket);
                    if (poruka == null)
                    {
                        Console.WriteLine("Server je zatvorio vezu.");
                        return;
                    }
                    if (poruka.Tip == TipPoruke.PocetakMeca)
                    {
                        if (!new IgraKlijent(clientSocket, (ObavestenjeOMecu)poruka.Sadrzaj).Igraj())
                        {
                            Console.WriteLine("Server je zatvorio vezu.");
                            return;
                        }
                    }
                    else
                    {
                        ObradiPoruku(poruka);
                    }
                }
                else
                {
                    Thread.Sleep(10);       // bez pauze petlja zauzima celo jezgro procesora
                }
            }
        }

        private static void ObradiPoruku(Poruka poruka)
        {
            switch (poruka.Tip)
            {
                case TipPoruke.PocetniPodaci:
                    IspisiPocetnePodatke((PocetniPodaci)poruka.Sadrzaj);
                    break;
                default:
                    Console.WriteLine("Primljena poruka: {0}", poruka.Tip);
                    break;
            }
        }

        private static void IspisiPocetnePodatke(PocetniPodaci podaci)
        {
            Console.WriteLine();
            Console.WriteLine("Prijavljeni igrači:");
            foreach (Igrac igrac in podaci.Igraci)
                Console.WriteLine("{0,-4}{1} {2}", igrac.Id, igrac.Ime, igrac.Prezime);

            Mec mec = podaci.Mec;
            Console.WriteLine("Meč: {0}, loptica ({1}, {2}), reketi {3} i {4}, rezultat {5} : {6}",
                mec.Status, mec.LopticaX, mec.LopticaY, mec.Reket1Y, mec.Reket2Y, mec.Poeni1, mec.Poeni2);
        }
    }
}