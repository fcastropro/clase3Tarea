CREATE DATABASE IF NOT EXISTS clientes_web CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE clientes_web;

DROP TABLE IF EXISTS clientes;

CREATE TABLE clientes (
    id INT AUTO_INCREMENT PRIMARY KEY,
    cedula VARCHAR(20) NOT NULL UNIQUE,
    nombres VARCHAR(100) NOT NULL,
    apellidos VARCHAR(100) NOT NULL,
    email VARCHAR(120) NOT NULL,
    telefono VARCHAR(20) NOT NULL,
    direccion VARCHAR(200) NOT NULL,
    ciudad VARCHAR(80) NOT NULL,
    provincia VARCHAR(80) NOT NULL,
    fecha_nacimiento DATE NOT NULL,
    genero VARCHAR(20) NOT NULL,
    estado BOOLEAN NOT NULL DEFAULT TRUE,
    fecha_registro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
);

DELIMITER $$

DROP PROCEDURE IF EXISTS sp_clientes_crear$$
CREATE PROCEDURE sp_clientes_crear(
    IN p_cedula VARCHAR(20),
    IN p_nombres VARCHAR(100),
    IN p_apellidos VARCHAR(100),
    IN p_email VARCHAR(120),
    IN p_telefono VARCHAR(20),
    IN p_direccion VARCHAR(200),
    IN p_ciudad VARCHAR(80),
    IN p_provincia VARCHAR(80),
    IN p_fecha_nacimiento DATE,
    IN p_genero VARCHAR(20),
    IN p_estado BOOLEAN
)
BEGIN
    INSERT INTO clientes (cedula, nombres, apellidos, email, telefono, direccion, ciudad, provincia, fecha_nacimiento, genero, estado)
    VALUES (p_cedula, p_nombres, p_apellidos, p_email, p_telefono, p_direccion, p_ciudad, p_provincia, p_fecha_nacimiento, p_genero, p_estado);
END$$

DROP PROCEDURE IF EXISTS sp_clientes_consultar$$
CREATE PROCEDURE sp_clientes_consultar(IN p_busqueda VARCHAR(200))
BEGIN
    SELECT id, cedula, nombres, apellidos, email, telefono, direccion, ciudad, provincia, fecha_nacimiento, genero, estado, fecha_registro
    FROM clientes
    WHERE p_busqueda IS NULL
       OR p_busqueda = ''
       OR cedula LIKE CONCAT('%', p_busqueda, '%')
       OR nombres LIKE CONCAT('%', p_busqueda, '%')
       OR apellidos LIKE CONCAT('%', p_busqueda, '%')
       OR email LIKE CONCAT('%', p_busqueda, '%')
       OR ciudad LIKE CONCAT('%', p_busqueda, '%')
    ORDER BY id DESC;
END$$

DROP PROCEDURE IF EXISTS sp_clientes_obtener_por_id$$
CREATE PROCEDURE sp_clientes_obtener_por_id(IN p_id INT)
BEGIN
    SELECT id, cedula, nombres, apellidos, email, telefono, direccion, ciudad, provincia, fecha_nacimiento, genero, estado, fecha_registro
    FROM clientes
    WHERE id = p_id;
END$$

DROP PROCEDURE IF EXISTS sp_clientes_actualizar$$
CREATE PROCEDURE sp_clientes_actualizar(
    IN p_id INT,
    IN p_cedula VARCHAR(20),
    IN p_nombres VARCHAR(100),
    IN p_apellidos VARCHAR(100),
    IN p_email VARCHAR(120),
    IN p_telefono VARCHAR(20),
    IN p_direccion VARCHAR(200),
    IN p_ciudad VARCHAR(80),
    IN p_provincia VARCHAR(80),
    IN p_fecha_nacimiento DATE,
    IN p_genero VARCHAR(20),
    IN p_estado BOOLEAN
)
BEGIN
    UPDATE clientes
    SET cedula = p_cedula,
        nombres = p_nombres,
        apellidos = p_apellidos,
        email = p_email,
        telefono = p_telefono,
        direccion = p_direccion,
        ciudad = p_ciudad,
        provincia = p_provincia,
        fecha_nacimiento = p_fecha_nacimiento,
        genero = p_genero,
        estado = p_estado
    WHERE id = p_id;
END$$

DROP PROCEDURE IF EXISTS sp_clientes_eliminar$$
CREATE PROCEDURE sp_clientes_eliminar(IN p_id INT)
BEGIN
    DELETE FROM clientes WHERE id = p_id;
END$$

DELIMITER ;

INSERT INTO clientes (cedula, nombres, apellidos, email, telefono, direccion, ciudad, provincia, fecha_nacimiento, genero, estado)
VALUES
('1800000001', 'Carlos', 'Pérez', 'carlos.perez@email.com', '0991111111', 'Av. Cevallos y Mera', 'Ambato', 'Tungurahua', '1998-04-10', 'Masculino', TRUE),
('1800000002', 'María', 'Gómez', 'maria.gomez@email.com', '0992222222', 'Huachi Chico', 'Ambato', 'Tungurahua', '2000-08-22', 'Femenino', TRUE);
