using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using Common;

namespace Server
{
    internal class ServerProgram
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;     // zbog č, ć, š, ž, đ

            try
            {
                List<PovezaniIgrac> igraci = new PrijavaIgraca().PrimiIgrace();

                Console.WriteLine();
                Console.WriteLine("Prijava je završena. Igrači:");
                foreach (PovezaniIgrac igrac in igraci)
                    Console.WriteLine("{0,-4}{1} {2}", igrac.Igrac.Id, igrac.Igrac.Ime, igrac.Igrac.Prezime);

                // Ovde se u Fazama 3 i 5 pokreće Turnir

                foreach (PovezaniIgrac igrac in igraci)
                    igrac.Zatvori();
            }
            catch (SocketException e) when (e.SocketErrorCode == SocketError.AddressAlreadyInUse)
            {
                Console.WriteLine("Port {0} je zauzet. Da li je server već pokrenut?", Konstante.TCP_PORT);
            }
            catch (SocketException e)
            {
                Console.WriteLine("Mrežna greška: {0}", e.SocketErrorCode);
            }

            Console.WriteLine("Pritisnite bilo koji taster za izlaz.");
            Console.ReadKey(true);
        }
    }
}
