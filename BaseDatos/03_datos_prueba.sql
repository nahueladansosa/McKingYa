USE mckingya;
INSERT INTO clientes(id,nombre) VALUES (1,'Cliente Prueba Uno'),(2,'Cliente Prueba Dos');
INSERT INTO cadenas(id,nombre,descripcion,activa) VALUES
(1,'McKingYa Centro','Sucursal de ejemplo del Centro',TRUE),
(2,'McKingYa Norte','Sucursal de ejemplo del Norte',TRUE);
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
