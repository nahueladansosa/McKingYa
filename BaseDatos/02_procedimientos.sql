USE mckingya;
DROP PROCEDURE IF EXISTS sp_registrar_pedido;
DELIMITER $$
CREATE PROCEDURE sp_registrar_pedido(
 IN p_cliente_id INT,
 IN p_cadena_id INT,
 IN p_total DECIMAL(10,2),
 OUT p_pedido_id INT
)
BEGIN
 INSERT INTO pedidos(cliente_id,cadena_id,estado,total,fecha)
 VALUES(p_cliente_id,p_cadena_id,'CONFIRMADO',p_total,NOW());
 SET p_pedido_id = LAST_INSERT_ID();
END$$
DELIMITER ;
