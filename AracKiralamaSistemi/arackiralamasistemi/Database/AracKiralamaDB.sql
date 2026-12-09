IF DB_ID(N'AracKiralamaDB') IS NULL
BEGIN
    CREATE DATABASE AracKiralamaDB;
END
GO

USE AracKiralamaDB;
GO

IF OBJECT_ID(N'dbo.Kiralamalar', N'U') IS NOT NULL
    DROP TABLE dbo.Kiralamalar;
GO

IF OBJECT_ID(N'dbo.Araclar', N'U') IS NOT NULL
    DROP TABLE dbo.Araclar;
GO

CREATE TABLE dbo.Araclar
(
    AracId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Marka NVARCHAR(50) NOT NULL,
    Model NVARCHAR(50) NOT NULL,
    Renk NVARCHAR(30) NOT NULL,
    UretimYili INT NOT NULL,
    GunlukUcret DECIMAL(10,2) NOT NULL,
    KapiSayisi INT NOT NULL,
    YakitTuru NVARCHAR(30) NOT NULL,
    VitesTuru NVARCHAR(30) NOT NULL,
    Durum NVARCHAR(20) NOT NULL CONSTRAINT DF_Araclar_Durum DEFAULT N'Müsait'
);
GO

CREATE TABLE dbo.Kiralamalar
(
    KiralamaId INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    AracId INT NOT NULL,
    MusteriAdSoyad NVARCHAR(100) NOT NULL,
    Telefon NVARCHAR(20) NOT NULL,
    BaslangicTarihi DATETIME NOT NULL,
    GunSayisi INT NOT NULL,
    ToplamUcret DECIMAL(10,2) NOT NULL,
    TeslimDurumu NVARCHAR(20) NOT NULL CONSTRAINT DF_Kiralamalar_Teslim DEFAULT N'Kirada',
    CONSTRAINT FK_Kiralamalar_Araclar FOREIGN KEY (AracId) REFERENCES dbo.Araclar(AracId)
);
GO
