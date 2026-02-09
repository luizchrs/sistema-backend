-- 1) Criar o banco
CREATE DATABASE programacao_do_zero;

-- 2) Usar o banco 
USE programacao_do_zero;

-- 3) Criar tabela usuário
CREATE TABLE usuario (
	id INT NOT NULL AUTO_INCREMENT,
	nome VARCHAR(50) NOT NULL,
	sobrenome VARCHAR(150) NOT NULL,
	email VARCHAR(50) NOT NULL,
	telefone VARCHAR(15) NOT NULL,
	genero VARCHAR(20) NOT NULL,
	senha VARCHAR(30) NOT NULL,
	PRIMARY KEY (id)
);

-- 4) Criar tabela endereço
CREATE TABLE endereco (
	id INT NOT NULL AUTO_INCREMENT,
	rua VARCHAR(250) NOT NULL,
    numero VARCHAR(30) NOT NULL,
    bairro VARCHAR(150) NOT NULL,
    cidade VARCHAR(250) NOT NULL,
    complemento VARCHAR(150) NULL,
    cep VARCHAR(9) NOT NULL,
	estado VARCHAR(2) NOT NULL,
    PRIMARY KEY (id)
);

-- 5) Alterar tabela endereço
ALTER TABLE endereco ADD usuario_id INT NOT NULL;

-- 6) Adicionar chave estrangeira
ALTER TABLE endereco ADD CONSTRAINT FK_usuario FOREIGN KEY (usuario_id) REFERENCES usuario(id);

-- 7) Inserir usuários
INSERT INTO usuario(nome, sobrenome, email, telefone, genero, senha) 
VALUES ('Luiz', 'Cristiano', 'luizcrs@hotmail.com.br','(11) 99707-0730','Masculino', 'senha123');

-- 8) Selecionar todos os usários
SELECT * FROM usuario;

-- 9) Selecionar um usuário específico
SELECT * FROM usuario WHERE email = 'luizchrs@hotmail.com.br';

-- 10) Alterar usuário
UPDATE usuario SET email = 'luizao@gmail.com' WHERE id = 2;

-- 11) Excluir usuário
DELETE FROM usuario WHERE id = 1;

DELETE FROM usuario WHERE id IN (2,3,4);

DELETE FROM usuario WHERE id > 2;

-- 12) Adicionar usuario Guid para criar código complexo
ALTER TABLE usuario ADD usuarioGuid VARCHAR(36) NOT NULL;