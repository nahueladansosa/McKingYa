USE mckingya;
DROP PROCEDURE IF EXISTS sp_guardar_cadena;
DROP PROCEDURE IF EXISTS sp_guardar_categoria;
DROP PROCEDURE IF EXISTS sp_guardar_item;
DROP PROCEDURE IF EXISTS sp_registrar_pedido;
DELIMITER //
-- Guarda una cadena nueva y devuelve el identificador que se le asignó.
CREATE PROCEDURE sp_guardar_cadena(IN p_nombre VARCHAR(100), IN p_descripcion VARCHAR(255), IN p_activa BOOLEAN, OUT p_id INT)
BEGIN
 INSERT INTO cadenas(nombre,descripcion,activa) VALUES(p_nombre,p_descripcion,p_activa);
 SET p_id = LAST_INSERT_ID();
END//
-- Guarda una categoría asociada a una cadena y devuelve su identificador.
CREATE PROCEDURE sp_guardar_categoria(IN p_cadena_id INT, IN p_nombre VARCHAR(100), IN p_activa BOOLEAN, OUT p_id INT)
BEGIN
 INSERT INTO categorias (cadena_id, nombre, activa)
 VALUES (p_cadena_id, p_nombre, p_activa);

 SET p_id = LAST_INSERT_ID();
END//$
CREATE PROCEDURE sp_guardar_item(IN p_cadena_id INT, IN p_categoria_id INT, IN p_nombre VARCHAR(120), IN p_tipo VARCHAR(20), IN p_precio DECIMAL(10,2), IN p_imagen_url VARCHAR(500), IN p_disponible BOOLEAN, OUT p_id INT)
BEGIN
 IF p_precio < 0 THEN SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='El precio no puede ser negativo'; END IF;
 INSERT INTO items(cadena_id,categoria_id,nombre,tipo,precio,imagen_url,disponible)
 VALUES(p_cadena_id,p_categoria_id,p_nombre,p_tipo,p_precio,p_imagen_url,p_disponible);
 SET p_id = LAST_INSERT_ID();
END//$
CREATE PROCEDURE sp_registrar_pedido(
 IN p_cliente_id INT,
 IN p_cadena_id INT,
 IN p_total DECIMAL(10,2),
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
 COMMIT;
END//$
DELIMITER ;
