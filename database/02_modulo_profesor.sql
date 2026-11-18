-- =====================================================================
-- GestiAula - Script 02: soporte de base de datos para el modulo Profesor
-- PROPUESTA para revision del lider (regla del equipo: los cambios a la BD
-- los aprueba y numera el lider). Se ejecuta UNA sola vez sobre `gestiaula`,
-- de arriba hacia abajo, y despues del script de estructura.
-- Respalda antes (Server > Data Export).
-- =====================================================================
USE gestiaula;

-- ---------------------------------------------------------------------
-- 1) ASIGNATURA: porcentajes de evaluacion (pantalla "Registrar asignatura")
--    La suma de los tres debe ser 100; esa regla la valida la API (FluentValidation).
-- ---------------------------------------------------------------------
ALTER TABLE asignatura
  ADD COLUMN pct_actividades TINYINT UNSIGNED NOT NULL DEFAULT 0 COMMENT '% que pesan las actividades',
  ADD COLUMN pct_examenes    TINYINT UNSIGNED NOT NULL DEFAULT 0 COMMENT '% que pesan los examenes',
  ADD COLUMN pct_asistencia  TINYINT UNSIGNED NOT NULL DEFAULT 0 COMMENT '% que pesa la asistencia';

-- Una materia no se repite dentro del mismo grupo.
ALTER TABLE asignatura
  ADD UNIQUE KEY uq_asignatura_grupo_nombre (idGrupo3, nombre);

-- ---------------------------------------------------------------------
-- 2) TRABAJOS: una fila por alumno y por trabajo (actividad o examen).
--    Ya existen tipo ('Actividad' o 'Examen'), nombre, fecha, calif e idAlumno2.
--    Falta saber de que MATERIA es el trabajo.
-- ---------------------------------------------------------------------
ALTER TABLE trabajos
  ADD COLUMN idAsig4 INT NULL COMMENT 'Materia a la que pertenece el trabajo',
  ADD KEY idAsig4_idx (idAsig4),
  ADD CONSTRAINT fk_trabajos_asignatura FOREIGN KEY (idAsig4)
      REFERENCES asignatura (idAsig) ON DELETE RESTRICT ON UPDATE RESTRICT;

-- Un mismo trabajo no se captura dos veces para el mismo alumno.
ALTER TABLE trabajos
  ADD UNIQUE KEY uq_trabajo_alumno (idAlumno2, idAsig4, tipo, nombre, fecha);

-- ---------------------------------------------------------------------
-- 3) ASISTENCIA: una fila por alumno y por dia, con su estado.
--    Ya existen fecha e idAlumno3. Falta el estado del pase de lista.
-- ---------------------------------------------------------------------
ALTER TABLE asistencia
  ADD COLUMN estado ENUM('Presente','Falta','Retardo') NOT NULL DEFAULT 'Presente';

-- Un alumno solo tiene un registro por dia.
ALTER TABLE asistencia
  ADD UNIQUE KEY uq_asistencia_alumno_fecha (idAlumno3, fecha);

-- Verificacion rapida
SHOW COLUMNS FROM asignatura;
SHOW COLUMNS FROM trabajos;
SHOW COLUMNS FROM asistencia;
