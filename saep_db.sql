

SET NAMES utf8mb4;

CREATE DATABASE IF NOT EXISTS db_clinicavet
    CHARACTER SET utf8mb4;

USE db_clinicavet;

-- Permite executar o script mais de uma vez (apaga na ordem das dependências)
DROP TABLE IF EXISTS tb_agendamentos;
DROP TABLE IF EXISTS tb_pets;
DROP TABLE IF EXISTS tb_tutores;
DROP TABLE IF EXISTS tb_usuarios;

-- ---------------------------------------------------------------------
-- Usuários do sistema (funcionários da clínica que fazem login)
-- ---------------------------------------------------------------------
CREATE TABLE tb_usuarios (
    id_usuario  INT          NOT NULL AUTO_INCREMENT,
    nm_usuario  VARCHAR(100) NOT NULL,
    ds_email    VARCHAR(100) NOT NULL,
    ds_senha    VARCHAR(255) NOT NULL,          -- senha criptografada (SHA-256)
    PRIMARY KEY (id_usuario),
    UNIQUE KEY uq_usuarios_email (ds_email)
);

-- ---------------------------------------------------------------------
-- Tutores (donos dos pets)
-- ---------------------------------------------------------------------
CREATE TABLE tb_tutores (
    id_tutor     INT          NOT NULL AUTO_INCREMENT,
    nm_tutor     VARCHAR(100) NOT NULL,
    cd_cpf       VARCHAR(255) NOT NULL,         -- CPF criptografado (SHA-256)
    ds_telefone  VARCHAR(20)  NOT NULL,
    ds_email     VARCHAR(100) NOT NULL,
    PRIMARY KEY (id_tutor),
    UNIQUE KEY uq_tutores_cpf (cd_cpf)
);

-- ---------------------------------------------------------------------
-- Pets (cada pet pertence a um tutor)
-- ---------------------------------------------------------------------
CREATE TABLE tb_pets (
    id_pet         INT         NOT NULL AUTO_INCREMENT,
    nm_pet         VARCHAR(60) NOT NULL,
    ds_especie     VARCHAR(30) NOT NULL,
    ds_raca        VARCHAR(50) NOT NULL,
    dt_nascimento  DATE        NOT NULL,
    id_tutor       INT         NOT NULL,
    PRIMARY KEY (id_pet),
    CONSTRAINT fk_pets_tutores
        FOREIGN KEY (id_tutor) REFERENCES tb_tutores (id_tutor)
);

-- ---------------------------------------------------------------------
-- Agendamentos (cada agendamento é de um pet)
-- ---------------------------------------------------------------------
CREATE TABLE tb_agendamentos (
    id_agendamento  INT          NOT NULL AUTO_INCREMENT,
    id_pet          INT          NOT NULL,
    dt_agendamento  DATE         NOT NULL,
    hr_agendamento  TIME         NOT NULL,
    ds_motivo       VARCHAR(150) NOT NULL,
    PRIMARY KEY (id_agendamento),
    CONSTRAINT fk_agendamentos_pets
        FOREIGN KEY (id_pet) REFERENCES tb_pets (id_pet)
);

-- =====================================================================
-- POPULAÇÃO DOS DADOS
-- =====================================================================

-- Logins para teste (e-mail / senha em texto puro):
--   admin@clinicavet.com  / admin123
--   carla@clinicavet.com  / carla123
--   rafael@clinicavet.com / rafael123
INSERT INTO tb_usuarios (nm_usuario, ds_email, ds_senha) VALUES
('Administrador', 'admin@clinicavet.com',  SHA2('admin123', 256)),
('Carla Mendes',  'carla@clinicavet.com',  SHA2('carla123', 256)),
('Rafael Lima',   'rafael@clinicavet.com', SHA2('rafael123', 256));

-- CPFs de teste (fictícios, só dígitos antes de criptografar):
--   Mariana Teixeira 52998224725 | Bruno Carvalho 11144477735
--   Fernanda Rocha   39053344705 | Lucas Almeida  16899535009
INSERT INTO tb_tutores (nm_tutor, cd_cpf, ds_telefone, ds_email) VALUES
('Mariana Teixeira', SHA2('52998224725', 256), '(11) 98888-1111', 'mariana.teixeira@email.com'),
('Bruno Carvalho',   SHA2('11144477735', 256), '(21) 97777-2222', 'bruno.carvalho@email.com'),
('Fernanda Rocha',   SHA2('39053344705', 256), '(31) 96666-3333', 'fernanda.rocha@email.com'),
('Lucas Almeida',    SHA2('16899535009', 256), '(41) 95555-4444', 'lucas.almeida@email.com');

INSERT INTO tb_pets (nm_pet, ds_especie, ds_raca, dt_nascimento, id_tutor) VALUES
('Thor',   'Cão',    'Labrador',  '2020-05-12', 1),
('Mimi',   'Gato',   'Siamês',    '2021-09-03', 2),
('Bidu',   'Cão',    'Poodle',    '2019-01-25', 3),
('Luna',   'Gato',   'SRD',       '2022-03-18', 1),
('Pipoca', 'Coelho', 'Mini Lion', '2023-07-30', 4);

-- Datas com dias, meses e anos variados (e fora de ordem) para testar a
-- listagem ordenada por ano de agendamento.
INSERT INTO tb_agendamentos (id_pet, dt_agendamento, hr_agendamento, ds_motivo) VALUES
(1, '2026-03-15', '09:00:00', 'Vacinação anual'),
(2, '2024-11-05', '14:30:00', 'Consulta de rotina'),
(3, '2025-07-22', '10:15:00', 'Castração'),
(4, '2024-02-28', '16:00:00', 'Vermifugação'),
(5, '2026-01-10', '11:00:00', 'Corte de unhas'),
(1, '2025-12-03', '08:30:00', 'Retorno pós-cirúrgico');
