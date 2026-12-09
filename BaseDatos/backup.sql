-- Backup reproducible completo de McKingYa: esquema, procedimientos y datos.
-- Para un volcado real de una instancia: mysqldump -u usuario -p --routines --triggers --databases mckingya > BaseDatos/backup.sql

CREATE DATABASE IF NOT EXISTS mckingya CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE mckingya;

CREATE TABLE clientes (
 id INT AUTO_INCREMENT PRIMARY KEY,
 nombre VARCHAR(100) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE cadenas (
 id INT AUTO_INCREMENT PRIMARY KEY,
 nombre VARCHAR(100) NOT NULL,
 descripcion VARCHAR(255),
 activa BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB;

CREATE TABLE categorias (
 id INT AUTO_INCREMENT PRIMARY KEY,
 cadena_id INT NOT NULL,
 nombre VARCHAR(100) NOT NULL,
 activa BOOLEAN NOT NULL DEFAULT TRUE,
 CONSTRAINT fk_categorias_cadenas FOREIGN KEY (cadena_id) REFERENCES cadenas(id)
) ENGINE=InnoDB;

CREATE TABLE items (
 id INT AUTO_INCREMENT PRIMARY KEY,
 cadena_id INT NOT NULL,
 categoria_id INT NOT NULL,
 nombre VARCHAR(120) NOT NULL,
 tipo ENUM('PRODUCTO','COMBO') NOT NULL,
 precio DECIMAL(10,2) NOT NULL,
 imagen_url VARCHAR(500),
 disponible BOOLEAN NOT NULL DEFAULT TRUE,
 CONSTRAINT chk_items_precio CHECK (precio >= 0),
 CONSTRAINT fk_items_cadenas FOREIGN KEY (cadena_id) REFERENCES cadenas(id),
 CONSTRAINT fk_items_categorias FOREIGN KEY (categoria_id) REFERENCES categorias(id),
 INDEX idx_items_menu (cadena_id, categoria_id, disponible)
) ENGINE=InnoDB;

CREATE TABLE combo_componentes (
 id INT AUTO_INCREMENT PRIMARY KEY,
 combo_id INT NOT NULL,
 producto_id INT NOT NULL,
 cantidad INT NOT NULL,
 CONSTRAINT chk_componente_cantidad CHECK (cantidad > 0),
 CONSTRAINT fk_componente_combo FOREIGN KEY (combo_id) REFERENCES items(id),
 CONSTRAINT fk_componente_producto FOREIGN KEY (producto_id) REFERENCES items(id)
) ENGINE=InnoDB;

CREATE TABLE pedidos (
 id INT AUTO_INCREMENT PRIMARY KEY,
 cliente_id INT NOT NULL,
 cadena_id INT NOT NULL,
 estado VARCHAR(30) NOT NULL,
 total DECIMAL(10,2) NOT NULL,
 fecha DATETIME NOT NULL,
 CONSTRAINT fk_pedidos_cliente FOREIGN KEY (cliente_id) REFERENCES clientes(id),
 CONSTRAINT fk_pedidos_cadena FOREIGN KEY (cadena_id) REFERENCES cadenas(id),
 INDEX idx_pedidos_cliente (cliente_id)
) ENGINE=InnoDB;

CREATE TABLE pedido_lineas (
 id INT AUTO_INCREMENT PRIMARY KEY,
 pedido_id INT NOT NULL,
 item_id INT NOT NULL,
 nombre VARCHAR(120) NOT NULL,
 cantidad INT NOT NULL,
 precio_unitario DECIMAL(10,2) NOT NULL,
 CONSTRAINT fk_lineas_pedido FOREIGN KEY (pedido_id) REFERENCES pedidos(id),
 CONSTRAINT fk_lineas_item FOREIGN KEY (item_id) REFERENCES items(id),
 CONSTRAINT chk_lineas_cantidad CHECK (cantidad > 0)
) ENGINE=InnoDB;


USE mckingya;
DROP PROCEDURE IF EXISTS sp_guardar_cadena;
DROP PROCEDURE IF EXISTS sp_actualizar_cadena;
DROP PROCEDURE IF EXISTS sp_guardar_categoria;
DROP PROCEDURE IF EXISTS sp_actualizar_categoria;
DROP PROCEDURE IF EXISTS sp_guardar_item;
DROP PROCEDURE IF EXISTS sp_actualizar_item;
DROP PROCEDURE IF EXISTS sp_registrar_pedido;
DELIMITER $$
CREATE PROCEDURE sp_guardar_cadena(IN p_nombre VARCHAR(100), IN p_descripcion VARCHAR(255), IN p_activa BOOLEAN, OUT p_id INT)
BEGIN
 INSERT INTO cadenas(nombre,descripcion,activa) VALUES(p_nombre,p_descripcion,p_activa);
 SET p_id = LAST_INSERT_ID();
END$$
CREATE PROCEDURE sp_actualizar_cadena(IN p_id INT, IN p_nombre VARCHAR(100), IN p_descripcion VARCHAR(255), IN p_activa BOOLEAN)
BEGIN
 UPDATE cadenas SET nombre=p_nombre, descripcion=p_descripcion, activa=p_activa WHERE id=p_id;
END$$
CREATE PROCEDURE sp_guardar_categoria(IN p_cadena_id INT, IN p_nombre VARCHAR(100), IN p_activa BOOLEAN, OUT p_id INT)
BEGIN
 INSERT INTO categorias(cadena_id,nombre,activa) VALUES(p_cadena_id,p_nombre,p_activa);
 SET p_id = LAST_INSERT_ID();
END$$
CREATE PROCEDURE sp_actualizar_categoria(IN p_id INT, IN p_nombre VARCHAR(100), IN p_activa BOOLEAN)
BEGIN
 UPDATE categorias SET nombre=p_nombre, activa=p_activa WHERE id=p_id;
END$$
CREATE PROCEDURE sp_guardar_item(IN p_cadena_id INT, IN p_categoria_id INT, IN p_nombre VARCHAR(120), IN p_tipo VARCHAR(20), IN p_precio DECIMAL(10,2), IN p_imagen_url VARCHAR(500), IN p_disponible BOOLEAN, OUT p_id INT)
BEGIN
 IF p_precio < 0 THEN SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='El precio no puede ser negativo'; END IF;
 INSERT INTO items(cadena_id,categoria_id,nombre,tipo,precio,imagen_url,disponible)
 VALUES(p_cadena_id,p_categoria_id,p_nombre,p_tipo,p_precio,p_imagen_url,p_disponible);
 SET p_id = LAST_INSERT_ID();
END$$
CREATE PROCEDURE sp_actualizar_item(IN p_id INT, IN p_categoria_id INT, IN p_nombre VARCHAR(120), IN p_tipo VARCHAR(20), IN p_precio DECIMAL(10,2), IN p_imagen_url VARCHAR(500), IN p_disponible BOOLEAN)
BEGIN
 IF p_precio < 0 THEN SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='El precio no puede ser negativo'; END IF;
 UPDATE items SET categoria_id=p_categoria_id,nombre=p_nombre,tipo=p_tipo,precio=p_precio,imagen_url=p_imagen_url,disponible=p_disponible WHERE id=p_id;
END$$
CREATE PROCEDURE sp_registrar_pedido(
 IN p_cliente_id INT,
 IN p_cadena_id INT,
 IN p_total DECIMAL(10,2),
 IN p_lineas JSON,
 OUT p_pedido_id INT
)
BEGIN
 DECLARE EXIT HANDLER FOR SQLEXCEPTION
 BEGIN
  ROLLBACK;
  RESIGNAL;
 END;
 START TRANSACTION;
 INSERT INTO pedidos(cliente_id,cadena_id,estado,total,fecha)
 VALUES(p_cliente_id,p_cadena_id,'CONFIRMADO',p_total,NOW());
 SET p_pedido_id = LAST_INSERT_ID();
 INSERT INTO pedido_lineas(pedido_id,item_id,nombre,cantidad,precio_unitario)
 SELECT p_pedido_id, j.itemId, j.nombre, j.cantidad, j.precioUnitario
 FROM JSON_TABLE(p_lineas, '$[*]' COLUMNS(
   itemId INT PATH '$.itemId',
   nombre VARCHAR(120) PATH '$.nombre',
   cantidad INT PATH '$.cantidad',
   precioUnitario DECIMAL(10,2) PATH '$.precioUnitario'
 )) AS j;
 COMMIT;
END$$
DELIMITER ;


USE mckingya;
INSERT INTO clientes(id,nombre) VALUES (1,'Cliente Prueba Uno'),(2,'Cliente Prueba Dos');
INSERT INTO cadenas(id,nombre,descripcion,activa) VALUES
(1,'McKingYa Centro','Cadena de prueba Centro',TRUE),
(2,'McKingYa Norte','Cadena de prueba Norte',TRUE);
INSERT INTO categorias(id,cadena_id,nombre,activa) VALUES
(1,1,'Combos',TRUE),(2,1,'Bebidas',TRUE),(3,1,'Hamburguesas',TRUE),
(4,2,'Combos',TRUE),(5,2,'Bebidas',TRUE),(6,2,'Hamburguesas',TRUE);
INSERT INTO items(id,cadena_id,categoria_id,nombre,tipo,precio,disponible) VALUES
(1,1,1,'Combo Clásico','COMBO',3200,TRUE),
(2,1,2,'Limonada','PRODUCTO',900,TRUE),
(3,1,3,'Hamburguesa Simple','PRODUCTO',1800,TRUE),
(4,2,4,'Combo Norte','COMBO',3500,TRUE),
(5,2,5,'Agua','PRODUCTO',700,TRUE),
(6,2,6,'Hamburguesa Norte','PRODUCTO',2100,TRUE);
INSERT INTO combo_componentes(combo_id,producto_id,cantidad) VALUES
(1,3,1);
