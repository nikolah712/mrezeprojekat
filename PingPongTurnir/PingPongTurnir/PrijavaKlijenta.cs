using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using Common;

namespace Client
{
    internal class PrijavaKlijenta
    {
        public static Socket PrijaviSe(string[] args)
        {
            string ip, ime, prezime;
            if (args.Length >= 3)
            {
                ip = args[0];
                ime = args[1];
                prezime = args[2];
            }
            else
            {
                Console.Write("IP adresa servera (Enter = 127.0.0.1): ");
                ip = Console.ReadLine();
                Console.Write("Ime: ");
                ime = Console.ReadLine();
                Console.Write("Prezime: ");
                prezime = Console.ReadLine();
            }

            if (string.IsNullOrWhiteSpace(ip)) ip = "127.0.0.1";

            IPAddress adresa;
            if (!IPAddress.TryParse(ip, out adresa))
            {
                Console.WriteLine("Neispravna IP adresa.");
                return null;
            }

            Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            try
            {
                clientSocket.Connect(new IPEndPoint(adresa, Konstante.TCP_PORT));
                clientSocket.Blocking = false;   

                Igrac igrac = new Igrac { Ime = ime, Prezime = prezime };
                TcpKomunikacija.Posalji(clientSocket, new Poruka { Tip = TipPoruke.Prijava, Sadrzaj = igrac });

                Poruka odgovor = TcpKomunikacija.Primi(clientSocket);
                if (odgovor != null && odgovor.Tip == TipPoruke.PotvrdaPrijave)
                {
                    Igrac prijavljen = (Igrac)odgovor.Sadrzaj;
                    Console.WriteLine("Prijava uspešna. Vaš Id je {0}.", prijavljen.Id);
                    return clientSocket;
                }

                if (odgovor != null && odgovor.Tip == TipPoruke.PrijavaOdbijena)
                    Console.WriteLine("Prijava odbijena: {0}", odgovor.Sadrzaj);
                else
                    Console.WriteLine("Server je prekinuo vezu.");
            }
            catch (SocketException e)
            {
                Console.WriteLine("Greška u komunikaciji sa serverom: {0}", e.SocketErrorCode);
            }
            catch (InvalidDataException e)
            {
                Console.WriteLine(e.Message);
            }

            clientSocket.Close();
            return null;
        }
    }
}