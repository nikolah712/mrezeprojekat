namespace Common
{
    // Zajedničke vrednosti za server i klijent. Menjati samo uz dogovor.
    public static class Konstante
    {
        // Mreža
        public const int TCP_PORT = 19010;
        public const int UDP_PORT_OSNOVA = 15000;

        // Teren
        public const int VISINA = 20;
        public const int SIRINA = 40;
        public const int VISINA_REKETA = 4;

        // Igra
        public const int CIKLUS_MS = 80;
        public const int POENA_ZA_POBEDU = 10;
    }
}
