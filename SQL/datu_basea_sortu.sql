CREATE DATABASE IF NOT EXISTS ZineErreserba
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE ZineErreserba;

CREATE TABLE IF NOT EXISTS Pelikulak (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Izenburua VARCHAR(120) NOT NULL,
    EserlekuKopurua INT NOT NULL,
    Ezabatuta BOOLEAN NOT NULL DEFAULT 0,
    KartelFitxategia VARCHAR(255) NOT NULL,
    SortzeData DATETIME NOT NULL,
    AldatzeData DATETIME NOT NULL
);

CREATE TABLE IF NOT EXISTS Erreserbak (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    PelikulaId INT NOT NULL,
    ErreserbaIzena VARCHAR(120) NOT NULL,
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
);

INSERT INTO Pelikulak (Izenburua, EserlekuKopurua, Ezabatuta, KartelFitxategia, SortzeData, AldatzeData)
VALUES
('Sinners', 80, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/sinners.jpg', NOW(), NOW()),
('Gladiator', 65, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/gladiator.png', NOW(), NOW()),
('Interstellar', 90, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/interstellar.jpg', NOW(), NOW()),
('7 vírgenes', 70, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/7-virgenes.jpg', NOW(), NOW()),
('Pulp Fiction', 75, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/pulp-fiction.jpg', NOW(), NOW()),
('Forrest Gump', 60, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/forrest-gump.jpg', NOW(), NOW()),
('Titanic', 85, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/titanic.png', NOW(), NOW()),
('Jurassic Park', 72, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/jurassic-park.jpg', NOW(), NOW()),
('Avatar', 68, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/avatar.jpg', NOW(), NOW()),
('The Lord of the Rings: The Fellowship of the Ring', 100, 0, 'C:/Users/eneko/OneDrive/Escritorio/ZineErreserba/ZineErreserba/Kartelak/the-lord-of-the-rings-the-fellowship-of-the-ring.jpg', NOW(), NOW());
