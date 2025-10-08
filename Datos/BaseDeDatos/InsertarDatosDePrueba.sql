-- ==========================================
-- Script para insertar datos de prueba en ThemeParkDb
-- ==========================================

-- INSTRUCCIONES:
-- 1. Asegúrate de que la base de datos ThemeParkDb ya existe y está seleccionada en DBeaver
-- 2. Ejecuta este script completo para cargar todos los datos de prueba
-- 3. Los datos se insertan en el orden correcto respetando las dependencias entre tablas

-- ==========================================
-- TABLA: __EFMigrationsHistory
-- ==========================================
INSERT INTO dbo.[__EFMigrationsHistory] (MigrationId,ProductVersion) VALUES
	 (N'20251008141958_Initial',N'8.0.0');

-- ==========================================
-- TABLA: SystemDateTimes
-- ==========================================
INSERT INTO dbo.SystemDateTimes (CurrentDateTime) VALUES
	 ('2026-12-12 11:10:00.0000000');

-- ==========================================
-- TABLA: Users (sin dependencias)
-- ==========================================
INSERT INTO dbo.Users (Id,Nombre,Email,Apellido,Contraseña,FechaNacimiento,FechaRegistro,CodigoIdentificacion) VALUES
	 (N'1D88D99C-14B9-4B39-B6BC-75025A145EA0',N'Admin',N'admin@themepark.com',N'Sistema',N'Admin123!','1990-01-01 00:00:00.0000000','2025-10-08 19:07:58.7949667',N'9504C8EF'),
	 (N'075CEA88-F87B-4CFD-BEA9-9009E629BB75',N'Operador',N'operator@themepark.com',N'Principal',N'Operator123!','1992-05-15 00:00:00.0000000','2025-10-08 19:08:00.3735209',N'65D67126'),
	 (N'C7B5FBFD-9B4C-4C9A-8DE3-36401EE173C1',N'Juan',N'juan.perez@email.com',N'Pérez',N'Visitor123!','2000-03-20 00:00:00.0000000','2025-10-08 19:08:00.8194712',N'866FD97E'),
	 (N'5868C220-7746-4C71-923C-39B883C52E56',N'María',N'maria.lopez@email.com',N'López',N'Visitor123!','1998-07-10 00:00:00.0000000','2025-10-08 19:08:01.0373762',N'E40B2AAF'),
	 (N'7F08D13A-885A-48E6-BD50-322B87E319D0',N'Carlos',N'carlos.rodriguez@email.com',N'Rodríguez',N'Visitor123!','2002-11-25 00:00:00.0000000','2025-10-08 19:08:01.2565189',N'ABB0FF0A'),
	 (N'1C0A6122-DCAC-4326-849B-909987417B05',N'Pedro Actualizado',N'pedro.updated@themepark.com',N'Gonzalez',N'Pedro123!','1990-05-15 00:00:00.0000000','2025-10-08 19:08:06.7579411',N'BD2EAB87'),
	 (N'F18D9FCB-80BD-4930-9298-6B1E550D7F5C',N'Niño',N'nino.pequeno@email.com',N'Pequeño',N'Test123!','2015-01-01 00:00:00.0000000','2025-10-08 19:08:09.0238162',N'3F5ECE91');

-- ==========================================
-- TABLA: Attractions (sin dependencias)
-- ==========================================
INSERT INTO dbo.Attractions (Nombre,Tipo,EdadMinima,CapacidadMaxima,Descripcion,FechaCreacion,FechaModificacion,AforoActual,TieneIncidenciaActiva,Points) VALUES
	 (N'Montaña Rusa T-Rex',0,14,60,N'DESCRIPCIÓN ACTUALIZADA: Montaña rusa mejorada con nuevos efectos especiales','2025-10-08 19:07:08.1728109','2026-12-12 11:00:00.0000000',1,0,0),
	 (N'Simulador Jurásico',1,8,30,N'Simulador 4D de viaje en el tiempo al período Jurásico','2025-10-08 19:07:08.1728109',NULL,0,0,0),
	 (N'Mini Carrusel Dino',3,0,2,N'Carrusel pequeño para tests de capacidad','2025-10-08 19:07:08.1728109',NULL,2,0,0),
	 (N'Zona Excavación Arqueológica',3,0,100,N'Área interactiva donde los niños pueden excavar fósiles','2025-10-08 19:07:08.1728109',NULL,0,0,0);

-- ==========================================
-- TABLA: Events (sin dependencias)
-- ==========================================
INSERT INTO dbo.Events (Id,Name,Fecha,Hora,Aforo,CostoAdicional) VALUES
	 (N'FAD9E58A-D98B-4197-98F8-5F4168AB67D3',N'Noche de Dinosaurios','2025-10-15 00:00:00.0000000','20:00:00.0000000',200,15.50),
	 (N'DAF034FF-3F48-4B4C-9744-38712BA2E7AE',N'Evento Test Aforo Limitado','2026-12-12 00:00:00.0000000','14:00:00.0000000',2,10.00);

-- ==========================================
-- TABLA: Configuraciones (sin dependencias)
-- ==========================================
INSERT INTO dbo.Configuraciones (Id) VALUES
	 (N'E0834F16-54D7-4B84-96F7-A6ED5BD4E75B'),
	 (N'C8F45370-B822-421D-800A-AF05EFEC6656'),
	 (N'F02924B9-E6A3-4F7C-B6CD-BA4249FD1D13');

-- ==========================================
-- TABLA: Incidents (sin dependencias)
-- ==========================================
INSERT INTO dbo.Incidents (Id,AttractionName,Descripcion,FechaCreacion,FechaResolucion,IsActive) VALUES
	 (N'674CE53A-FC66-4623-822B-8EE8991203FB',N'Montaña Rusa T-Rex',N'Mantenimiento de emergencia en vía 2','2026-12-12 11:00:00.0000000','2026-12-12 11:00:00.0000000',0);

-- ==========================================
-- TABLA: Roles (depende de Users)
-- ==========================================
INSERT INTO dbo.Roles (Id,UserId,TipoRol,NivelMembresia) VALUES
	 (N'29EBF08A-5C26-4334-A563-406ACAAC983B',N'1D88D99C-14B9-4B39-B6BC-75025A145EA0',N'RolAdministradorParque',NULL),
	 (N'46524619-44E6-412F-8965-C034AC6631A4',N'075CEA88-F87B-4CFD-BEA9-9009E629BB75',N'RolOperadorAtraccion',NULL),
	 (N'6241CDE1-0B71-4F07-83B0-0146F27DA409',N'C7B5FBFD-9B4C-4C9A-8DE3-36401EE173C1',N'RolVisitante',N'Estándar'),
	 (N'4C05590D-7DDC-40A0-853A-1ED39CDC937D',N'5868C220-7746-4C71-923C-39B883C52E56',N'RolVisitante',N'Estándar'),
	 (N'40DC7503-DFC9-4A45-B019-E8C9FCBD0E88',N'7F08D13A-885A-48E6-BD50-322B87E319D0',N'RolVisitante',N'Premium'),
	 (N'6A6349BB-8E59-4599-8D58-18373C75D8B2',N'1C0A6122-DCAC-4326-849B-909987417B05',N'RolVisitante',N'Estándar'),
	 (N'F1167208-42DB-484F-9275-E75EE825E74F',N'F18D9FCB-80BD-4930-9298-6B1E550D7F5C',N'RolVisitante',N'Estándar');

-- ==========================================
-- TABLA: Sessions (depende de Users)
-- ==========================================
INSERT INTO dbo.Sessions (Id,UserId,Token,ExpirationDate,CreatedAt) VALUES
	 (N'C06195EF-308B-41DF-A63E-18A7CA59B519',N'1D88D99C-14B9-4B39-B6BC-75025A145EA0',N'598aa1be-50b3-45c7-933d-9129fde711b6','2025-10-09 19:07:59.7764654','2025-10-08 19:07:59.7761697'),
	 (N'9C2BED13-21A8-4E43-871F-6845E646ED6B',N'075CEA88-F87B-4CFD-BEA9-9009E629BB75',N'73a8c35a-d95a-46ad-b619-621951095a93','2025-10-09 19:08:00.7298124','2025-10-08 19:08:00.7298109'),
	 (N'AC658310-F98C-43C6-890B-AA8CF70894FB',N'C7B5FBFD-9B4C-4C9A-8DE3-36401EE173C1',N'f14256d9-b6ce-4fff-ad02-6ca3c4821448','2025-10-09 19:08:00.9315426','2025-10-08 19:08:00.9315407'),
	 (N'CA8E5A8A-89DE-4ABE-A8D2-FBBFB262C089',N'5868C220-7746-4C71-923C-39B883C52E56',N'71adee08-5e74-4da0-a68c-d6588ee5d1b6','2025-10-09 19:08:01.1547290','2025-10-08 19:08:01.1547274'),
	 (N'9A662F2C-2353-4D20-8248-2F9EFCBD2363',N'7F08D13A-885A-48E6-BD50-322B87E319D0',N'6d65c095-b9d2-4993-8a66-0f3a38aa94d0','2025-10-09 19:08:01.3724442','2025-10-08 19:08:01.3724414'),
	 (N'46C94E43-464A-4F03-BC7C-5FEF9B9DD8B5',N'1C0A6122-DCAC-4326-849B-909987417B05',N'3c7079cf-4ff6-45b6-b792-9d8f15b8e32e','2025-10-09 19:08:07.1969506','2025-10-08 19:08:07.1969494'),
	 (N'0CE14F62-B3BA-4B37-B3E2-D3A436560F1E',N'F18D9FCB-80BD-4930-9298-6B1E550D7F5C',N'51ccf20c-b1b5-4c63-b51a-2d27b29e1ac7','2025-10-09 19:08:09.1307411','2025-10-08 19:08:09.1307391');

-- ==========================================
-- TABLA: Tickets (depende de Events)
-- ==========================================
INSERT INTO dbo.Tickets (Id,CodigoQR,FechaVisita,CodigoIdentificacionUsuario,FechaCompra,TipoTicket,EventoId) VALUES
	 (N'F8F8D6F5-401C-4791-8577-87BDC7D737CD',N'CAE71C66-8AAB-4CC4-B225-E0322A6BA568','2026-12-12 00:00:00.0000000',N'866FD97E','2025-10-08 19:08:08.1289285',N'General',NULL),
	 (N'BF96BD62-9E38-4B8D-900F-62A8AA934BA8',N'AABC1CFB-05FE-4903-91F2-6A86EC201D90','2026-12-12 00:00:00.0000000',N'3F5ECE91','2025-10-08 19:08:09.2293917',N'General',NULL),
	 (N'D41BCCFD-F2B9-4C0C-8CD7-56B087918EF6',N'0AAC2A02-7F23-4BF6-80DA-1532CDE9B234','2026-12-12 00:00:00.0000000',N'E40B2AAF','2025-10-08 19:08:09.7064664',N'General',NULL),
	 (N'CDCB6140-B415-43E5-B3C7-55756FFFF1E6',N'BE3912DE-E222-490F-AC81-F364F8388E33','2026-12-12 00:00:00.0000000',N'866FD97E','2025-10-08 19:08:12.0998986',N'Evento',N'DAF034FF-3F48-4B4C-9744-38712BA2E7AE'),
	 (N'61F18ED4-19F3-40A5-96BB-09619E256130',N'274617CF-03A6-43A6-B37D-E72113A6362F','2026-12-12 00:00:00.0000000',N'E40B2AAF','2025-10-08 19:08:12.3847583',N'Evento',N'DAF034FF-3F48-4B4C-9744-38712BA2E7AE'),
	 (N'1087DDB9-CC95-4788-BB88-C81B519168A9',N'A7CA15E6-AE77-463C-AC54-866E8DE70F62','2026-12-12 00:00:00.0000000',N'ABB0FF0A','2025-10-08 19:08:15.1493749',N'General',NULL);

-- ==========================================
-- TABLA: Visits (depende de Attractions)
-- ==========================================
INSERT INTO dbo.Visits (Id,UserId,AttractionName,AttractionNombre,EntryTime,ExitTime,IsActive,Points) VALUES
	 (N'CD113A56-BCBF-4D1B-9ED6-2AF21EA5CB70',N'C7B5FBFD-9B4C-4C9A-8DE3-36401EE173C1',N'Montaña Rusa T-Rex',NULL,'2026-12-12 11:00:00.0000000','2026-12-12 11:00:00.0000000',0,100),
	 (N'D09EFC72-34FC-490E-B160-7516A0C5B1BA',N'5868C220-7746-4C71-923C-39B883C52E56',N'Montaña Rusa T-Rex',NULL,'2026-12-12 11:00:00.0000000',NULL,1,100),
	 (N'70492698-3CAA-4279-AC31-09D44B09A53E',N'C7B5FBFD-9B4C-4C9A-8DE3-36401EE173C1',N'Simulador Jurásico',NULL,'2026-12-12 11:10:00.0000000','2026-12-12 11:10:00.0000000',0,0),
	 (N'5357DA7E-5F45-41F3-9FA1-8012C83960DF',N'C7B5FBFD-9B4C-4C9A-8DE3-36401EE173C1',N'Mini Carrusel Dino',NULL,'2026-12-12 11:10:00.0000000','2026-12-12 11:10:00.0000000',0,0),
	 (N'2F613017-F6FF-4721-9C7F-4329ED4860B6',N'5868C220-7746-4C71-923C-39B883C52E56',N'Mini Carrusel Dino',NULL,'2026-12-12 11:10:00.0000000',NULL,1,0),
	 (N'6BDF9D9D-3C45-4D2B-B701-F56D97756FFD',N'7F08D13A-885A-48E6-BD50-322B87E319D0',N'Mini Carrusel Dino',NULL,'2026-12-12 11:10:00.0000000',NULL,1,0),
	 (N'FF148C19-44D2-4B3D-BF6E-1CF4F1124ADC',N'C7B5FBFD-9B4C-4C9A-8DE3-36401EE173C1',N'Espectáculo Dinosaurios Vivos',NULL,'2026-12-12 11:10:00.0000000',NULL,1,50);

-- ==========================================
-- TABLA: EventAttractions (depende de Attractions y Events)
-- ==========================================
INSERT INTO dbo.EventAttractions (AtraccionesNombre,EventId) VALUES
	 (N'Montaña Rusa T-Rex',N'FAD9E58A-D98B-4197-98F8-5F4168AB67D3'),
	 (N'Simulador Jurásico',N'FAD9E58A-D98B-4197-98F8-5F4168AB67D3'),
	 (N'Montaña Rusa T-Rex',N'DAF034FF-3F48-4B4C-9744-38712BA2E7AE');

-- ==========================================
-- TABLA: ConfiguracionesPorAtraccion (depende de Configuraciones)
-- ==========================================
INSERT INTO dbo.ConfiguracionesPorAtraccion (Id,Valores) VALUES
	 (N'E0834F16-54D7-4B84-96F7-A6ED5BD4E75B',N'{"MontañaRusa":100,"Simulador":80,"Espectaculo":50,"ZonaInteractiva":30}');

-- ==========================================
-- TABLA: ConfiguracionesPorCombo (depende de Configuraciones)
-- ==========================================
INSERT INTO dbo.ConfiguracionesPorCombo (Id,VentanaTemporalMinutos,BonusMultiplicador,MinimoAtracciones) VALUES
	 (N'C8F45370-B822-421D-800A-AF05EFEC6656',60,50,3);

-- ==========================================
-- TABLA: ConfiguracionesPorEvento (depende de Configuraciones)
-- ==========================================
INSERT INTO dbo.ConfiguracionesPorEvento (Id,Puntos,Evento) VALUES
	 (N'F02924B9-E6A3-4F7C-B6CD-BA4249FD1D13',2,N'Noche de Dinosaurios');

-- ==========================================
-- TABLA: ScoringStrategies (depende de Configuraciones)
-- ==========================================
INSERT INTO dbo.ScoringStrategies (Id,Name,Description,ConfiguracionId,Active,[Type],CreatedDate) VALUES
	 (N'95DC289A-DCD3-4B73-4C78-08DE06B7268A',N'PuntuacionPorAtraccion',N'Otorga puntos fijos por tipo de atracción visitada',N'E0834F16-54D7-4B84-96F7-A6ED5BD4E75B',0,N'PuntuacionPorAtraccion','2025-10-08 22:08:02.8385503'),
	 (N'ED67985E-BBC1-4C15-4C79-08DE06B7268A',N'PuntuacionCombo',N'Bonifica visitar múltiples atracciones diferentes en tiempo limitado',N'C8F45370-B822-421D-800A-AF05EFEC6656',0,N'PuntuacionCombo','2025-10-08 22:08:03.5904650'),
	 (N'FAAF3B6C-60E0-4ED8-4C7A-08DE06B7268A',N'PuntuacionPorEvento',N'Multiplica puntos durante eventos especiales',N'F02924B9-E6A3-4F7C-B6CD-BA4249FD1D13',1,N'PuntuacionPorEvento','2025-10-08 22:08:03.7378657');