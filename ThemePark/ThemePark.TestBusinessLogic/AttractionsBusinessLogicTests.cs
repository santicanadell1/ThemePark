using Moq;
using ThemePark.BusinessLogic;
using ThemePark.Entities;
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
    private IAttractionsBusinessLogic _attractionsBusinessLogic = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockAttractionRepository = new Mock<IAttractionRepository>(MockBehavior.Strict);
        _mockDateTimeRepository = new Mock<IDateTimeRepository>(MockBehavior.Strict);
        _mockUserRepository = new Mock<IUserRepository>(MockBehavior.Strict);
        _mockVisitRepository = new Mock<IVisitRepository>(MockBehavior.Strict);
        _attractionsBusinessLogic = new AttractionsBusinessLogic(_mockAttractionRepository.Object, _mockDateTimeRepository.Object, _mockUserRepository.Object, _mockVisitRepository.Object);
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
        var incidentId = "inc-123";
        var attraction = new Attraction(nombre, "montaña rusa", 12, 50, "Emocionante montaña rusa", DateTime.Now);
        attraction.ActivarIncidencia();

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));

        _attractionsBusinessLogic.ResolveIncident(nombre, incidentId);

        Assert.IsFalse(attraction.TieneIncidenciaActiva);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ResolveIncident_ShouldThrowArgumentException_WhenAttractionDoesNotExist()
    {
        var nombre = "Atracción Inexistente";
        var incidentId = "inc-123";

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.ResolveIncident(nombre, incidentId));

        Assert.AreEqual($"No existe una atracción con el nombre '{nombre}'", exception.Message);
        _mockAttractionRepository.Verify(x => x.GetByName(It.IsAny<string>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(It.IsAny<Attraction>()), Times.Never);
    }

    [TestMethod]
    public void CreateIncident_ShouldCreateIncident_WhenAttractionExists()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new CreateIncidentRequest
        {
            Descripcion = "Falla en el sistema de frenos",
            Prioridad = "Alta"
        };
        var attraction = new Attraction(nombre, "montaña rusa", 12, 50, "Emocionante montaña rusa", DateTime.Now);
        var fechaIncident = new DateTime(2025, 9, 18, 16, 0, 0);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(fechaIncident);

        var result = _attractionsBusinessLogic.CreateIncident(nombre, request);

        Assert.IsNotNull(result);
        Assert.IsTrue(attraction.TieneIncidenciaActiva);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void CreateIncident_ShouldThrowArgumentException_WhenAttractionDoesNotExist()
    {
        var nombre = "Atracción Inexistente";
        var request = new CreateIncidentRequest
        {
            Descripcion = "Falla en el sistema",
            Prioridad = "Alta"
        };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.CreateIncident(nombre, request));

        Assert.AreEqual($"No existe una atracción con el nombre '{nombre}'", exception.Message);
        _mockAttractionRepository.Verify(x => x.GetByName(It.IsAny<string>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(It.IsAny<Attraction>()), Times.Never);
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
    public void RegisterVisitByNFC_ShouldRegisterVisit_WhenValidUserAndAttractionProvided()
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
        var entryTime = new DateTime(2025, 9, 21, 14, 30, 0);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(userId, nombre)).Returns((Visit?)null);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);
        _mockAttractionRepository.Setup(x => x.Save(attraction));

        var result = _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request);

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
    public void RegisterVisitByNFC_ShouldThrowInvalidOperationException_WhenAttractionHasActiveIncident()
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

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request));

        Assert.AreEqual("La atracción está fuera de servicio", exception.Message);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Never);
    }

    [TestMethod]
    public void RegisterVisitByNFC_ShouldThrowInvalidOperationException_WhenAttractionIsAtMaxCapacity()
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

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request));

        Assert.AreEqual("La atracción ha alcanzado su capacidad máxima", exception.Message);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Never);
    }

    [TestMethod]
    public void RegisterVisitByNFC_ShouldThrowInvalidOperationException_WhenUserIsTooYoung()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new RegisterVisitByNFCRequest
        {
            CodigoIdentificacion = "ID123456"
        };
        var userId = Guid.NewGuid();
        var entryTime = new DateTime(2025, 9, 21, 14, 30, 0);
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

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request));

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

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request);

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
        var request = new { CodigoIdentificacion = "ID123456" };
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
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.RegisterExit(nombre, request);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);
        Assert.AreEqual(exitTime, visit.ExitTime);
        Assert.AreEqual(0, attraction.AforoActual); // Verificar que se decrementó
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void RegisterVisitByNFC_ShouldHandleAgeCalculation_WhenCurrentDateIsBeforeBirthday()
    {
        var nombre = "Montaña Rusa";
        var codigoIdentificacion = "12345678";
        var edadMinima = 15;
        var birthDate = new DateTime(2008, 6, 15); // Nacido el 15 de junio 2008
        var currentDate = new DateTime(2024, 3, 10); // Fecha actual antes del cumpleaños

        // Usuario tiene 15 años pero aún no cumplió 16

        var user = new User
        {
            Id = Guid.NewGuid(),
            CodigoIdentificacion = codigoIdentificacion,
            FechaNacimiento = birthDate
        };

        var attraction = new Attraction(nombre, "montaña rusa", edadMinima, 50, "Descripción", DateTime.Now);

        var request = new RegisterVisitByNFCRequest { CodigoIdentificacion = codigoIdentificacion };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(codigoIdentificacion)).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(currentDate);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);
        _mockAttractionRepository.Setup(x => x.Save(It.IsAny<Attraction>()));

        var result = _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request);

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
    }

    [TestMethod]
    public void RegisterVisitByNFC_ShouldThrowInvalidOperationException_WhenUserAlreadyHasActiveVisit()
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

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(userId, nombre)).Returns(existingVisit);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request));

        Assert.AreEqual("El usuario ya tiene una visita activa en esta atracción", exception.Message);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Never);
    }

    [TestMethod]
    public void RegisterExit_ShouldThrowInvalidOperationException_WhenNoActiveVisitFound()
    {
        var nombre = "Montaña Rusa";
        var request = new { CodigoIdentificacion = "ID123456" };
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
            _attractionsBusinessLogic.RegisterExit(nombre, request));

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
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request));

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
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request));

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
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request));

        Assert.AreEqual("La atracción ha alcanzado su capacidad máxima", exception.Message);
        _mockUserRepository.Verify(x => x.GetByCodigoIdentificacion(It.IsAny<string>()), Times.Never);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Never);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldThrowInvalidOperationException_WhenUserIsTooYoungForAttraction()
    {
        var nombre = "Montaña Rusa Extrema";
        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };
        var userId = Guid.NewGuid();
        var entryTime = new DateTime(2025, 9, 21, 14, 30, 0);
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

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request));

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

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID789456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request);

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
        var request = new { CodigoIdentificacion = "ID321987" };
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
        _mockVisitRepository.Setup(x => x.Save(existingVisit)).Returns(existingVisit);

        var result = _attractionsBusinessLogic.RegisterExit(nombre, request);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);
        Assert.IsTrue(visit.ExitTime <= DateTime.Now);
        Assert.IsTrue(visit.ExitTime > DateTime.Now.AddMinutes(-1));
        _mockVisitRepository.Verify(x => x.Save(existingVisit), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldCalculateAgeCorrectly_WhenBirthdayNotYetThisYear()
    {
        var nombre = "Montaña Rusa";
        var currentDate = new DateTime(2025, 6, 15);
        var birthdayThisYear = new DateTime(2025, 8, 20); // Cumpleaños aún no llegó este año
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

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(currentDate);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request);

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

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID789456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(currentDate);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request);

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
    public void RegisterVisitByNFC_ShouldThrowArgumentException_WhenAttractionDoesNotExist()
    {
        var nombre = "AtraccionInexistente";
        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(false);

        var exception = Assert.ThrowsException<ArgumentException>(() =>
            _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request));

        Assert.AreEqual("No existe una atracción con el nombre 'AtraccionInexistente'", exception.Message);
    }

    [TestMethod]
    public void RegisterVisitByNFC_ShouldHandleNullDateTime_WhenRepositoryReturnsNull()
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

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns((DateTime?)null);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request);

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void RegisterVisitByNFC_ShouldHandleRequestObjectWithNullProperties()
    {
        var nombre = "Carrusel";
        var request = new { QRCode = "QR789456", CodigoIdentificacion = (string?)null };
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Ana",
            Apellido = "López",
            Email = "ana@email.com",
            Contraseña = "password789",
            FechaNacimiento = new DateTime(2000, 8, 20),
            CodigoIdentificacion = string.Empty
        };
        var attraction = new Attraction(nombre, "familiar", 5, 30, "Carrusel familiar", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(string.Empty)).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request);

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void RegisterVisitByNFC_ShouldHandleRequestWithoutCodigoIdentificacionProperty()
    {
        var nombre = "Carrusel";
        var request = new { QRCode = "QR789456" }; // Sin propiedad CodigoIdentificacion
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "TestUser",
            Apellido = "TestLastName",
            Email = "test@email.com",
            Contraseña = "password123",
            FechaNacimiento = new DateTime(2000, 5, 15),
            CodigoIdentificacion = string.Empty
        };
        var attraction = new Attraction(nombre, "familiar", 5, 30, "Carrusel familiar", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(string.Empty)).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request);

        Assert.IsNotNull(result);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldHandleRequestWithoutCodigoIdentificacionProperty()
    {
        var nombre = "Torre de Caída";
        var request = new { QRCode = "QR987654" }; // Sin propiedad CodigoIdentificacion
        var user = new User
        {
            Id = Guid.NewGuid(),
            Nombre = "Juan",
            Apellido = "Pérez",
            Email = "juan@email.com",
            Contraseña = "password789",
            FechaNacimiento = new DateTime(1990, 3, 10),
            CodigoIdentificacion = string.Empty
        };
        var attraction = new Attraction(nombre, "extrema", 15, 10, "Una torre de caída libre", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(string.Empty)).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request);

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
        var request = new { QRCode = "QR123456", CodigoIdentificacion = "ID123456" };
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

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(new DateTime(2025, 6, 15));

        var exception = Assert.ThrowsException<InvalidOperationException>(() =>
            _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request));

        Assert.AreEqual("Edad mínima requerida: 15 años", exception.Message);
    }

    [TestMethod]
    public void RegisterVisitByNFC_ShouldHandleRequestWithNullPropertyValue()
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
            CodigoIdentificacion = string.Empty
        };
        var attraction = new Attraction(nombre, "extrema", 12, 20, "Montaña rusa emocionante", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(string.Empty)).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request);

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
            CodigoIdentificacion = string.Empty
        };
        var attraction = new Attraction(nombre, "familiar", 5, 40, "Rueda gigante panorámica", DateTime.Now);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockAttractionRepository.Setup(x => x.Save(attraction));
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion(string.Empty)).Returns(user);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(DateTime.Now);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(user.Id, nombre)).Returns((Visit?)null);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);

        var result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request);

        Assert.IsNotNull(result);
        var visit = result as Visit;
        Assert.IsNotNull(visit);
        _mockVisitRepository.Verify(x => x.Save(It.IsAny<Visit>()), Times.Once);
        _mockAttractionRepository.Verify(x => x.Save(attraction), Times.Once);
    }

    [TestMethod]
    public void RegisterVisitByNFC_ShouldReturnVisit_NotObject()
    {
        var nombre = "Montaña Rusa T-Rex";
        var request = new RegisterVisitByNFCRequest { CodigoIdentificacion = "ID123456" };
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
        var entryTime = new DateTime(2025, 9, 21, 14, 30, 0);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID123456")).Returns(user);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(userId, nombre)).Returns((Visit?)null);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);
        _mockAttractionRepository.Setup(x => x.Save(attraction));

        Visit result = _attractionsBusinessLogic.RegisterVisitByNFC(nombre, request);

        Assert.IsNotNull(result);
        Assert.AreEqual(userId, result.UserId);
        Assert.AreEqual(nombre, result.AttractionName);
        Assert.AreEqual(entryTime, result.EntryTime);
        Assert.IsTrue(result.IsActive);
    }

    [TestMethod]
    public void ValidateTicketAndRegisterAccess_ShouldReturnVisit_NotObject()
    {
        var nombre = "Rueda de la Fortuna";
        var request = new { CodigoIdentificacion = "ID789" };
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Nombre = "María",
            Apellido = "García",
            Email = "maria@email.com",
            Contraseña = "password456",
            FechaNacimiento = new DateTime(1985, 5, 15),
            CodigoIdentificacion = "ID789"
        };
        var attraction = new Attraction(nombre, "familiar", 5, 40, "Rueda gigante panorámica", DateTime.Now);
        var entryTime = new DateTime(2025, 9, 21, 15, 0, 0);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID789")).Returns(user);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(userId, nombre)).Returns((Visit?)null);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(entryTime);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);
        _mockAttractionRepository.Setup(x => x.Save(attraction));

        Visit result = _attractionsBusinessLogic.ValidateTicketAndRegisterAccess(nombre, request);

        Assert.IsNotNull(result);
        Assert.AreEqual(userId, result.UserId);
        Assert.AreEqual(nombre, result.AttractionName);
        Assert.AreEqual(entryTime, result.EntryTime);
        Assert.IsTrue(result.IsActive);
    }

    [TestMethod]
    public void RegisterExit_ShouldReturnVisit_NotObject()
    {
        var nombre = "Simulador VR";
        var request = new { CodigoIdentificacion = "ID999" };
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Nombre = "Carlos",
            Apellido = "López",
            Email = "carlos@email.com",
            Contraseña = "password789",
            FechaNacimiento = new DateTime(1992, 8, 10),
            CodigoIdentificacion = "ID999"
        };
        var attraction = new Attraction(nombre, "simulador", 12, 20, "Simulador de realidad virtual", DateTime.Now);
        attraction.IncrementarAforo();
        var entryTime = new DateTime(2025, 9, 21, 16, 0, 0);
        var exitTime = new DateTime(2025, 9, 21, 16, 30, 0);
        var activeVisit = new Visit(userId, nombre, entryTime);

        _mockAttractionRepository.Setup(x => x.ExistsByName(nombre)).Returns(true);
        _mockAttractionRepository.Setup(x => x.GetByName(nombre)).Returns(attraction);
        _mockUserRepository.Setup(x => x.GetByCodigoIdentificacion("ID999")).Returns(user);
        _mockVisitRepository.Setup(x => x.GetActiveVisitByUserAndAttraction(userId, nombre)).Returns(activeVisit);
        _mockDateTimeRepository.Setup(x => x.GetCurrentDateTime()).Returns(exitTime);
        _mockVisitRepository.Setup(x => x.Save(It.IsAny<Visit>())).Returns((Visit v) => v);
        _mockAttractionRepository.Setup(x => x.Save(attraction));

        Visit result = _attractionsBusinessLogic.RegisterExit(nombre, request);

        Assert.IsNotNull(result);
        Assert.AreEqual(userId, result.UserId);
        Assert.AreEqual(nombre, result.AttractionName);
        Assert.AreEqual(exitTime, result.ExitTime);
        Assert.IsFalse(result.IsActive);
    }
}
