CREATE DATABASE ProyectoDB
GO

USE ProyectoDB

/*==============================================================*/
/* DBMS name:      Microsoft SQL Server 2017                    */
/* Created on:     7/6/2026 11:08:30                            */
/*==============================================================*/


if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('ASISTENCIAS') and o.name = 'FK_ASISTENC_RELATIONS_ALUMNOS')
alter table ASISTENCIAS
   drop constraint FK_ASISTENC_RELATIONS_ALUMNOS
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('ASISTENCIAS') and o.name = 'FK_ASISTENC_RELATIONS_MATERIAS')
alter table ASISTENCIAS
   drop constraint FK_ASISTENC_RELATIONS_MATERIAS
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('CALIFICACIONES') and o.name = 'FK_CALIFICA_RELATIONS_ALUMNOS')
alter table CALIFICACIONES
   drop constraint FK_CALIFICA_RELATIONS_ALUMNOS
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('CALIFICACIONES') and o.name = 'FK_CALIFICA_RELATIONS_MATERIAS')
alter table CALIFICACIONES
   drop constraint FK_CALIFICA_RELATIONS_MATERIAS
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('MATERIAS') and o.name = 'FK_MATERIAS_RELATIONS_PROFESOR')
alter table MATERIAS
   drop constraint FK_MATERIAS_RELATIONS_PROFESOR
go

if exists (select 1
            from  sysindexes
           where  id    = object_id('ALUMNOS')
            and   name  = 'RELATIONSHIP_4_FK'
            and   indid > 0
            and   indid < 255)
   drop index ALUMNOS.RELATIONSHIP_4_FK
go

if exists (select 1
            from  sysindexes
           where  id    = object_id('ALUMNOS')
            and   name  = 'RELATIONSHIP_5_FK'
            and   indid > 0
            and   indid < 255)
   drop index ALUMNOS.RELATIONSHIP_5_FK
go

if exists (select 1
            from  sysobjects
           where  id = object_id('ALUMNOS')
            and   type = 'U')
   drop table ALUMNOS
go

if exists (select 1
            from  sysobjects
           where  id = object_id('ASISTENCIAS')
            and   type = 'U')
   drop table ASISTENCIAS
go

if exists (select 1
            from  sysobjects
           where  id = object_id('CALIFICACIONES')
            and   type = 'U')
   drop table CALIFICACIONES
go

if exists (select 1
            from  sysindexes
           where  id    = object_id('MATERIAS')
            and   name  = 'RELATIONSHIP_8_FK'
            and   indid > 0
            and   indid < 255)
   drop index MATERIAS.RELATIONSHIP_8_FK
go

if exists (select 1
            from  sysindexes
           where  id    = object_id('MATERIAS')
            and   name  = 'RELATIONSHIP_6_FK'
            and   indid > 0
            and   indid < 255)
   drop index MATERIAS.RELATIONSHIP_6_FK
go

if exists (select 1
            from  sysobjects
           where  id = object_id('MATERIAS')
            and   type = 'U')
   drop table MATERIAS
go

if exists (select 1
            from  sysindexes
           where  id    = object_id('PROFESORES')
            and   name  = 'RELATIONSHIP_7_FK'
            and   indid > 0
            and   indid < 255)
   drop index PROFESORES.RELATIONSHIP_7_FK
go

if exists (select 1
            from  sysobjects
           where  id = object_id('PROFESORES')
            and   type = 'U')
   drop table PROFESORES
go

/*==============================================================*/
/* Table: ALUMNOS                                               */
/*==============================================================*/
create table ALUMNOS (
   ID_ALUMNO            int                  not null,
   NOMBRE               varchar(50)          not null,
   MATERIA              varchar(100)         not null,
   APELLIDO             varchar(50)          not null,
   FECHA_NACIMIENTO     datetime             not null,
   CORREO               varchar(100)         not null,
   constraint PK_ALUMNOS primary key (ID_ALUMNO)
)
go

/*==============================================================*/
/* Index: RELATIONSHIP_5_FK                                     */
/*==============================================================*/




create nonclustered index RELATIONSHIP_5_FK on ALUMNOS (ID_ALUMNO ASC)
go

/*==============================================================*/
/* Index: RELATIONSHIP_4_FK                                     */
/*==============================================================*/




create nonclustered index RELATIONSHIP_4_FK on ALUMNOS (ID_ALUMNO ASC)
go

/*==============================================================*/
/* Table: ASISTENCIAS                                           */
/*==============================================================*/
create table ASISTENCIAS (
   ID_ASISTENCIA        int                  not null,
   ID_ALUMNO            int                  null,
   ID_MATERIA           int                  null,
   FECHA                datetime             not null,
   ESTADO               char(1)              not null,
   constraint PK_ASISTENCIAS primary key (ID_ASISTENCIA)
)
go

/*==============================================================*/
/* Table: CALIFICACIONES                                        */
/*==============================================================*/
create table CALIFICACIONES (
   ID_CALIFICACIONES    int                  not null,
   ID_ALUMNO            int                  null,
   ID_MATERIA           int                  null,
   CALIFICACION         decimal(4,2)         not null,
   PERIODO              varchar(30)          not null,
   FECHA_REGISTRO       datetime             not null,
   constraint PK_CALIFICACIONES primary key (ID_CALIFICACIONES)
)
go

/*==============================================================*/
/* Table: MATERIAS                                              */
/*==============================================================*/
create table MATERIAS (
   ID_MATERIA           int                  not null,
   ID_PROFESOR          int                  null,
   MATERIA              varchar(100)         not null,
   constraint PK_MATERIAS primary key (ID_MATERIA)
)
go

/*==============================================================*/
/* Index: RELATIONSHIP_6_FK                                     */
/*==============================================================*/




create nonclustered index RELATIONSHIP_6_FK on MATERIAS (ID_MATERIA ASC)
go

/*==============================================================*/
/* Index: RELATIONSHIP_8_FK                                     */
/*==============================================================*/




create nonclustered index RELATIONSHIP_8_FK on MATERIAS (ID_MATERIA ASC)
go

/*==============================================================*/
/* Table: PROFESORES                                            */
/*==============================================================*/
create table PROFESORES (
   ID_PROFESOR          int                  not null,
   MATERIA              varchar(100)         not null,
   APELLIDO             varchar(50)          not null,
   ESPECIALIDAD         varchar(100)         not null,
   constraint PK_PROFESORES primary key (ID_PROFESOR)
)
go

/*==============================================================*/
/* Index: RELATIONSHIP_7_FK                                     */
/*==============================================================*/




create nonclustered index RELATIONSHIP_7_FK on PROFESORES (ID_PROFESOR ASC)
go

alter table ASISTENCIAS
   add constraint FK_ASISTENC_RELATIONS_ALUMNOS foreign key (ID_ALUMNO)
      references ALUMNOS (ID_ALUMNO)
go

alter table ASISTENCIAS
   add constraint FK_ASISTENC_RELATIONS_MATERIAS foreign key (ID_MATERIA)
      references MATERIAS (ID_MATERIA)
go

alter table CALIFICACIONES
   add constraint FK_CALIFICA_RELATIONS_ALUMNOS foreign key (ID_ALUMNO)
      references ALUMNOS (ID_ALUMNO)
go

alter table CALIFICACIONES
   add constraint FK_CALIFICA_RELATIONS_MATERIAS foreign key (ID_MATERIA)
      references MATERIAS (ID_MATERIA)
go

alter table MATERIAS
   add constraint FK_MATERIAS_RELATIONS_PROFESOR foreign key (ID_PROFESOR)
      references PROFESORES (ID_PROFESOR)
go

INSERT INTO ALUMNOS (ID_ALUMNO, NOMBRE, MATERIA, APELLIDO, FECHA_NACIMIENTO, CORREO) VALUES 
(1,'Alexis','Matematicas','Pérez','2000-01-01','alexis@gmail.com'),
(2,'Maria','Historia','Gomez','2001-02-02','mariagomez@gmail.com'),
(3,'Luis','Ciencias','Lopez','2002-03-03','luislopez@gmail.com');

INSERT INTO PROFESORES (ID_PROFESOR, MATERIA, APELLIDO, ESPECIALIDAD) VALUES 
(1, 'Matematicas', 'P. Garcia', 'lic. en Matemáticas'),
(2, 'Historia', 'M. Lopez', 'lic. en Historia'),
(3, 'Ciencias', 'R. Perez', 'lic. en Biología'),
(4, 'Ingles', 'A. Hernandez', 'lic. en Idiomas'),
(5, 'Español', 'C. Sanchez', 'lic. en Literatura'),
(6, 'Geografia', 'J. Ramirez', 'lic. en Geografía'),
(7, 'Educacion Fisica', 'L. Martinez', 'lic. en Educación Física');

INSERT INTO MATERIAS (ID_MATERIA, ID_PROFESOR, MATERIA) VALUES 
(1, 1, 'Matematicas'),
(2, 2, 'Historia'),
(3, 3, 'Ciencias'),
(4, 4, 'Ingles'),
(5, 5, 'Español'),
(6, 6, 'Geografia');


INSERT INTO ASISTENCIAS (ID_ASISTENCIA, ID_ALUMNO, ID_MATERIA, FECHA, ESTADO) VALUES 
(1, 1, 1, '2024-01-01', 'P'),
(2, 2, 2, '2024-01-02', 'A'),
(3, 3, 3, '2024-01-03', 'P');   

select * from ALUMNOS
select * from Asistencias
select * from MATERIAS
select * from PROFESORES

CREATE PROCEDURE sp_MostrarProfesores
@Id_Profesor INT = NULL
AS
BEGIN
    IF @Id_Profesor IS NULL OR @Id_Profesor = 0
    BEGIN
        SELECT ID_PROFESOR, MATERIA, APELLIDO, ESPECIALIDAD FROM PROFESORES;
    END
    ELSE
    BEGIN
        SELECT ID_PROFESOR, MATERIA, APELLIDO, ESPECIALIDAD FROM PROFESORES WHERE ID_PROFESOR = @Id_Profesor;
    END
END
GO

CREATE PROCEDURE sp_AgregarProfesor
@Id_Profesor INT,
@Materia VARCHAR(100),
@Apellido VARCHAR(50),
@Especialidad VARCHAR(100)
AS
BEGIN
    INSERT INTO PROFESORES (ID_PROFESOR, MATERIA, APELLIDO, ESPECIALIDAD) VALUES (@Id_Profesor, @Materia, @Apellido, @Especialidad);
END
GO

CREATE PROCEDURE sp_ModificarProfesor
@Id_Profesor INT,
@Materia VARCHAR(100),
@Apellido VARCHAR(50),
@Especialidad VARCHAR(100)
AS
BEGIN
    UPDATE PROFESORES SET MATERIA = @Materia, APELLIDO = @Apellido, ESPECIALIDAD = @Especialidad WHERE ID_PROFESOR = @Id_Profesor;
END
GO

CREATE PROCEDURE sp_EliminarProfesor
@Id_Profesor INT
AS
BEGIN
    DELETE FROM PROFESORES WHERE ID_PROFESOR = @Id_Profesor;
END
GO