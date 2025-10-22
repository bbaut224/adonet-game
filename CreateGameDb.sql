-- CreateGameDb.sql
CREATE DATABASE GameDemo;
GO

USE GameDemo;
GO

-- Таблица игроков (опционально)
CREATE TABLE Players (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL
);

-- Таблица результатов
CREATE TABLE Scores (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PlayerId INT NULL,
    PlayerName NVARCHAR(100) NOT NULL,
    Score INT NOT NULL,
    PlayedAt DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (PlayerId) REFERENCES Players(Id)
);

-- Небольшие тестовые данные
INSERT INTO Players (Name) VALUES ('Alice'), ('Bob'), ('Carol');
INSERT INTO Scores (PlayerId, PlayerName, Score) VALUES
(1, 'Alice', 150),
(2, 'Bob', 230),
(3, 'Carol', 90);
GO
