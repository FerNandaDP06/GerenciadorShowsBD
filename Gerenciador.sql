CREATE DATABASE IF NOT EXISTS GerenciadorShowsBD;
USE GerenciadorShowsBD;

CREATE TABLE Pessoa (
    id INT AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    documento VARCHAR(20) NOT NULL,
    tipo_pessoa VARCHAR(20) NOT NULL -- 'Artista' ou 'Comprador'
);

CREATE TABLE Artista (
    id_pessoa INT PRIMARY KEY,
    cache_show DECIMAL(10,2) NOT NULL,
    estilo_musical VARCHAR(50) NOT NULL,
    FOREIGN KEY (id_pessoa) REFERENCES Pessoa(id) ON DELETE CASCADE
);

CREATE TABLE ShowEvento (
    id INT AUTO_INCREMENT PRIMARY KEY,
    id_artista INT NOT NULL,
    nome_evento VARCHAR(100) NOT NULL,
    data_show DATETIME NOT NULL,
    local_show VARCHAR(100) NOT NULL,
    capacidade_maxima INT NOT NULL,
    FOREIGN KEY (id_artista) REFERENCES Artista(id_pessoa)
);

CREATE TABLE Ingresso (
    id INT AUTO_INCREMENT PRIMARY KEY,
    id_show INT NOT NULL,
    tipo_ingresso ENUM('Pista', 'Camarote', 'VIP Frontstage') NOT NULL, -- Apenas 3 tipos
    preco DECIMAL(10,2) NOT NULL,
    nome_comprador VARCHAR(100) NOT NULL,
    FOREIGN KEY (id_show) REFERENCES ShowEvento(id) ON DELETE CASCADE
);

-- Inserindo na tabela Pessoa (Artistas)
INSERT INTO Pessoa (nome, documento, tipo_pessoa) VALUES 
('Justin Bieber', '11122233344', 'Artista'),
('Shakira', '22233344455', 'Artista'),
('Beyoncé', '33344455566', 'Artista'),
('The Weeknd', '44455566677', 'Artista'),
('Taylor Swift', '55566677788', 'Artista');

-- Inserindo na tabela Artista (Relacionando com o ID gerado em Pessoa)
INSERT INTO Artista (id_pessoa, cache_show, estilo_musical) VALUES 
(1, 1500000.00, 'Pop'),
(2, 1200000.00, 'Pop/Latino'),
(3, 2500000.00, 'Pop/R&B'),
(4, 1800000.00, 'R&B/Synth-Pop'),
(5, 3000000.00, 'Pop/Country');

-- Inserindo Shows (ShowEvento)
INSERT INTO ShowEvento (id_artista, nome_evento, data_show, local_show, capacidade_maxima) VALUES 
(1, 'Justice Tour São Paulo', '2026-10-12 21:00:00', 'Allianz Parque', 45000),
(3, 'Renaissance World Tour RJ', '2026-11-15 22:00:00', 'Maracanã', 60000),
(5, 'The Eras Tour Brasil', '2026-12-05 20:00:00', 'MorumBIS', 65000);

-- Inserindo Ingressos de Exemplo (Apenas os 3 tipos permitidos)
INSERT INTO Ingresso (id_show, tipo_ingresso, preco, nome_comprador) VALUES 
(1, 'VIP Frontstage', 1200.00, 'Carlos Silva'),
(1, 'Pista', 450.00, 'Mariana Souza'),
(2, 'Camarote', 950.00, 'Rafael Almeida'),
(3, 'VIP Frontstage', 1500.00, 'Beatriz Costa');

SELECT * FROM Pessoa;
SELECT * FROM ShowEvento;
SELECT * FROM Artista;
SELECT * FROM Ingresso;

-- SHOW DATABASES;

-- SELECT @@port;