using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using MySql.Data.MySqlClient;

namespace ZineErreserba
{
    internal sealed class PelikulaInfo
    {
        public int Id { get; set; }
        public string Izenburua { get; set; }
        public int EserlekuKopurua { get; set; }
        public bool Ezabatuta { get; set; }
        public string KartelFitxategia { get; set; }
        public int ErreserbatutakoEserlekuak { get; set; }
        public int EserlekuLibreak { get { return EserlekuKopurua - ErreserbatutakoEserlekuak; } }
    }

    internal static class DatuBasea
    {
        private const string DatuBaseIzena = "ZineErreserba";

        private static readonly string KartelKarpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Kartelak");

        private static string Konexioa
        {
            get { return ConfigurationManager.ConnectionStrings["ZineErreserbaMySql"].ConnectionString; }
        }

        private static string ZerbitzariKonexioa
        {
            get
            {
                MySqlConnectionStringBuilder eraikitzailea = new MySqlConnectionStringBuilder(Konexioa);
                eraikitzailea.Database = string.Empty;
                return eraikitzailea.ConnectionString;
            }
        }

        public static void Hasieratu()
        {
            Directory.CreateDirectory(KartelKarpeta);
            ZiurtatuDatuBasea();
            ZiurtatuTaulak();
            HasierakoPelikulakSortu();
        }

        public static DataTable LortuPelikulaAktiboenTaula()
        {
            return Kontsultatu(@"
                SELECT
                    p.Id,
                    p.Izenburua AS Pelikula,
                    p.EserlekuKopurua AS Eserlekuak,
                    p.EserlekuKopurua - IFNULL(COUNT(ee.Id), 0) AS Libreak,
                    p.KartelFitxategia
                FROM Pelikulak p
                LEFT JOIN Erreserbak e ON e.PelikulaId = p.Id
                LEFT JOIN ErreserbakoEserlekuak ee ON ee.ErreserbaId = e.Id
                WHERE p.Ezabatuta = 0
                GROUP BY p.Id, p.Izenburua, p.EserlekuKopurua, p.KartelFitxategia
                ORDER BY p.Izenburua;");
        }

        public static DataTable LortuKudeaketaTaula()
        {
            return Kontsultatu(@"
                SELECT
                    p.Id,
                    p.Izenburua AS Pelikula,
                    p.EserlekuKopurua AS Eserlekuak,
                    IFNULL(COUNT(ee.Id), 0) AS Erreserbatuta,
                    p.EserlekuKopurua - IFNULL(COUNT(ee.Id), 0) AS Libreak,
                    CASE WHEN p.Ezabatuta = 1 THEN 'Bai' ELSE 'Ez' END AS Ezabatuta,
                    p.KartelFitxategia
                FROM Pelikulak p
                LEFT JOIN Erreserbak e ON e.PelikulaId = p.Id
                LEFT JOIN ErreserbakoEserlekuak ee ON ee.ErreserbaId = e.Id
                GROUP BY p.Id, p.Izenburua, p.EserlekuKopurua, p.Ezabatuta, p.KartelFitxategia
                ORDER BY p.Izenburua;");
        }

        public static PelikulaInfo LortuPelikula(int pelikulaId)
        {
            using (MySqlConnection konexioa = IrekiKonexioa())
            using (MySqlCommand komandoa = new MySqlCommand(@"
                SELECT
                    p.Id,
                    p.Izenburua,
                    p.EserlekuKopurua,
                    p.Ezabatuta,
                    p.KartelFitxategia,
                    IFNULL(COUNT(ee.Id), 0) AS ErreserbatutakoEserlekuak
                FROM Pelikulak p
                LEFT JOIN Erreserbak e ON e.PelikulaId = p.Id
                LEFT JOIN ErreserbakoEserlekuak ee ON ee.ErreserbaId = e.Id
                WHERE p.Id = @Id
                GROUP BY p.Id, p.Izenburua, p.EserlekuKopurua, p.Ezabatuta, p.KartelFitxategia;", konexioa))
            {
                komandoa.Parameters.AddWithValue("@Id", pelikulaId);
                using (MySqlDataReader irakurgailua = komandoa.ExecuteReader())
                {
                    if (!irakurgailua.Read())
                    {
                        return null;
                    }

                    return new PelikulaInfo
                    {
                        Id = irakurgailua.GetInt32(0),
                        Izenburua = irakurgailua.GetString(1),
                        EserlekuKopurua = irakurgailua.GetInt32(2),
                        Ezabatuta = irakurgailua.GetBoolean(3),
                        KartelFitxategia = irakurgailua.GetString(4),
                        ErreserbatutakoEserlekuak = Convert.ToInt32(irakurgailua.GetValue(5))
                    };
                }
            }
        }

        public static void PelikulaSortu(string izenburua, int eserlekuKopurua)
        {
            string kartelFitxategia = SortuKartelFitxategiIzena(izenburua);

            Exekutatu(@"
                INSERT INTO Pelikulak (Izenburua, EserlekuKopurua, Ezabatuta, KartelFitxategia, SortzeData, AldatzeData)
                VALUES (@Izenburua, @EserlekuKopurua, 0, @KartelFitxategia, NOW(), NOW());",
                new MySqlParameter("@Izenburua", izenburua),
                new MySqlParameter("@EserlekuKopurua", eserlekuKopurua),
                new MySqlParameter("@KartelFitxategia", kartelFitxategia));

            AuditoriarenErregistroa.Idatzi("SORTU", "Pelikula sortuta: " + izenburua + ", eserlekuak: " + eserlekuKopurua);
        }

        public static void PelikulaAldatu(int id, string izenburua, int eserlekuKopurua)
        {
            PelikulaInfo pelikula = LortuPelikula(id);
            if (pelikula == null)
            {
                throw new InvalidOperationException("Pelikula ez da aurkitu.");
            }

            if (eserlekuKopurua < pelikula.ErreserbatutakoEserlekuak)
            {
                throw new InvalidOperationException("Ezin da eserleku kopurua jaitsi: dagoeneko " + pelikula.ErreserbatutakoEserlekuak + " eserleku erreserbatuta daude.");
            }

            string kartelFitxategia = SortuKartelFitxategiIzena(izenburua);

            Exekutatu(@"
                UPDATE Pelikulak
                SET Izenburua = @Izenburua, EserlekuKopurua = @EserlekuKopurua, KartelFitxategia = @KartelFitxategia, AldatzeData = NOW()
                WHERE Id = @Id;",
                new MySqlParameter("@Id", id),
                new MySqlParameter("@Izenburua", izenburua),
                new MySqlParameter("@EserlekuKopurua", eserlekuKopurua),
                new MySqlParameter("@KartelFitxategia", kartelFitxategia));

            AuditoriarenErregistroa.Idatzi("ALDATU", "Pelikula eguneratuta: Id=" + id + ", izenburua=" + izenburua + ", eserlekuak=" + eserlekuKopurua);
        }

        public static void SoftDeleteEgin(int id)
        {
            Exekutatu("UPDATE Pelikulak SET Ezabatuta = 1, AldatzeData = NOW() WHERE Id = @Id;", new MySqlParameter("@Id", id));
            AuditoriarenErregistroa.Idatzi("EZABAKETA LOGIKOA", "Pelikula logikoki ezabatuta: Id=" + id);
        }

        public static void Berreskuratu(int id)
        {
            Exekutatu("UPDATE Pelikulak SET Ezabatuta = 0, AldatzeData = NOW() WHERE Id = @Id;", new MySqlParameter("@Id", id));
            AuditoriarenErregistroa.Idatzi("BERRESKURATU", "Pelikula berreskuratuta: Id=" + id);
        }

        public static void HardDeleteEgin(int id)
        {
            Exekutatu("DELETE FROM Pelikulak WHERE Id = @Id;", new MySqlParameter("@Id", id));
            AuditoriarenErregistroa.Idatzi("EZABAKETA FISIKOA", "Pelikula fisikoki ezabatuta: Id=" + id);
        }

        public static void ErreserbaEgin(int pelikulaId, string erreserbaIzena, int kopurua)
        {
            if (kopurua < 1 || kopurua > 5)
            {
                throw new InvalidOperationException("Erreserba bakoitzean 1 eta 5 eserleku artean gorde daitezke.");
            }

            PelikulaInfo pelikula = LortuPelikula(pelikulaId);
            if (pelikula == null || pelikula.Ezabatuta)
            {
                throw new InvalidOperationException("Pelikula ez dago erabilgarri.");
            }

            if (pelikula.EserlekuLibreak < kopurua)
            {
                throw new InvalidOperationException("Ez dago eserleku libre nahikorik.");
            }

            List<int> eserlekuak = Enumerable.Range(1, pelikula.EserlekuKopurua).ToList();
            foreach (int okupatua in LortuOkupatutakoEserlekuak(pelikulaId))
            {
                eserlekuak.Remove(okupatua);
            }

            using (MySqlConnection konexioa = IrekiKonexioa())
            using (MySqlTransaction transakzioa = konexioa.BeginTransaction())
            {
                int erreserbaId;
                using (MySqlCommand komandoa = new MySqlCommand(@"
                    INSERT INTO Erreserbak (PelikulaId, ErreserbaIzena, EserlekuKopurua, SortzeData)
                    VALUES (@PelikulaId, @ErreserbaIzena, @EserlekuKopurua, NOW());
                    SELECT LAST_INSERT_ID();", konexioa, transakzioa))
                {
                    komandoa.Parameters.AddWithValue("@PelikulaId", pelikulaId);
                    komandoa.Parameters.AddWithValue("@ErreserbaIzena", erreserbaIzena);
                    komandoa.Parameters.AddWithValue("@EserlekuKopurua", kopurua);
                    erreserbaId = Convert.ToInt32(komandoa.ExecuteScalar());
                }

                for (int i = 0; i < kopurua; i++)
                {
                    using (MySqlCommand komandoa = new MySqlCommand(@"
                        INSERT INTO ErreserbakoEserlekuak (ErreserbaId, EserlekuZenbakia)
                        VALUES (@ErreserbaId, @EserlekuZenbakia);", konexioa, transakzioa))
                    {
                        komandoa.Parameters.AddWithValue("@ErreserbaId", erreserbaId);
                        komandoa.Parameters.AddWithValue("@EserlekuZenbakia", eserlekuak[i]);
                        komandoa.ExecuteNonQuery();
                    }
                }

                transakzioa.Commit();
                AuditoriarenErregistroa.Idatzi("ERRESERBA", "Pelikula=" + pelikula.Izenburua + ", izena=" + erreserbaIzena + ", kopurua=" + kopurua, erreserbaIzena);
            }
        }

        public static string LortuKartelBidea(string kartelFitxategia)
        {
            if (string.IsNullOrWhiteSpace(kartelFitxategia))
            {
                return string.Empty;
            }

            return Path.IsPathRooted(kartelFitxategia) ? kartelFitxategia : Path.Combine(KartelKarpeta, kartelFitxategia);
        }

        private static void ZiurtatuDatuBasea()
        {
            using (MySqlConnection konexioa = new MySqlConnection(ZerbitzariKonexioa))
            {
                konexioa.Open();
                string sql = string.Format(
                    "CREATE DATABASE IF NOT EXISTS `{0}` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",
                    DatuBaseIzena);

                using (MySqlCommand komandoa = new MySqlCommand(sql, konexioa))
                {
                    komandoa.ExecuteNonQuery();
                }
            }
        }

        private static void ZiurtatuTaulak()
        {
            Exekutatu(@"
                CREATE TABLE IF NOT EXISTS Pelikulak (
                        Id INT AUTO_INCREMENT PRIMARY KEY,
                        Izenburua NVARCHAR(120) NOT NULL,
                        EserlekuKopurua INT NOT NULL,
                        Ezabatuta BOOLEAN NOT NULL DEFAULT 0,
                        KartelFitxategia NVARCHAR(255) NOT NULL,
                        SortzeData DATETIME NOT NULL,
                        AldatzeData DATETIME NOT NULL
                    );

                CREATE TABLE IF NOT EXISTS Erreserbak (
                        Id INT AUTO_INCREMENT PRIMARY KEY,
                        PelikulaId INT NOT NULL,
                        ErreserbaIzena NVARCHAR(120) NOT NULL,
                        EserlekuKopurua INT NOT NULL,
                        SortzeData DATETIME NOT NULL,
                        CONSTRAINT FK_Erreserbak_Pelikulak FOREIGN KEY (PelikulaId)
                            REFERENCES Pelikulak(Id) ON DELETE CASCADE
                    );

                CREATE TABLE IF NOT EXISTS ErreserbakoEserlekuak (
                        Id INT AUTO_INCREMENT PRIMARY KEY,
                        ErreserbaId INT NOT NULL,
                        EserlekuZenbakia INT NOT NULL,
                        CONSTRAINT FK_ErreserbakoEserlekuak_Erreserbak FOREIGN KEY (ErreserbaId)
                            REFERENCES Erreserbak(Id) ON DELETE CASCADE,
                        CONSTRAINT UQ_ErreserbakoEserlekua UNIQUE (ErreserbaId, EserlekuZenbakia)
                    );");
        }

        private static void HasierakoPelikulakSortu()
        {
            int kopurua = Convert.ToInt32(Eskalarra("SELECT COUNT(*) FROM Pelikulak;"));
            if (kopurua > 0)
            {
                return;
            }

            object[,] pelikulak =
            {
                { "Sinners", 80, "sinners.jpg" },
                { "Gladiator", 65, "gladiator.png" },
                { "Interstellar", 90, "interstellar.jpg" },
                { "7 vírgenes", 70, "7-virgenes.jpg" },
                { "Pulp Fiction", 75, "pulp-fiction.jpg" },
                { "Forrest Gump", 60, "forrest-gump.jpg" },
                { "Titanic", 85, "titanic.png" },
                { "Jurassic Park", 72, "jurassic-park.jpg" },
                { "Avatar", 68, "avatar.jpg" },
                { "The Lord of the Rings: The Fellowship of the Ring", 100, "the-lord-of-the-rings-the-fellowship-of-the-ring.jpg" }
            };

            for (int i = 0; i < pelikulak.GetLength(0); i++)
            {
                string izenburua = (string)pelikulak[i, 0];
                int eserlekuak = (int)pelikulak[i, 1];
                string kartelFitxategia = Path.Combine(KartelKarpeta, (string)pelikulak[i, 2]);

                Exekutatu(@"
                    INSERT INTO Pelikulak (Izenburua, EserlekuKopurua, Ezabatuta, KartelFitxategia, SortzeData, AldatzeData)
                    VALUES (@Izenburua, @EserlekuKopurua, 0, @KartelFitxategia, NOW(), NOW());",
                    new MySqlParameter("@Izenburua", izenburua),
                    new MySqlParameter("@EserlekuKopurua", eserlekuak),
                    new MySqlParameter("@KartelFitxategia", kartelFitxategia));
            }

            AuditoriarenErregistroa.Idatzi("HASIERAKO DATUAK", "Hasierako 10 pelikulak eta kartelak sortuta.");
        }

        private static IEnumerable<int> LortuOkupatutakoEserlekuak(int pelikulaId)
        {
            DataTable taula = Kontsultatu(@"
                SELECT ee.EserlekuZenbakia
                FROM ErreserbakoEserlekuak ee
                INNER JOIN Erreserbak e ON e.Id = ee.ErreserbaId
                WHERE e.PelikulaId = @PelikulaId
                ORDER BY ee.EserlekuZenbakia;",
                new MySqlParameter("@PelikulaId", pelikulaId));

            foreach (DataRow errenkada in taula.Rows)
            {
                yield return Convert.ToInt32(errenkada["EserlekuZenbakia"]);
            }
        }

        private static DataTable Kontsultatu(string sql, params MySqlParameter[] parametroak)
        {
            using (MySqlConnection konexioa = IrekiKonexioa())
            using (MySqlCommand komandoa = new MySqlCommand(sql, konexioa))
            using (MySqlDataAdapter moldagailua = new MySqlDataAdapter(komandoa))
            {
                komandoa.Parameters.AddRange(parametroak);
                DataTable taula = new DataTable();
                moldagailua.Fill(taula);
                return taula;
            }
        }

        private static object Eskalarra(string sql, params MySqlParameter[] parametroak)
        {
            using (MySqlConnection konexioa = IrekiKonexioa())
            using (MySqlCommand komandoa = new MySqlCommand(sql, konexioa))
            {
                komandoa.Parameters.AddRange(parametroak);
                return komandoa.ExecuteScalar();
            }
        }

        private static void Exekutatu(string sql, params MySqlParameter[] parametroak)
        {
            using (MySqlConnection konexioa = IrekiKonexioa())
            using (MySqlCommand komandoa = new MySqlCommand(sql, konexioa))
            {
                komandoa.Parameters.AddRange(parametroak);
                komandoa.ExecuteNonQuery();
            }
        }

        private static MySqlConnection IrekiKonexioa()
        {
            MySqlConnection konexioa = new MySqlConnection(Konexioa);
            konexioa.Open();
            return konexioa;
        }

        private static string SortuKartelFitxategiIzena(string izenburua)
        {
            string garbia = new string(izenburua.ToLowerInvariant().Select(c => char.IsLetterOrDigit(c) ? c : '-').ToArray());
            while (garbia.Contains("--"))
            {
                garbia = garbia.Replace("--", "-");
            }

            return garbia.Trim('-') + ".png";
        }
    }
}
