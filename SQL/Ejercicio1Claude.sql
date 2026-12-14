-- 1 Crear esquema
CREATE SCHEMA subvenciones;

-- Postgre >= 10 -> ID se define así:
-- 					id INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY, 
-- Postgres 9.4 -> id SERIAL PRIMARY KEY,

TRUNCATE TABLE 
    subvenciones.revision,
    subvenciones.subvencion,
    subvenciones.tecnico,
    subvenciones.convocatoria,
    subvenciones.entidad_local
RESTART IDENTITY CASCADE;

-- 2 Sentencias DDL
CREATE TABLE subvenciones.entidad_local (
	id SERIAL PRIMARY KEY,
	cif VARCHAR(9) NOT NULL UNIQUE,
	nombre VARCHAR(20) NOT NULL,
	codigo_ine VARCHAR(6) NOT NULL UNIQUE
);

CREATE TABLE subvenciones.convocatoria(
  id SERIAL PRIMARY KEY,
	anyo NUMERIC(4),
	nombre VARCHAR(200)
);

DROP TABLE subvenciones.subvencion;

CREATE TABLE subvenciones.subvencion (
	idsubvencion SERIAL UNIQUE,
	numero_expediente VARCHAR(9) NOT NULL,
	importe_solicitado NUMERIC(10,2) NOT NULL CHECK (importe_solicitado > 0),
	estado VARCHAR(10) NOT NULL DEFAULT 'Solicitada',
	id_entidad INT NOT NULL,
	id_convocatoria INT NOT NULL,
	CONSTRAINT pk_subvencion PRIMARY KEY(idsubvencion,id_entidad,id_convocatoria),
	CONSTRAINT fk_subvencion_entidad FOREIGN KEY (id_entidad) REFERENCES entidad_local(id) ON DELETE RESTRICT,
	CONSTRAINT fk_subvencion_convocatoria FOREIGN KEY (id_convocatoria) REFERENCES convocatoria(id) ON DELETE RESTRICT
);

CREATE TABLE subvenciones.tecnico(
	id SERIAL PRIMARY KEY,
	nombre VARCHAR(100) NOT NULL,
	email VARCHAR(150) NOT NULL UNIQUE
);


CREATE TABLE subvenciones.revision(
	id SERIAL,
	id_tecnico INT NOT NULL,
	id_subvencion INT NOT NULL,
	fecha_asignacion DATE,
	CONSTRAINT pk_revision PRIMARY KEY (id_tecnico,id_subvencion),
	CONSTRAINT fk_revision_tecnico FOREIGN KEY (id_tecnico) REFERENCES subvenciones.tecnico(id) ON DELETE RESTRICT, 
	CONSTRAINT fk_revision_subvencion FOREIGN KEY (id_subvencion) REFERENCES subvenciones.subvencion(idsubvencion) ON DELETE RESTRICT
);
	


TRUNCATE TABLE 
    subvenciones.revision,
    subvenciones.subvencion,
    subvenciones.tecnico,
    subvenciones.convocatoria,
    subvenciones.entidad_local
RESTART IDENTITY CASCADE;

-- 1. Poblar Entidades Locales (IDs: 1 a 4)
INSERT INTO subvenciones.entidad_local (cif, nombre, codigo_ine) VALUES
('P0200300A', 'Ayto. Albacete', '02003'),
('P0203700J', 'Ayto. Hellín', '02037'),
('P0206900C', 'Ayto. La Roda', '02069'),
('P0208100H', 'Ayto. Villarrobledo', '02081');

-- 2. Poblar Convocatorias (IDs: 1 a 3)
INSERT INTO subvenciones.convocatoria (anyo, nombre) VALUES
(2025, 'Plan Provincial de Caminos Rurales'),
(2026, 'Subvenciones para Modernización de Administración Electrónica'),
(2026, 'Ayudas para Instalaciones Deportivas Municipales');

-- 3. Poblar Técnicos (IDs: 1 a 4)
INSERT INTO subvenciones.tecnico (nombre, email) VALUES
('Marta Serrano López', 'mserrano@entidad.es'),
('Javier Morales Cuenca', 'jmorales@entidad.es'),
('Sofía Pérez Gil', 'sperez@entidad.es'),
('David Jiménez Cano', 'djimenez@entidad.es');

-- 4. Poblar Subvenciones (idsubvencion: 1 a 5)
INSERT INTO subvenciones.subvencion (numero_expediente, importe_solicitado, estado, id_entidad, id_convocatoria) VALUES
('SUB-25010', 60000.00, 'Concedida', 1, 1),
('SUB-25011', 24500.50, 'Denegada', 2, 1),
('SUB-26001', 15000.00, DEFAULT, 1, 2),
('SUB-26002', 95000.00, 'En estudio', 3, 3),
('SUB-26003', 42300.75, 'En estudio', 4, 2);

-- 5. Poblar Revisiones (PK compuesta: id_tecnico, id_subvencion)
-- Un mismo técnico puede revisar varias subvenciones, y una subvención puede tener varios técnicos sin repetir pareja.
INSERT INTO subvenciones.revision (id_tecnico, id_subvencion, fecha_asignacion) VALUES
(1, 1, '2025-04-10'),
(2, 1, '2025-04-12'),
(1, 2, '2025-04-15'),
(3, 3, '2026-02-01'),
(4, 4, '2026-02-05'),
(2, 4, '2026-02-06'),
(3, 5, '2026-02-10');
	

-- Poblar la base de datos

-- 1. Insertar Entidades Locales (IDs generados: 1, 2, 3)
INSERT INTO subvenciones.entidad_local (cif, nombre, codigo_ine) VALUES
('P0200300A', 'Ayto. Albacete', '02003'),
('P0203700J', 'Ayto. Hellín', '02037'),
('P0200900H', 'Ayto. Almansa', '02009');

-- 2. Insertar Convocatorias (IDs generados: 1, 2, 3)
INSERT INTO subvenciones.convocatoria (anyo, nombre) VALUES
(2025, 'Plan Provincial de Obras y Servicios'),
(2025, 'Ayudas para la Digitalización Municipal'),
(2026, 'Subvenciones para Eficiencia Energética y Sostenibilidad');

-- 3. Insertar Técnicos (IDs generados: 1, 2, 3)
INSERT INTO subvenciones.tecnico (nombre, email) VALUES
('Laura Gómez Martínez', 'lgomez@dipualba.es'),
('Carlos Ruiz Sánchez', 'cruiz@dipualba.es'),
('Elena Navarro Ortiz', 'enavarro@dipualba.es');

-- 4. Insertar Subvenciones (IDs generados: 1, 2, 3, 4)
-- Nota: El campo 'estado' tiene como límite VARCHAR(10) y por defecto es 'Solicitada'
INSERT INTO subvenciones.subvencion (numero_expediente, importe_solicitado, estado, id_entidad, id_convocatoria) VALUES
('EXP-25001', 45000.50, 'Concedida', 1, 1),
('EXP-25002', 12500.00, DEFAULT, 1, 2),
('EXP-25003', 30000.00, 'Denegada', 2, 1),
('EXP-26001', 85200.75, 'En trámite', 3, 3);

-- 5. Insertar Revisiones
-- Usa el bloque que corresponda según la opción que elegiste en la tabla 'revision':

-- OPCIÓN A: Si elegiste añadir UNIQUE a idsubvencion en la tabla subvencion
INSERT INTO subvenciones.revision (id_tecnico, id_subvencion, fecha_asignacion) VALUES
(1, 1, '2025-03-10'),
(2, 1, '2025-03-15'),
(2, 2, '2025-04-02'),
(3, 3, '2025-03-20'),
(1, 4, '2026-01-18');

/* -- OPCIÓN B: Si elegiste propagar las 3 columnas (id_subvencion, id_entidad, id_convocatoria)
-- Descomenta este bloque y comenta la Opción A si usaste la clave foránea compuesta:
INSERT INTO subvenciones.revision (id_tecnico, id_subvencion, id_entidad, id_convocatoria, fecha_asignacion) VALUES
(1, 1, 1, 1, '2025-03-10'),
(2, 1, 1, 1, '2025-03-15'),
(2, 2, 1, 2, '2025-04-02'),
(3, 3, 2, 1, '2025-03-20'),
(1, 4, 3, 3, '2026-01-18');
*/


-- 3. (1,5 p.) Escriba la consulta que devuelva, por entidad, el número de subvenciones concedidas y el importe total solicitado en la convocatoria de 2026, solo para entidades con más de 3 concedidas, ordenadas por importe total descendente.
SELECT e.nombre, 
COUNT(*) AS total_subvenciones,
SUM(s.importe_solicitado) AS total_importe
FROM subvenciones.subvencion s
JOIN subvenciones.entidad_local e ON s.id_entidad = e.id
JOIN subvenciones.convocatoria c ON s.id_convocatoria = c.id
WHERE c.anyo = '2026' AND s.estado = 'Concedida'
GROUP BY e.id,e.nombre
HAVING COUNT(*) > 0;

-- 4. (2 p.) Escriba las sentencias para crear los usuarios y asignar privilegios según los tres perfiles. Debe incluir el caso de las tablas que se creen en el futuro.
-- Hay tres tipos de acceso:
-- Un administrador, propietario del esquema, que ejecuta el DDL.
-- La aplicación web Blazor, que solo hace operaciones CRUD, sin DDL.
-- Un usuario de informes, con acceso de solo lectura.

-- Este ejercicio es muy complejo NO creo que pongan algo así 

CREATE USER Administrador PASSWORD 'Pruebas1';
GRANT ALL PRIVILEGES ON 



-- 5. (1,5 p.) Indique qué índices adicionales crearía y por qué.

-- Crearía en las tablas que tiene claves foráneas ya que postgre no los crea por defecto

CREATE INDEX idx_subvencion_entidad ON subvenciones.subvencion(id_entidad);
CREATE INDEX idx_subvencion_convocatoria ON subvenciones.subvencion(id_convocatoria);
CREATE INDEX idx_revision_tecnico ON subvenciones.revision(id_tecnico);

 
