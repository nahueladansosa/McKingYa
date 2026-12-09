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
