using System.Xml.Linq;
using MySql.Data.MySqlClient;

string erroa = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
string appConfigBidea = Path.Combine(erroa, "ZineErreserba", "App.config");

XDocument dokumentua = XDocument.Load(appConfigBidea);
string konexioKatea = dokumentua
    .Descendants("add")
    .First(e => (string?)e.Attribute("name") == "ZineErreserbaMySql")
    .Attribute("connectionString")!
    .Value;

MySqlConnectionStringBuilder zerbitzaria = new MySqlConnectionStringBuilder(konexioKatea)
{
    Database = string.Empty
};

using (MySqlConnection konexioa = new MySqlConnection(zerbitzaria.ConnectionString))
{
    konexioa.Open();
    using MySqlCommand komandoa = new MySqlCommand(
        "CREATE DATABASE IF NOT EXISTS `ZineErreserba` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;",
        konexioa);
    komandoa.ExecuteNonQuery();
}

using (MySqlConnection konexioa = new MySqlConnection(konexioKatea))
{
    konexioa.Open();
    string kartelKarpeta = @"C:\Users\eneko\OneDrive\Escritorio\ZineErreserba\ZineErreserba\Kartelak";

    Exekutatu(konexioa, @"
        CREATE TABLE IF NOT EXISTS Pelikulak (
            Id INT AUTO_INCREMENT PRIMARY KEY,
            Izenburua VARCHAR(120) NOT NULL,
            EserlekuKopurua INT NOT NULL,
            Ezabatuta BOOLEAN NOT NULL DEFAULT 0,
            KartelFitxategia VARCHAR(255) NOT NULL,
            SortzeData DATETIME NOT NULL,
            AldatzeData DATETIME NOT NULL
        );");

    Exekutatu(konexioa, @"
        CREATE TABLE IF NOT EXISTS Erreserbak (
            Id INT AUTO_INCREMENT PRIMARY KEY,
            PelikulaId INT NOT NULL,
            ErreserbaIzena VARCHAR(120) NOT NULL,
            EserlekuKopurua INT NOT NULL,
            SortzeData DATETIME NOT NULL,
            CONSTRAINT FK_Erreserbak_Pelikulak FOREIGN KEY (PelikulaId)
                REFERENCES Pelikulak(Id) ON DELETE CASCADE
        );");

    Exekutatu(konexioa, @"
        CREATE TABLE IF NOT EXISTS ErreserbakoEserlekuak (
            Id INT AUTO_INCREMENT PRIMARY KEY,
            ErreserbaId INT NOT NULL,
            EserlekuZenbakia INT NOT NULL,
            CONSTRAINT FK_ErreserbakoEserlekuak_Erreserbak FOREIGN KEY (ErreserbaId)
                REFERENCES Erreserbak(Id) ON DELETE CASCADE,
            CONSTRAINT UQ_ErreserbakoEserlekua UNIQUE (ErreserbaId, EserlekuZenbakia)
        );");

    Exekutatu(konexioa, "DELETE FROM ErreserbakoEserlekuak;");
    Exekutatu(konexioa, "DELETE FROM Erreserbak;");
    Exekutatu(konexioa, "DELETE FROM Pelikulak;");

    GehituPelikula(konexioa, "Sinners", 80, Path.Combine(kartelKarpeta, "sinners.jpg"));
    GehituPelikula(konexioa, "Gladiator", 65, Path.Combine(kartelKarpeta, "gladiator.png"));
    GehituPelikula(konexioa, "Interstellar", 90, Path.Combine(kartelKarpeta, "interstellar.jpg"));
    GehituPelikula(konexioa, "7 vírgenes", 70, Path.Combine(kartelKarpeta, "7-virgenes.jpg"));
    GehituPelikula(konexioa, "Pulp Fiction", 75, Path.Combine(kartelKarpeta, "pulp-fiction.jpg"));
    GehituPelikula(konexioa, "Forrest Gump", 60, Path.Combine(kartelKarpeta, "forrest-gump.jpg"));
    GehituPelikula(konexioa, "Titanic", 85, Path.Combine(kartelKarpeta, "titanic.png"));
    GehituPelikula(konexioa, "Jurassic Park", 72, Path.Combine(kartelKarpeta, "jurassic-park.jpg"));
    GehituPelikula(konexioa, "Avatar", 68, Path.Combine(kartelKarpeta, "avatar.jpg"));
    GehituPelikula(konexioa, "The Lord of the Rings: The Fellowship of the Ring", 100, Path.Combine(kartelKarpeta, "the-lord-of-the-rings-the-fellowship-of-the-ring.jpg"));
}

Console.WriteLine("ZineErreserba datu-basea prest dago.");

static void Exekutatu(MySqlConnection konexioa, string sql)
{
    using MySqlCommand komandoa = new MySqlCommand(sql, konexioa);
    komandoa.ExecuteNonQuery();
}

static void GehituPelikula(MySqlConnection konexioa, string izenburua, int eserlekuak, string kartelBidea)
{
    using MySqlCommand komandoa = new MySqlCommand(@"
        INSERT INTO Pelikulak (Izenburua, EserlekuKopurua, Ezabatuta, KartelFitxategia, SortzeData, AldatzeData)
        VALUES (@Izenburua, @EserlekuKopurua, 0, @KartelFitxategia, NOW(), NOW());", konexioa);
    komandoa.Parameters.AddWithValue("@Izenburua", izenburua);
    komandoa.Parameters.AddWithValue("@EserlekuKopurua", eserlekuak);
    komandoa.Parameters.AddWithValue("@KartelFitxategia", kartelBidea);
    komandoa.ExecuteNonQuery();
}
