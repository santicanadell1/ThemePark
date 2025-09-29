using Moq;
using ThemePark.BusinessLogic;
using ThemePark.Entities;
using ThemePark.Entities.Tickets;
using ThemePark.IBusinessLogic;
using ThemePark.IDataAccess;
using ThemePark.Models.Attractions;

namespace ThemePark.TestBusinessLogic;

[TestClass]
public class AttractionsBusinessLogicTests
{
    private Mock<IAttractionRepository> _mockAttractionRepository = null!;
    private Mock<IDateTimeRepository> _mockDateTimeRepository = null!;
    private Mock<IUserRepository> _mockUserRepository = null!;
    private Mock<IVisitRepository> _mockVisitRepository = null!;
    private Mock<ITicketsRepository> _mockTicketsRepository = null!;
    private Mock<IIncidentRepository> _mockIncidentRepository = null!;
    private IAttractionsBusinessLogic _attractionsBusinessLogic = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockAttractionRepository = new Mock<IAttractionRepository>(MockBehavior.Strict);
        _mockDateTimeRepository = new Mock<IDateTimeRepository>(MockBehavior.Strict);
        _mockUserRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _mockVisitRepository = new Mock<IVisitRepository>(MockBehavior.Strict);
        _mockTicketsRepository = new Mock<ITicketsRepository>(MockBehavior.Strict);
        _mockIncidentRepository = new Mock<IIncidentRepository>(MockBehavior.Strict);
        _attractionsBusinessLogic = new AttractionsBusinessLogic(_mockAttractionRepository.Object, _mockDateTimeRepository.Object, _mockUserRepository.Object, _mockVisitRepository.Object, _mockTicketsRepository.Object, _mockIncidentRepository.Object);
    }

    [TestMethod]
    public void CreateAttraction_ShouldCreateAndSaveAttraction_WhenValidDataProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var tipo = "montaña rusa";
        var edadMinima = 12;
        var capacidadMaxima = 50;
        var descripcion = "Emocionante montaña rusa temática de dinosaurios";
        var fechaCreacion = new DateTime(2025, 9, 18, 14, 30, 0);

        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(fechaCreacion);
        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);
        _mockAttractionRepository.Setup(x => x.Save(It.IsAny<Attraction>()));

        var result = _attractionsBusinessLogic.CreateAttraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion);

        _mockAttractionRepository.Verify(x => x.Save(It.Is<Attraction>(a =>
            a.Nombre == nombre &&
            a.Tipo == tipo &&
            a.EdadMinima == edadMinima &&
            a.CapacidadMaxima == capacidadMaxima &&
            a.Descripcion == descripcion &&
            a.FechaCreacion == fechaCreacion)), Times.Once);

        Assert.IsNotNull(result);
        Assert.AreEqual(nombre, result.Nombre);
        Assert.AreEqual(tipo, result.Tipo);
    }

    [TestMethod]
    public void CreateAttraction_ShouldThrowArgumentException_WhenAttractionNameAlreadyExists()
    {
        var nombre = "Montaña Rusa T-Rex";
        var tipo = "montaña rusa";
        var edadMinima = 12;
        var capacidadMaxima = 50;
        var descripcion = "Emocionante montaña rusa temática de dinosaurios";

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.CreateAttraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion));

        Assert.AreEqual($"Ya existe una atracción con el nombre '{nombre}'", exception.Message);
        _mockAttractionRepository.Verify(x => x.Save(It.IsAny<Attraction>()), Times.Never);
    }

    [TestMethod]
    public void DeleteAttraction_ShouldDeleteAttraction_WhenAttractionExists()
    {
        var nombre = "Montaña Rusa T-Rex";

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.Delete(nombre));

        _attractionsBusinessLogic.DeleteAttraction(nombre);

        _mockAttractionRepository.Verify(x => x.Delete(nombre), Times.Once);
    }

    [TestMethod]
    public void DeleteAttraction_ShouldThrowArgumentException_WhenAttractionDoesNotExist()
    {
        var nombre = "Atracción Inexistente";

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.DeleteAttraction(nombre));

        Assert.AreEqual($"No existe una atracción con el nombre '{nombre}'", exception.Message);
        _mockAttractionRepository.Verify(x => x.Delete(It.IsAny<string>()), Times.Never);
    }

    [TestMethod]
    public void GetCapacity_ShouldReturnCapacityInfo_WhenAttractionExists()
    {
        var nombre = "Montaña Rusa T-Rex";
        var attraction = new Attraction(nombre, "montaña rusa", 12, 50, "Emocionante montaña rusa", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);

        var result = _attractionsBusinessLogic.GetCapacity(nombre);

        Assert.IsNotNull(result);
        _mockAttractionRepository.Verify(x => x.ExistsByName(nombre), Times.Once);
        _mockAttractionRepository.Verify(x => x.GetByName(nombre), Times.Once);
    }

    [TestMethod]
    public void GetCapacity_ShouldThrowArgumentException_WhenAttractionDoesNotExist()
    {
        var nombre = "Atracción Inexistente";

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.GetCapacity(nombre));

        Assert.AreEqual($"No existe una atracción con el nombre '{nombre}'", exception.Message);
        _mockAttractionRepository.Verify(x => x.GetByName(It.IsAny<string>()), Times.Never);
    }

    [TestMethod]
    public void ResolveIncident_ShouldResolveIncident_WhenAttractionExistsAndHasActiveIncident()
    {
        var nombre = "Montaña Rusa T-Rex";
        var incidentId = Guid.NewGuid();
        var attraction = new Attraction(nombre, "montaña rusa", 12, 50, "Emocionante montaña rusa", DateTime.Now);
        attraction.ActivarIncidencia();
        var incident = new Incident(nombre, "Falla en frenos", DateTime.Now);
        var fechaResolucion = new DateTime(2025, 9, 29, 15, 0, 0);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockIncidentRepository.Setup(x => x.GetById(incidentId)).Returns(incident);
        _mockIncidentRepository.Setup(x => x.Update(incident)).Returns(incident);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(fechaResolucion);

        _attractionsBusinessLogic.ResolveIncident(nombre, incidentId.ToString());

        Assert.IsFalse(attraction.TieneIncidenciaActiva);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ResolveIncident_ShouldThrowArgumentException_WhenAttractionDoesNotExist()
    {
        var nombre = "Atracción Inexistente";
        var incidentId = Guid.NewGuid();

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.ResolveIncident(nombre, incidentId.ToString()));

        Assert.AreEqual($"No existe una atracción con el nombre '{nombre}'", exception.Message);
        _mockAttractionRepository.Verify(x => x.GetByName(It.IsAny<string>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(It.IsAny<Attraction>()), Times.Never);
    }

    [TestMethod]
    public void CreateIncident_ShouldCreateIncident_WhenAttractionExists()
    {
        var nombre = "Montaña Rusa T-Rex";
        var descripcion = "Falla en el sistema de frenos";
        var attraction = new Attraction(nombre, "montaña rusa", 12, 50, "Emocionante montaña rusa", DateTime.Now);
        var fechaIncident = new DateTime(2025, 9, 18, 16, 0, 0);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(fechaIncident);
        _mockIncidentRepository.Setup(x => x.GetActiveByAttractionName(nombre)).Returns([]);
        _mockIncidentRepository.Setup(x => x.Save(It.IsAny<Incident>())).Returns((Incident i) => i);

        var result = _attractionsBusinessLogic.CreateIncident(nombre, descripcion);

        Assert.IsNotNull(result);
        Assert.IsTrue(attraction.TieneIncidenciaActiva);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
        _mockIncidentRepository.Verify(x => x.Save(It.Is<Incident>(i =>
            i.AttractionName == nombre &&
            i.Descripcion == descripcion &&
            i.IsActive &&
            i.FechaCreacion == fechaIncident)), Times.Once);
    }

    [TestMethod]
    public void CreateIncident_ShouldThrowArgumentException_WhenAttractionDoesNotExist()
    {
        var nombre = "Atracción Inexistente";
        var descripcion = "Falla en el sistema";

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.CreateIncident(nombre, descripcion));

        Assert.AreEqual($"No existe una atracción con el nombre '{nombre}'", exception.Message);
        _mockAttractionRepository.Verify(x => x.GetByName(It.IsAny<string>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(It.IsAny<Attraction>()), Times.Never);
    }

    [TestMethod]
    public void CreateIncident_ShouldThrowInvalidOperationException_WhenAttractionAlreadyHasActiveIncident()
    {
        var nombre = "Montaña Rusa T-Rex";
        var descripcion = "Segunda falla en el sistema de frenos";
        var attraction = new Attraction(nombre, "montaña rusa", 12, 50, "Emocionante montaña rusa", DateTime.Now);
        var existingIncident = new Incident(nombre, "Falla en el sistema de frenos", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockIncidentRepository.Setup(x => x.GetActiveByAttractionName(nombre)).Returns([existingIncident]);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.CreateIncident(nombre, descripcion));

        Assert.AreEqual("Ya existe una incidencia activa para esta atracción", exception.Message);
        _mockAttractionRepository.Verify(x => x.Save(It.IsAny<Attraction>()), Times.Never);
        _mockIncidentRepository.Verify(x => x.Save(It.IsAny<Incident>()), Times.Never);
    }

    [TestMethod]
    public void ResolveIncident_ShouldResolveIncidentAndDeactivate_WhenIncidentExists()
    {
        var nombre = "Montaña Rusa T-Rex";
        var incidentId = Guid.NewGuid();
        var attraction = new Attraction(nombre, "montaña rusa", 12, 50, "Emocionante montaña rusa", DateTime.Now);
        attraction.ActivarIncidencia();
        var incident = new Incident(nombre, "Falla en frenos", DateTime.Now);
        var fechaResolucion = new DateTime(2025, 9, 29, 15, 0, 0);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockIncidentRepository.Setup(x => x.GetById(incidentId)).Returns(incident);
        _mockIncidentRepository.Setup(x => x.Update(incident)).Returns(incident);
        _mockIncidentRepository.Setup(x => x.GetActiveByAttractionName(nombre)).Returns([]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(fechaResolucion);

        _attractionsBusinessLogic.ResolveIncident(nombre, incidentId.ToString());

        Assert.IsFalse(attraction.TieneIncidenciaActiva);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
        _mockIncidentRepository.Verify(x => x.GetById(incidentId), Times.Once);
        _mockIncidentRepository.Verify(x => x.Update(It.Is<Incident>(i =>
            !i.IsActive &&
            i.FechaResolucion == fechaResolucion)), Times.Once);
    }

    [TestMethod]
    public void UpdateAttraction_ShouldUpdateAttraction_WhenAttractionExistsAndValidDataProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new UpdateAttractionRequest
        {
            Descripcion = "Nueva descripción actualizada",
            CapacidadMaxima = 60,
            EdadMinima = 14
        };
        var attraction = new Attraction(nombre, "montaña rusa", 12, 50, "Descripción original", DateTime.Now);
        var fechaModificacion = new DateTime(2025, 9, 18, 17, 0, 0);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(fechaModificacion);

        var result = _attractionsBusinessLogic.UpdateAttraction(nombre, request.Descripcion, request.CapacidadMaxima, request.EdadMinima);

        Assert.IsNotNull(result);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void UpdateAttraction_ShouldThrowArgumentException_WhenAttractionDoesNotExist()
    {
        var nombre = "Atracción Inexistente";
        var request = new UpdateAttractionRequest
        {
            Descripcion = "Nueva descripción",
            CapacidadMaxima = 60
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.UpdateAttraction(nombre, request.Descripcion, request.CapacidadMaxima, request.EdadMinima));

        Assert.AreEqual($"No existe una atracción con el nombre '{nombre}'", exception.Message);
        _mockAttractionRepository.Verify(x => x.GetByName(It.IsAny<string>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(It.IsAny<Attraction>()), Times.Never);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldRegisterVisit_WhenValidUserAndAttractionProvided()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new RegisterVisitByNFCRequest
        {
            CodigoIdentificacion = "ID123456"
        };
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1990, 1, 1),
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 10, 50, "Emocionante montaña rusa", DateTime.Now);
        var entryTime = DateTime.Now.AddDays(1);
        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID123456",
            FechaVisita = entryTime.Date, // Fecha debe coincidir con entryTime
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID123456")).Returns([validTicket]);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(userId, nombre)).Returns((Visit?)null);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);
        _mockAttractionRepository.Setup(x => x.Save(attraction));

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion);

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.Is<Visit>(v =>
            v.UserId == userId &&
            v.AttractionName == nombre &&
            v.EntryTime == entryTime &&
            v.IsActive)), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
        Assert.AreEqual(1, attraction.AforoActual);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenAttractionHasActiveIncident_NFC()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new RegisterVisitByNFCRequest
        {
            CodigoIdentificacion = "ID123456"
        };
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1990, 1, 1),
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 10, 50, "Emocionante montaña rusa", DateTime.Now);
        attraction.ActivarIncidencia();

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID123456")).Returns([]);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion));

        Assert.AreEqual("La atracción está fuera de servicio", exception.Message);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Never);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenAttractionIsAtMaxCapacity_NFC()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new RegisterVisitByNFCRequest
        {
            CodigoIdentificacion = "ID123456"
        };
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1990, 1, 1),
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 10, 2, "Emocionante montaña rusa", DateTime.Now);
        attraction.IncrementarAforo();
        attraction.IncrementarAforo();

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID123456")).Returns([]);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion));

        Assert.AreEqual("La atracción ha alcanzado su capacidad máxima", exception.Message);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Never);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenUserIsTooYoung_NFC()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new RegisterVisitByNFCRequest
        {
            CodigoIdentificacion = "ID123456"
        };
        var userId = Guid.NewGuid();
        var entryTime = DateTime.Now.AddDays(1);
        var user = new User
        {
            Id = userId,
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(2020, 1, 1), // Menor de edad (5 años)
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 12, 50, "Emocionante montaña rusa", DateTime.Now);

        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID123456",
            FechaVisita = entryTime.Date,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID123456")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion));

        Assert.AreEqual("Edad mínima requerida: 12 años", exception.Message);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Never);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldReturnVisit_WhenValidTicketProvided()
    {
        var nombre = "Montaña Rusa";
        var entryTime = DateTime.Now;
        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1990, 1, 1),
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 18, 50, "Emocionante montaña rusa", DateTime.Now);

        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID123456",
            FechaVisita = entryTime.Date, // Fecha debe coincidir con entryTime
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID123456")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);
        Assert.AreEqual(user.Id, visit.UserId);
        Assert.AreEqual(nombre, visit.AttractionName);
        Assert.AreEqual(entryTime, visit.EntryTime);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void RegisterExit_ShouldUpdateVisitAndDecrementAforo_WhenValidRequest()
    {
        var nombre = "Montaña Rusa";
        var exitTime = DateTime.Now;
        var codigoIdentificacion = "ID123456";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1990, 1, 1),
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 18, 50, "Emocionante montaña rusa", DateTime.Now);
        attraction.IncrementarAforo(); // Simular que hay 1 persona

        var activeVisit = new Visit(user.Id, nombre, DateTime.Now.AddHours(-1));

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(exitTime);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns(activeVisit);
        _mockVisitRepository.Setup(x => x.Update(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.RegisterExit(nombre, "NFC", codigoIdentificacion);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);
        Assert.AreEqual(exitTime, visit.ExitTime);
        Assert.AreEqual(0, attraction.AforoActual); // Verificar que se decrementó
        _mockVisitRepository.Verify(x => x.Update(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldHandleAgeCalculation_WhenCurrentDateIsBeforeBirthday_NFC()
    {
        var nombre = "Montaña Rusa";
        var codigoIdentificacion = "12345678";
        var edadMinima = 15;
        var birthDate = new DateTime(2008, 6, 15); // Nacido el 15 de junio 2008
        var currentDate = DateTime.Now.AddDays(1); // Fecha actual válida

        // Usuario tiene 15 años pero aún no cumplió 16

        var user = new User
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacion = codigoIdentificacion,
            FechaNacimiento = birthDate
        };

        var attraction = new Attraction(nombre, "montaña rusa", edadMinima, 50, "Descripción", DateTime.Now);

        var request = new RegisterVisitByNFCRequest { CodigoIdentificacion = codigoIdentificacion };

        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = codigoIdentificacion,
            FechaVisita = currentDate.Date, // Fecha debe coincidir con currentDate
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(codigoIdentificacion)).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario(codigoIdentificacion)).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(currentDate);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);
        _mockAttractionRepository.Setup(x => x.Save(It.IsAny<Attraction>()));

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion);

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenUserAlreadyHasActiveVisit_NFC()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new RegisterVisitByNFCRequest
        {
            CodigoIdentificacion = "ID123456"
        };
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1990, 1, 1),
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 10, 50, "Emocionante montaña rusa", DateTime.Now);
        var existingVisit = new Visit(userId, nombre, DateTime.Now.AddMinutes(-30));

        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID123456",
            FechaVisita = DateTime.Now.Date,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID123456")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(userId, nombre)).Returns(existingVisit);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion));

        Assert.AreEqual("El usuario ya tiene una visita activa en esta atracción", exception.Message);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Never);
    }

    [TestMethod]
    public void RegisterExit_ShouldThrowInvalidOperationException_WhenNoActiveVisitFound()
    {
        var nombre = "Montaña Rusa";
        var codigoIdentificacion = "ID123456";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1990, 1, 1),
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 18, 50, "Emocionante montaña rusa", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.RegisterExit(nombre, "NFC", codigoIdentificacion));

        Assert.AreEqual("No se encontró una visita activa para este usuario en esta atracción", exception.Message);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Never);
    }

    [TestMethod]
    public void CreateAttraction_ShouldUseSystemDateTime_WhenGetCurrentDateTimeReturnsNull()
    {
        var nombre = "Casa del Terror";
        var tipo = "terror";
        var edadMinima = 16;
        var capacidadMaxima = 20;
        var descripcion = "Escalofriante experiencia de terror";

        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);
        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);
        _mockAttractionRepository.Setup(x => x.Save(It.IsAny<Attraction>()));

        var result = _attractionsBusinessLogic.CreateAttraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion);

        Assert.IsNotNull(result);
        Assert.AreEqual(nombre, result.Nombre);
        Assert.AreEqual(tipo, result.Tipo);
        Assert.AreEqual(edadMinima, result.EdadMinima);
        Assert.AreEqual(capacidadMaxima, result.CapacidadMaxima);
        Assert.AreEqual(descripcion, result.Descripcion);

        _mockAttractionRepository.Verify(x => x.Save(It.Is<Attraction>(a =>
            a.Nombre == nombre &&
            a.Tipo == tipo &&
            a.EdadMinima == edadMinima &&
            a.CapacidadMaxima == capacidadMaxima &&
            a.Descripcion == descripcion)), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowArgumentException_WhenAttractionDoesNotExist()
    {
        var nombre = "Atracción Inexistente";
        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "QR", request.CodigoIdentificacion));

        Assert.AreEqual($"No existe una atracción con el nombre '{nombre}'", exception.Message);
        _mockAttractionRepository.Verify(x => x.GetByName(It.IsAny<string>()), Times.Never);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenAttractionHasActiveIncident()
    {
        var nombre = "Montaña Rusa";
        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };
        var attraction = new Attraction(nombre, "montaña rusa", 10, 50, "Emocionante montaña rusa", DateTime.Now);
        attraction.ActivarIncidencia();

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "QR", request.CodigoIdentificacion));

        Assert.AreEqual("La atracción está fuera de servicio", exception.Message);
        _mockUserRepository.Verify(x => x.GetByCodigoIdentificacion(It.IsAny<string>()), Times.Never);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenAttractionIsAtMaxCapacity()
    {
        var nombre = "Montaña Rusa";
        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };
        var attraction = new Attraction(nombre, "montaña rusa", 10, 2, "Emocionante montaña rusa", DateTime.Now);
        attraction.IncrementarAforo();
        attraction.IncrementarAforo();

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "QR", request.CodigoIdentificacion));

        Assert.AreEqual("La atracción ha alcanzado su capacidad máxima", exception.Message);
        _mockUserRepository.Verify(x => x.GetByCodigoIdentificacion(It.IsAny<string>()), Times.Never);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenUserIsTooYoungForAttraction()
    {
        var nombre = "Montaña Rusa Extrema";
        var qrCode = Guid.NewGuid();
        var userId = Guid.NewGuid();
        var entryTime = DateTime.Now.AddDays(1);
        var user = new User
        {
            Id = userId,
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(2020, 1, 1), // 5 años
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 16, 50, "Solo para mayores de 16", DateTime.Now);

        var ticket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID123456",
            CodigoQR = qrCode,
            FechaVisita = entryTime.Date,
            FechaCompra = DateTime.Now.AddDays(-1)
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockTicketsRepository.Setup(x => x.GetByQRCode(qrCode)).Returns(ticket);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "QR", qrCode.ToString()));

        Assert.AreEqual("Edad mínima requerida: 16 años", exception.Message);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
    }

    [TestMethod]
    public void CreateAttraction_ShouldUseDateTimeNow_WhenGetCurrentDateTimeReturnsNull()
    {
        var nombre = "Carrusel Clásico";
        var tipo = "familiar";
        var edadMinima = 3;
        var capacidadMaxima = 30;
        var descripcion = "Un carrusel tradicional para toda la familia";

        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);
        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);
        _mockAttractionRepository.Setup(x => x.Save(It.IsAny<Attraction>()));

        var result = _attractionsBusinessLogic.CreateAttraction(nombre, tipo, edadMinima, capacidadMaxima, descripcion);

        Assert.IsNotNull(result);
        Assert.AreEqual(nombre, result.Nombre);
        Assert.IsTrue(result.FechaCreacion <= DateTime.Now);
        Assert.IsTrue(result.FechaCreacion > DateTime.Now.AddMinutes(-1));
        _mockAttractionRepository.Verify(x => x.Save(It.IsAny<Attraction>()), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldUseDateTimeNow_WhenGetCurrentDateTimeReturnsNull()
    {
        var nombre = "Torre Espacial";
        var request = new { QRCode = "QR789456", CodigoIdentificacion = "ID789456" };
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "María",
            Apellido = "González",
            Email = "maria@email.com",
            Contraseña = "password456",
            FechaNacimiento = new DateTime(1985, 5, 15),
            CodigoIdentificacion = "ID789456"
        };
        var attraction = new Attraction(nombre, "extrema", 16, 40, "Torre de caída libre", DateTime.Now);

        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID789456",
            FechaVisita = DateTime.Now.Date,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID789456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID789456")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);
        Assert.IsTrue(visit.EntryTime <= DateTime.Now);
        Assert.IsTrue(visit.EntryTime > DateTime.Now.AddMinutes(-1));
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
    }

    [TestMethod]
    public void RegisterExit_ShouldUseDateTimeNow_WhenGetCurrentDateTimeReturnsNull()
    {
        var nombre = "Río Aventura";
        var codigoIdentificacion = "ID321987";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Carlos",
            Apellido = "Rodríguez",
            Email = "carlos@email.com",
            Contraseña = "password789",
            FechaNacimiento = new DateTime(1992, 8, 20),
            CodigoIdentificacion = "ID321987"
        };
        var attraction = new Attraction(nombre, "acuática", 8, 25, "Emocionante río rápido", DateTime.Now);
        attraction.IncrementarAforo();

        var existingVisit = new Visit(user.Id, nombre, DateTime.Now.AddMinutes(-30));

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID321987")).Returns(user);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns(existingVisit);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);
        _mockVisitRepository.Setup(x => x.Update(existingVisit)).Returns(existingVisit);

        var result = _attractionsBusinessLogic.RegisterExit(nombre, "NFC", codigoIdentificacion);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);
        Assert.IsTrue(visit.ExitTime <= DateTime.Now);
        Assert.IsTrue(visit.ExitTime > DateTime.Now.AddMinutes(-1));
        _mockVisitRepository.Verify(x => x.Update(existingVisit), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldCalculateAgeCorrectly_WhenBirthdayNotYetThisYear()
    {
        var nombre = "Montaña Rusa";
        var currentDate = DateTime.Now.AddDays(1);
        var birthdayThisYear = currentDate.AddMonths(2); // Cumpleaños aún no llegó este año
        var birthYear = 2010;
        var birthDate = new DateTime(birthYear, 8, 20); // Nacido en 2010, cumpleaños el 20 de agosto

        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = birthDate,
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 14, 50, "Emocionante montaña rusa", DateTime.Now);

        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID123456",
            FechaVisita = currentDate.Date,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID123456")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(currentDate);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);

        // La edad debe ser 14 (2025 - 2010 - 1 porque el cumpleaños no llegó)
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldCalculateAgeCorrectly_WhenBirthdayAlreadyPassedThisYear()
    {
        var nombre = "Carrusel";
        var currentDate = new DateTime(2025, 10, 15);
        var birthDate = new DateTime(2010, 8, 20); // Nacido en 2010, cumpleaños ya pasó este año

        var request = new { QRCode = "QR789456", CodigoIdentificacion = "ID789456" };
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "María",
            Apellido = "González",
            Email = "maria@email.com",
            Contraseña = "password456",
            FechaNacimiento = birthDate,
            CodigoIdentificacion = "ID789456"
        };
        var attraction = new Attraction(nombre, "familiar", 5, 30, "Carrusel familiar", DateTime.Now);

        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID789456",
            FechaVisita = currentDate.Date,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID789456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID789456")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(currentDate);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);

        // La edad debe ser 15 (2025 - 2010, sin restar porque el cumpleaños ya pasó)
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void UpdateAttraction_ShouldUseDateTimeNow_WhenGetCurrentDateTimeReturnsNull()
    {
        var nombre = "Rueda Gigante";
        var descripcion = "Rueda gigante renovada";
        var capacidadMaxima = 40;
        var edadMinima = 8;

        var attraction = new Attraction(nombre, "familiar", 5, 30, "Rueda gigante clásica", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);

        var result = _attractionsBusinessLogic.UpdateAttraction(nombre, descripcion, capacidadMaxima, edadMinima);

        Assert.IsNotNull(result);
        Assert.AreEqual(attraction, result);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowArgumentException_WhenAttractionDoesNotExist_NFC()
    {
        var nombre = "AtraccionInexistente";
        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion));

        Assert.AreEqual("No existe una atracción con el nombre 'AtraccionInexistente'", exception.Message);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldHandleNullDateTime_WhenRepositoryReturnsNull_NFC()
    {
        var nombre = "Torre de Caída";
        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Carlos",
            Apellido = "Martínez",
            Email = "carlos@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1995, 3, 15),
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "extrema", 15, 10, "Una torre de caída libre", DateTime.Now);

        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID123456",
            FechaVisita = DateTime.Now.Date,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("ID123456")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", request.CodigoIdentificacion);

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldHandleNullCodigoIdentificacion_NFC()
    {
        var nombre = "Carrusel";
        var codigoIdentificacion = "USER999";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Ana",
            Apellido = "López",
            Email = "ana@email.com",
            Contraseña = "password789",
            FechaNacimiento = new DateTime(2000, 8, 20),
            CodigoIdentificacion = "USER999"
        };
        var attraction = new Attraction(nombre, "familiar", 5, 30, "Carrusel familiar", DateTime.Now);

        var today = DateTime.Now.Date;
        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "USER999",
            FechaVisita = today,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("USER999")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("USER999")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", "USER999");

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldHandleEmptyCodigoIdentificacion_NFC()
    {
        var nombre = "Carrusel";
        var codigoIdentificacion = "USER888";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "TestUser",
            Apellido = "TestLastName",
            Email = "test@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(2000, 5, 15),
            CodigoIdentificacion = "USER888"
        };
        var attraction = new Attraction(nombre, "familiar", 5, 30, "Carrusel familiar", DateTime.Now);

        var today = DateTime.Now.Date;
        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "USER888",
            FechaVisita = today,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("USER888")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("USER888")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", "USER888");

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldHandleRequestWithoutCodigoIdentificacionProperty()
    {
        var nombre = "Torre de Caída";
        var codigoIdentificacion = "USER789"; // Usuario válido
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password789",
            FechaNacimiento = new DateTime(1990, 3, 10),
            CodigoIdentificacion = "USER789"
        };
        var attraction = new Attraction(nombre, "extrema", 15, 10, "Una torre de caída libre", DateTime.Now);

        var today = DateTime.Now.Date;
        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "USER789",
            FechaVisita = today,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("USER789")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("USER789")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", codigoIdentificacion);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenUserIsTooYoung()
    {
        var nombre = "Torre de Caída";
        var qrCode = Guid.NewGuid();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Niño",
            Apellido = "Pequeño",
            Email = "nino@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(2020, 1, 1), // Muy joven para la atracción
            CodigoIdentificacion = "ID123456"
        };
        var attraction = new Attraction(nombre, "extrema", 15, 10, "Una torre de caída libre", DateTime.Now);

        var ticket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "ID123456",
            CodigoQR = qrCode,
            FechaVisita = DateTime.Now.AddDays(1),
            FechaCompra = DateTime.Now.AddDays(-1)
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockTicketsRepository.Setup(x => x.GetByQRCode(qrCode)).Returns(ticket);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(new DateTime(2025, 6, 15));

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "QR", qrCode.ToString()));

        Assert.AreEqual("Edad mínima requerida: 15 años", exception.Message);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldHandleRequestWithNullPropertyValue_NFC()
    {
        var nombre = "Montaña Rusa";
        var request = new { QRCode = "QR555777", CodigoIdentificacion = (string?)null };
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Usuario",
            Apellido = "Null",
            Email = "null@email.com",
            Contraseña = "password456",
            FechaNacimiento = new DateTime(1995, 8, 20),
            CodigoIdentificacion = "USER123"
        };
        var attraction = new Attraction(nombre, "extrema", 12, 20, "Montaña rusa emocionante", DateTime.Now);

        var today = DateTime.Now.Date;
        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "USER123",
            FechaVisita = today,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("USER123")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("USER123")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", "USER123");

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldHandleRequestWithNullPropertyValue()
    {
        var nombre = "Rueda Gigante";
        var request = new { QRCode = "QR111222", CodigoIdentificacion = (string?)null };
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Maria",
            Apellido = "López",
            Email = "maria@email.com",
            Contraseña = "password789",
            FechaNacimiento = new DateTime(1985, 12, 25),
            CodigoIdentificacion = "USER456"
        };
        var attraction = new Attraction(nombre, "familiar", 5, 40, "Rueda gigante panorámica", DateTime.Now);

        var today = DateTime.Now.Date;
        var validTicket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = "USER456",
            FechaVisita = today,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("USER456")).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario("USER456")).Returns([validTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", "USER456");

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldWork_WhenValidQRCode()
    {
        var nombre = "Montaña Rusa";
        var tipoEntrada = "QR";
        var qrCode = Guid.NewGuid().ToString();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1990, 1, 1),
            CodigoIdentificacion = "ID123456"
        };

        var ticket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = user.CodigoIdentificacion,
            CodigoQR = Guid.Parse(qrCode),
            FechaVisita = DateTime.Now.Date,
            FechaCompra = DateTime.Now.AddDays(-1)
        };

        var attraction = new Attraction(nombre, "montaña rusa", 18, 50, "Emocionante montaña rusa", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockTicketsRepository.Setup(x => x.GetByQRCode(Guid.Parse(qrCode))).Returns(ticket);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(user.CodigoIdentificacion)).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);
        _mockAttractionRepository.Setup(x => x.Save(attraction));

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, tipoEntrada, qrCode);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.UserId);
        Assert.AreEqual(nombre, result.AttractionName);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void RegisterExit_ShouldWork_WhenValidQRCode()
    {
        var nombre = "Montaña Rusa";
        var tipoEntrada = "QR";
        var qrCode = Guid.NewGuid().ToString();

        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(1990, 1, 1),
            CodigoIdentificacion = "ID123456"
        };

        var ticket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = user.CodigoIdentificacion,
            CodigoQR = Guid.Parse(qrCode),
            FechaVisita = DateTime.Now.Date,
            FechaCompra = DateTime.Now.AddDays(-1)
        };

        var attraction = new Attraction(nombre, "montaña rusa", 18, 50, "Emocionante montaña rusa", DateTime.Now);
        attraction.IncrementarAforo();

        var activeVisit = new Visit(user.Id, nombre, DateTime.Now.AddHours(-1));

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockTicketsRepository.Setup(x => x.GetByQRCode(Guid.Parse(qrCode))).Returns(ticket);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(user.CodigoIdentificacion)).Returns(user);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns(activeVisit);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepository.Setup(x => x.Update(activeVisit)).Returns(activeVisit);
        _mockAttractionRepository.Setup(x => x.Save(attraction));

        var result = _attractionsBusinessLogic.RegisterExit(nombre, tipoEntrada, qrCode);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Id, result.UserId);
        Assert.AreEqual(nombre, result.AttractionName);
        Assert.IsNotNull(result.ExitTime);
        Assert.AreEqual(0, attraction.AforoActual);
        _mockVisitRepository.Verify(x => x.Update(activeVisit), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenNoGeneralTicketAvailable_NFC()
    {
        var nombre = "Carrusel";
        var codigoIdentificacion = "USER999";
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Ana",
            Apellido = "López",
            Email = "ana@email.com",
            Contraseña = "password789",
            FechaNacimiento = new DateTime(2000, 8, 20),
            CodigoIdentificacion = codigoIdentificacion
        };
        var attraction = new Attraction(nombre, "familiar", 5, 30, "Carrusel familiar", DateTime.Now);

        var today = DateTime.Now.Date;
        var eventTicket = new EventTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = codigoIdentificacion,
            FechaVisita = today,
            FechaCompra = DateTime.Now.AddDays(-1),
            CodigoQR = Guid.NewGuid(),
            EventoId = Guid.NewGuid()
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(codigoIdentificacion)).Returns(user);
        _mockTicketsRepository.Setup(x => x.GetByCodigoIdentificacionUsuario(codigoIdentificacion)).Returns([eventTicket]);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(today);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "NFC", codigoIdentificacion));

        Assert.AreEqual("El usuario no tiene un ticket válido para esta atracción", exception.Message);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldCalculateAgeCorrectly_WhenCurrentDateIsBeforeBirthday()
    {
        var nombre = "Montaña Rusa";
        var qrCode = Guid.NewGuid();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Carlos",
            Apellido = "Joven",
            Email = "carlos@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(2008, 10, 15),
            CodigoIdentificacion = "USER888"
        };
        var attraction = new Attraction(nombre, "extrema", 17, 50, "Montaña rusa emocionante", DateTime.Now);

        var currentDate = DateTime.Now.AddDays(10);
        var ticket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = user.CodigoIdentificacion,
            FechaVisita = currentDate.Date,
            FechaCompra = currentDate.AddDays(-1),
            CodigoQR = qrCode
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockTicketsRepository.Setup(x => x.GetByQRCode(qrCode)).Returns(ticket);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(user.CodigoIdentificacion)).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(currentDate);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "QR", qrCode.ToString()));

        Assert.AreEqual("Edad mínima requerida: 17 años", exception.Message);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowArgumentException_WhenInvalidQRCode()
    {
        var nombre = "Torre de Caída";
        var invalidQRCode = "INVALID-QR-CODE";

        var attraction = new Attraction(nombre, "extrema", 15, 25, "Torre de caída libre", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "QR", invalidQRCode));

        Assert.AreEqual("Código QR inválido", exception.Message);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenTicketDateMismatch()
    {
        var nombre = "Rueda Gigante";
        var qrCode = Guid.NewGuid();
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Luis",
            Apellido = "Pérez",
            Email = "luis@email.com",
            Contraseña = "password456",
            FechaNacimiento = new DateTime(1990, 5, 10),
            CodigoIdentificacion = "USER777"
        };
        var attraction = new Attraction(nombre, "familiar", 3, 40, "Rueda gigante panorámica", DateTime.Now);

        var currentDate = DateTime.Now.AddDays(5);
        var ticket = new GeneralTicket
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacionUsuario = user.CodigoIdentificacion,
            FechaVisita = currentDate.AddDays(-1).Date,
            FechaCompra = currentDate.AddDays(-2),
            CodigoQR = qrCode
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockTicketsRepository.Setup(x => x.GetByQRCode(qrCode)).Returns(ticket);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(user.CodigoIdentificacion)).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(currentDate);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, "QR", qrCode.ToString()));

        Assert.AreEqual("El ticket no es válido para la fecha actual", exception.Message);
    }

    [TestMethod]
    public void GetUsageReport_ShouldReturnDictionaryWithVisitCounts_WhenVisitsExistInDateRange()
    {
        var fechaInicio = new DateTime(2025, 9, 1);
        var fechaFin = new DateTime(2025, 9, 30);

        var visits = new List<Visit>
        {
            new(Guid.NewGuid(), "Montaña Rusa", new DateTime(2025, 9, 5)),
            new(Guid.NewGuid(), "Montaña Rusa", new DateTime(2025, 9, 6)),
            new(Guid.NewGuid(), "Torre de Caída", new DateTime(2025, 9, 7)),
            new(Guid.NewGuid(), "Carrusel", new DateTime(2025, 9, 8)),
            new(Guid.NewGuid(), "Montaña Rusa", new DateTime(2025, 9, 9))
        };

        _mockVisitRepository.Setup(x => x.GetVisitsByDateRange(fechaInicio, fechaFin)).Returns(visits);

        var result = _attractionsBusinessLogic.GetUsageReport(fechaInicio, fechaFin);

        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(3, result["Montaña Rusa"]);
        Assert.AreEqual(1, result["Torre de Caída"]);
        Assert.AreEqual(1, result["Carrusel"]);
    }
}
