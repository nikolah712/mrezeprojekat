using System.Net.Sockets;
using Common;

namespace Server
{
    // Igrač i njegova TCP utičnica.
    // Klasa Igrac se šalje kroz mrežu, a utičnica ne može da se serijalizuje, zato je odvojena ovde.
    internal class PovezaniIgrac
    {
        public Socket Uticnica { get; private set; }
        public Igrac Igrac { get; set; }                // null dok se klijent ne prijavi
        public bool Prisutan { get; private set; }      // false kada slanje ne uspe

        public PovezaniIgrac(Socket uticnica)
        {
            Uticnica = uticnica;
            Prisutan = true;
        }

        // Vraća false ako je veza prekinuta, da jedan igrač ne bi oborio ceo server
        public bool Posalji(Poruka poruka)
        {
            if (!Prisutan)
                return false;

            try
            {
                TcpKomunikacija.Posalji(Uticnica, poruka);
            }
            catch (SocketException)
            {
                Prisutan = false;
            }
            return Prisutan;
        }

        public void Zatvori()
        {
            Prisutan = false;
            try
            {
                Uticnica.Shutdown(SocketShutdown.Both);
            }
            catch (SocketException)
            {
                // druga strana je već prekinula vezu
            }
            Uticnica.Close();
        }
    }
}
