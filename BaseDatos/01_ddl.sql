-- Crea la base de datos y define la codificación para admitir distintos caracteres.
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
uhuh


iik