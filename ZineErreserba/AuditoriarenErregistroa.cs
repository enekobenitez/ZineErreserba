using System;
using System.IO;

namespace ZineErreserba
{
    internal static class AuditoriarenErregistroa
    {
        public static string FitxategiBidea
        {
            get
            {
                string proiektuKarpeta = LortuProiektuKarpeta();
                Directory.CreateDirectory(proiektuKarpeta);
                return Path.Combine(proiektuKarpeta, "ZineKudeaketa.txt");
            }
        }

        private static string LortuProiektuKarpeta()
        {
            DirectoryInfo karpeta = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);

            while (karpeta != null)
            {
                if (File.Exists(Path.Combine(karpeta.FullName, "ZineErreserba.csproj")))
                {
                    return karpeta.FullName;
                }

                karpeta = karpeta.Parent;
            }

            return AppDomain.CurrentDomain.BaseDirectory;
        }

        public static void Idatzi(string mugimendua, string xehetasunak, string erabiltzailea = "")
        {
            string lerroa = string.Format(
                "[{0:yyyy-MM-dd HH:mm:ss}] {1} | {2}",
                DateTime.Now,
                mugimendua,
                xehetasunak);

            File.AppendAllText(FitxategiBidea, lerroa + Environment.NewLine);
        }
    }
}
