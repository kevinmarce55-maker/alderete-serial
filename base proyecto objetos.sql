-- 1. Crear la base de datos (por si no la creaste aún)
CREATE DATABASE IF NOT EXISTS BibliotecaJuegos;
USE BibliotecaJuegos;

-- 2. Eliminar tablas en orden inverso si ya existían para evitar conflictos
DROP TABLE IF EXISTS Biblioteca;
DROP TABLE IF EXISTS Plataformas;
DROP TABLE IF EXISTS Juegos;
DROP TABLE IF EXISTS Amigos;

-- 3. Crear tablas básicas (En MySQL se usa AUTO_INCREMENT)
CREATE TABLE Amigos (
    IdAmigo INT AUTO_INCREMENT,
    Nombre VARCHAR(50) NOT NULL,
    PRIMARY KEY (IdAmigo)
);

CREATE TABLE Juegos (
    IdJuego INT AUTO_INCREMENT,
    Titulo VARCHAR(100) NOT NULL,
    PRIMARY KEY (IdJuego)
);

CREATE TABLE Plataformas (
    IdPlataforma INT AUTO_INCREMENT,
    Nombre VARCHAR(20) NOT NULL, -- 'PC', 'Consola', 'Móvil'
    PRIMARY KEY (IdPlataforma)
);

-- 4. Crear tabla intermedia (Las claves foráneas se declaran abajo en MySQL)
CREATE TABLE Biblioteca (
    IdAmigo INT,
    IdJuego INT,
    IdPlataforma INT,
    PRIMARY KEY (IdAmigo, IdJuego, IdPlataforma),
    CONSTRAINT FK_Biblioteca_Amigos FOREIGN KEY (IdAmigo) REFERENCES Amigos(IdAmigo) ON DELETE CASCADE,
    CONSTRAINT FK_Biblioteca_Juegos FOREIGN KEY (IdJuego) REFERENCES Juegos(IdJuego) ON DELETE CASCADE,
    CONSTRAINT FK_Biblioteca_Plataformas FOREIGN KEY (IdPlataforma) REFERENCES Plataformas(IdPlataforma) ON DELETE CASCADE
);

-- 5. Insertar datos de prueba
INSERT INTO Plataformas (Nombre) VALUES ('PC'), ('Consola'), ('Móvil');
INSERT INTO Amigos (Nombre) VALUES ('Kevin'), ('Ricardo'), ('Dilan');
INSERT INTO Juegos (Titulo) VALUES ('Counter-Strike 2'), ('Stardew Valley'), ('FIFA');

-- Asociaciones de prueba
-- Marianella (1) juega CS2 (1) y Stardew (2) en PC (1)
INSERT INTO Biblioteca (IdAmigo, IdJuego, IdPlataforma) VALUES (1, 1, 1);
INSERT INTO Biblioteca (IdAmigo, IdJuego, IdPlataforma) VALUES (1, 2, 1);
-- Nicolás (2) juega FIFA (3) en Consola (2)
INSERT INTO Biblioteca (IdAmigo, IdJuego, IdPlataforma) VALUES (2, 3, 2);