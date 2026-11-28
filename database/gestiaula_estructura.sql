-- GestiAula: estructura de la base de datos (solo estructura, sin datos)
-- Motor: MySQL 8.0
--
-- Cambios respecto a la versión anterior:
--   * alumno: nueva llave primaria interna `idAlumno` (AUTO_INCREMENT).
--     `expediente` ahora es VARCHAR(10) NOT NULL UNIQUE y lo genera el sistema
--     (año de ingreso + consecutivo del año, p. ej. 20260001).
--   * asistencia, cursa, trabajos y pertenece se relacionan con alumno.idAlumno.
--   * alumno.idTutor2 ahora es NOT NULL (todo alumno se inscribe con su tutor).
--   * director.contraseña y profesor.Contraseña: VARCHAR(255) NOT NULL (hash).
--   * Nueva tabla cuenta_tutor: cuenta de acceso del Tutor, ligada a un alumno.

CREATE DATABASE IF NOT EXISTS gestiaula
  DEFAULT CHARACTER SET utf8mb3
  DEFAULT COLLATE utf8mb3_spanish2_ci;
USE gestiaula;

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;

--
-- Table structure for table `alumno`
--

DROP TABLE IF EXISTS `alumno`;
CREATE TABLE `alumno` (
  `idAlumno` int NOT NULL AUTO_INCREMENT,
  `expediente` varchar(10) COLLATE utf8mb3_spanish2_ci NOT NULL COMMENT 'Lo genera el sistema: año de ingreso + consecutivo del año (ej. 20260001)',
  `nombre` varchar(40) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `apellido1` varchar(25) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `apellido2` varchar(25) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `curp` varchar(20) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `direccion` varchar(120) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `fec_nac` date NOT NULL,
  `idGrupo2` int NOT NULL,
  `idTutor2` int NOT NULL,
  PRIMARY KEY (`idAlumno`),
  UNIQUE KEY `expediente_UNIQUE` (`expediente`),
  UNIQUE KEY `curp_UNIQUE` (`curp`),
  KEY `idTutor_idx` (`idTutor2`),
  KEY `idGrupo4_idx` (`idGrupo2`),
  CONSTRAINT `idGrupo2` FOREIGN KEY (`idGrupo2`) REFERENCES `grupo` (`idGrupo`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `idTutor2` FOREIGN KEY (`idTutor2`) REFERENCES `tutor` (`idTutor`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `asignatura`
--

DROP TABLE IF EXISTS `asignatura`;
CREATE TABLE `asignatura` (
  `idAsig` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(20) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `idGrupo3` int NOT NULL,
  PRIMARY KEY (`idAsig`),
  UNIQUE KEY `idAsig_UNIQUE` (`idAsig`),
  KEY `idGrupo3_idx` (`idGrupo3`),
  CONSTRAINT `idGrupo3` FOREIGN KEY (`idGrupo3`) REFERENCES `grupo` (`idGrupo`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `asistencia`
--

DROP TABLE IF EXISTS `asistencia`;
CREATE TABLE `asistencia` (
  `idAsis` int NOT NULL AUTO_INCREMENT,
  `fecha` date NOT NULL,
  `idAlumno3` int NOT NULL,
  PRIMARY KEY (`idAsis`),
  UNIQUE KEY `idAsistencia_UNIQUE` (`idAsis`),
  KEY `idAlumno3_idx` (`idAlumno3`),
  CONSTRAINT `idAlumno3` FOREIGN KEY (`idAlumno3`) REFERENCES `alumno` (`idAlumno`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `cuenta_tutor`
--
-- Cuenta de acceso del Tutor (solo consulta). Usuario = alumno.expediente.
-- Un tutor con varios hijos tiene una cuenta por cada hijo.
-- El tutor se obtiene de alumno.idTutor2.
--

DROP TABLE IF EXISTS `cuenta_tutor`;
CREATE TABLE `cuenta_tutor` (
  `idCuentaTutor` int NOT NULL AUTO_INCREMENT,
  `idAlumno5` int NOT NULL,
  `contraseña` varchar(255) COLLATE utf8mb3_spanish2_ci NOT NULL COMMENT 'Hash de la contraseña, nunca texto plano',
  PRIMARY KEY (`idCuentaTutor`),
  UNIQUE KEY `idAlumno5_UNIQUE` (`idAlumno5`),
  CONSTRAINT `idAlumno5` FOREIGN KEY (`idAlumno5`) REFERENCES `alumno` (`idAlumno`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `cursa`
--

DROP TABLE IF EXISTS `cursa`;
CREATE TABLE `cursa` (
  `idAlumno4` int NOT NULL,
  `idAsig1` int NOT NULL,
  `idAsis1` int NOT NULL,
  `idTrabajo1` int NOT NULL,
  `periodo` varchar(20) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `calif` varchar(2) COLLATE utf8mb3_spanish2_ci DEFAULT NULL,
  `horario` varchar(5) COLLATE utf8mb3_spanish2_ci NOT NULL,
  KEY `idAlumno4_idx` (`idAlumno4`),
  KEY `idAsig1_idx` (`idAsig1`),
  KEY `idTrabajo1_idx` (`idTrabajo1`),
  KEY `idAsis1_idx` (`idAsis1`),
  CONSTRAINT `idAlumno4` FOREIGN KEY (`idAlumno4`) REFERENCES `alumno` (`idAlumno`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `idAsig1` FOREIGN KEY (`idAsig1`) REFERENCES `asignatura` (`idAsig`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `idAsis1` FOREIGN KEY (`idAsis1`) REFERENCES `asistencia` (`idAsis`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `idTrabajo1` FOREIGN KEY (`idTrabajo1`) REFERENCES `trabajos` (`idTrabajo`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `director`
--

DROP TABLE IF EXISTS `director`;
CREATE TABLE `director` (
  `idDir` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(40) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `apellidoD1` varchar(25) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `apellidoD2` varchar(25) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `curp` varchar(20) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `gmail` varchar(45) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `tel1` varchar(16) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `tel2` varchar(16) COLLATE utf8mb3_spanish2_ci DEFAULT NULL,
  `nomusu` varchar(70) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `contraseña` varchar(255) COLLATE utf8mb3_spanish2_ci NOT NULL COMMENT 'Hash de la contraseña, nunca texto plano',
  PRIMARY KEY (`idDir`),
  UNIQUE KEY `idDir_UNIQUE` (`idDir`),
  UNIQUE KEY `curp_UNIQUE` (`curp`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `gestiona`
--

DROP TABLE IF EXISTS `gestiona`;
CREATE TABLE `gestiona` (
  `idProf2` int NOT NULL,
  `idTutor1` int DEFAULT NULL,
  KEY `idProf3_idx` (`idProf2`),
  KEY `idTutor1_idx` (`idTutor1`),
  CONSTRAINT `fk_gestiona_idTutor1` FOREIGN KEY (`idTutor1`) REFERENCES `tutor` (`idTutor`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `fk_gestiona_profesor2` FOREIGN KEY (`idProf2`) REFERENCES `profesor` (`idProfe`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `grupo`
--

DROP TABLE IF EXISTS `grupo`;
CREATE TABLE `grupo` (
  `idGrupo` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(2) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `grado` varchar(2) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `idDir2` int DEFAULT NULL,
  `idProfe1` int DEFAULT NULL,
  PRIMARY KEY (`idGrupo`),
  UNIQUE KEY `idGrupo_UNIQUE` (`idGrupo`),
  KEY `idDir2_idx` (`idDir2`),
  KEY `idProfe1_idx` (`idProfe1`),
  CONSTRAINT `idDir2` FOREIGN KEY (`idDir2`) REFERENCES `director` (`idDir`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `idProfe1` FOREIGN KEY (`idProfe1`) REFERENCES `profesor` (`idProfe`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `pertenece`
--

DROP TABLE IF EXISTS `pertenece`;
CREATE TABLE `pertenece` (
  `ciclo` varchar(20) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `idgrupo1` int NOT NULL,
  `idAlumno1` int NOT NULL,
  KEY `idgrupo1_idx` (`idgrupo1`),
  KEY `idAlumno1_idx` (`idAlumno1`),
  CONSTRAINT `idAlumno1` FOREIGN KEY (`idAlumno1`) REFERENCES `alumno` (`idAlumno`) ON DELETE RESTRICT ON UPDATE RESTRICT,
  CONSTRAINT `idgrupo1` FOREIGN KEY (`idgrupo1`) REFERENCES `grupo` (`idGrupo`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `profesor`
--

DROP TABLE IF EXISTS `profesor`;
CREATE TABLE `profesor` (
  `idProfe` int NOT NULL AUTO_INCREMENT,
  `Nombre` varchar(40) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `apellidoP1` varchar(25) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `apellidoP2` varchar(25) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `curp` varchar(20) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `Gmail` varchar(45) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `Tel1` varchar(16) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `Tel2` varchar(16) COLLATE utf8mb3_spanish2_ci DEFAULT NULL,
  `Contraseña` varchar(255) COLLATE utf8mb3_spanish2_ci NOT NULL COMMENT 'Hash de la contraseña, nunca texto plano',
  `Nomusu` varchar(70) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `idDir1` int NOT NULL,
  PRIMARY KEY (`idProfe`),
  UNIQUE KEY `idProfesor_UNIQUE` (`idProfe`),
  UNIQUE KEY `curp_UNIQUE` (`curp`),
  KEY `idDir_idx` (`idDir1`),
  CONSTRAINT `idDir` FOREIGN KEY (`idDir1`) REFERENCES `director` (`idDir`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `trabajos`
--

DROP TABLE IF EXISTS `trabajos`;
CREATE TABLE `trabajos` (
  `idTrabajo` int NOT NULL AUTO_INCREMENT,
  `tipo` varchar(20) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `nombre` varchar(25) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `fecha` date NOT NULL,
  `calif` varchar(2) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `idAlumno2` int NOT NULL,
  PRIMARY KEY (`idTrabajo`),
  UNIQUE KEY `idTrabajo_UNIQUE` (`idTrabajo`),
  KEY `idAlumno2_idx` (`idAlumno2`),
  CONSTRAINT `idAlumno2` FOREIGN KEY (`idAlumno2`) REFERENCES `alumno` (`idAlumno`) ON DELETE RESTRICT ON UPDATE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

--
-- Table structure for table `tutor`
--

DROP TABLE IF EXISTS `tutor`;
CREATE TABLE `tutor` (
  `idTutor` int NOT NULL AUTO_INCREMENT,
  `nombre` varchar(40) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `apellidoT1` varchar(25) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `apellidoT2` varchar(25) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `curp` varchar(20) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `tel1` varchar(16) COLLATE utf8mb3_spanish2_ci NOT NULL,
  `tel2` varchar(16) COLLATE utf8mb3_spanish2_ci DEFAULT NULL,
  `direccion` varchar(120) COLLATE utf8mb3_spanish2_ci NOT NULL,
  PRIMARY KEY (`idTutor`),
  UNIQUE KEY `idTutor_UNIQUE` (`idTutor`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_spanish2_ci;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
