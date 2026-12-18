-- Script para crear la base de datos del Kiosco Recreo
-- Motor: MySQL / MariaDB
-- Ejecutar en DBeaver

-- Crear base de datos si no existe
CREATE DATABASE IF NOT EXISTS kiosco_recreo
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE kiosco_recreo;

-- ========================================
-- TABLA: PROVEEDORES
-- Sección para proveedores con contacto, cuil y nombre
-- ========================================
CREATE TABLE IF NOT EXISTS proveedores (
    id_proveedor INT AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(150) NOT NULL,
    contacto VARCHAR(150),
    cuil VARCHAR(20),
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_modificacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_nombre_proveedor (nombre),
    INDEX idx_cuil (cuil)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ========================================
-- TABLA: STOCK / PRODUCTOS
-- Sección de stock con: codigo de barras, nombre, stock/cantidad, proveedores
-- ========================================
CREATE TABLE IF NOT EXISTS stock (
    id_stock INT AUTO_INCREMENT PRIMARY KEY,
    codigo_barras VARCHAR(50) UNIQUE,
    nombre VARCHAR(200) NOT NULL,
    cantidad INT NOT NULL DEFAULT 0,
    id_proveedor INT,
    precio DECIMAL(10,2) DEFAULT 0.00,
    categoria VARCHAR(100),
    fecha_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    fecha_modificacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT fk_stock_proveedor FOREIGN KEY (id_proveedor) 
        REFERENCES proveedores(id_proveedor) 
        ON DELETE SET NULL 
        ON UPDATE CASCADE,
    INDEX idx_codigo_barras (codigo_barras),
    INDEX idx_nombre_stock (nombre),
    INDEX idx_id_proveedor (id_proveedor)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ========================================
-- TABLA: HISTORIAL
-- Historial con participación del stock
-- Formato ejemplo: "23/10/2025-19:45 Papas fritas -1" + comentario opcional
-- La BD sigue viva aunque no se llene el comentario
-- ========================================
CREATE TABLE IF NOT EXISTS historial (
    id_historial INT AUTO_INCREMENT PRIMARY KEY,
    fecha_hora DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    id_stock INT,
    codigo_barras VARCHAR(50),
    nombre_producto VARCHAR(200) NOT NULL,
    cantidad_cambio INT NOT NULL COMMENT 'Positivo para ingreso (+), Negativo para egreso (-)',
    comentario TEXT NULL COMMENT 'Comentario opcional: perdida por vencimiento, faltas en la entrada, etc.',
    id_proveedor INT,
    usuario VARCHAR(100),
    CONSTRAINT fk_historial_stock FOREIGN KEY (id_stock) 
        REFERENCES stock(id_stock) 
        ON DELETE SET NULL 
        ON UPDATE CASCADE,
    CONSTRAINT fk_historial_proveedor FOREIGN KEY (id_proveedor) 
        REFERENCES proveedores(id_proveedor) 
        ON DELETE SET NULL 
        ON UPDATE CASCADE,
    INDEX idx_fecha_hora (fecha_hora),
    INDEX idx_id_stock (id_stock),
    INDEX idx_nombre_producto (nombre_producto),
    INDEX idx_codigo_barras_hist (codigo_barras)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- ========================================
-- VISTA PARA CONSULTA RÁPIDA DEL HISTORIAL
-- Muestra el formato similar al solicitado
-- ========================================
CREATE OR REPLACE VIEW vista_historial_formateado AS
SELECT 
    id_historial,
    DATE_FORMAT(fecha_hora, '%d/%m/%Y-%H:%i') AS fecha_formateada,
    nombre_producto,
    cantidad_cambio,
    CONCAT(DATE_FORMAT(fecha_hora, '%d/%m/%Y-%H:%i'), ' ', nombre_producto, ' ', cantidad_cambio) AS registro_completo,
    comentario,
    codigo_barras,
    COALESCE(p.nombre, 'Sin proveedor') AS proveedor
FROM historial h
LEFT JOIN proveedores p ON h.id_proveedor = p.id_proveedor
ORDER BY fecha_hora DESC;

-- ========================================
-- DATOS DE PRUEBA (OPCIONALES)
-- Descomentar si se desean datos de ejemplo
-- ========================================

/*
-- Insertar proveedor de prueba
INSERT INTO proveedores (nombre, contacto, cuil) VALUES 
('Distribuidora Ejemplo', '011-1234-5678', '20-12345678-9');

-- Insertar productos en stock
INSERT INTO stock (codigo_barras, nombre, cantidad, id_proveedor, precio, categoria) VALUES 
('7790001000012', 'Papas fritas', 50, 1, 150.00, 'Snacks'),
('7790001000029', 'Gaseosa cola', 30, 1, 200.00, 'Bebidas'),
('7790001000036', 'Alfajor', 40, 1, 120.00, 'Golosinas');

-- Insertar registro en historial
INSERT INTO historial (id_stock, codigo_barras, nombre_producto, cantidad_cambio, comentario, id_proveedor) VALUES 
(1, '7790001000012', 'Papas fritas', -1, 'Venta mostrador', 1),
(2, '7790001000029', 'Gaseosa cola', -2, NULL, 1);
*/

-- ========================================
-- CONSULTAS ÚTILES
-- ========================================
-- Ver stock completo con proveedores:
-- SELECT s.*, p.nombre AS proveedor_nombre, p.contacto, p.cuil 
-- FROM stock s LEFT JOIN proveedores p ON s.id_proveedor = p.id_proveedor;

-- Ver historial formateado:
-- SELECT * FROM vista_historial_formateado;

-- Agregar movimiento al historial (trigger opcional - se puede manejar desde la app)
SELECT 'Base de datos kiosco_recreo creada exitosamente' AS resultado;
SELECT 'Tablas: proveedores, stock, historial' AS tablas_creadas;
SELECT 'Vista: vista_historial_formateado' AS vista_creada;
