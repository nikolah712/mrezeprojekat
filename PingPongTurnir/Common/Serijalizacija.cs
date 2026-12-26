using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Common
{
    //pretvaranje objekta u bajtove za slanje kroz mrežu i nazad
    public static class Serijalizacija
    {
        public static byte[] UBajtove(object objekat)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(ms, objekat);
                return ms.ToArray();
            }
        }

        // duzina = broj stvarno primljenih bajtova; bafer može biti veći od poruke
        public static object IzBajtova(byte[] podaci, int duzina)
        {
            using (MemoryStream ms = new MemoryStream(podaci, 0, duzina))
            {
                BinaryFormatter formatter = new BinaryFormatter();
                return formatter.Deserialize(ms);
            }
        }
    }
}
