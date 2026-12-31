using System;
using System.Net.Sockets;
using System.IO;

namespace Common
{
    public static class TcpKomunikacija
    {
        private const int NAJVECA_PORUKA = 64 * 1024;
        private const int CEKANJE_US = 5000000;

        public static void Posalji(Socket s, Poruka p)
        {
            byte[] telo = Serijalizacija.UBajtove(p);
            byte[] paket = new byte[4 + telo.Length];
            BitConverter.GetBytes(telo.Length).CopyTo(paket, 0);
            telo.CopyTo(paket, 4);

            int poslato = 0;

            while (poslato < paket.Length)
            {
                if (!s.Poll(CEKANJE_US, SelectMode.SelectWrite))
                    throw new SocketException((int)SocketError.TimedOut);
                poslato += s.Send(paket, poslato, paket.Length - poslato, SocketFlags.None);
            }
        }



        private static byte[] PrimiTacno(Socket s, int n)
        {
            byte[] buffer = new byte[n];
            int primljeno = 0;
            while (primljeno < n)
            {
                if (!s.Poll(CEKANJE_US, SelectMode.SelectRead))
                    throw new SocketException((int)SocketError.TimedOut);
                int k = s.Receive(buffer, primljeno, n - primljeno, SocketFlags.None);
                if (k == 0)
                    return null;
                primljeno += k;
            }
            return buffer;
        }

        public static bool ImaPoruke(Socket s)
        {
            return s.Poll(0, SelectMode.SelectRead);
        }

        public static Poruka Primi(Socket s)
        {
            try
            {
                byte[] zaglavlje = PrimiTacno(s, 4);
                if (zaglavlje == null)
                    return null;
                int duzina = BitConverter.ToInt32(zaglavlje, 0);
                if (duzina <= 0 || duzina > NAJVECA_PORUKA)
                    throw new InvalidDataException("Neispravna duzina poruke");

                byte[] telo = PrimiTacno(s, duzina);
                if (telo == null)
                    return null;
                return (Poruka)Serijalizacija.IzBajtova(telo, duzina);
            }
            catch (SocketException e) when (e.SocketErrorCode == SocketError.ConnectionReset)
            {
                return null;
            }
        }


    }
}
