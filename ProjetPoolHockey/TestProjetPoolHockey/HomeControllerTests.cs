using Moq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjetPoolHockey.Controllers;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using ProjetPoolHockey.Models;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ProjetPoolHockey.Utility;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Routing;


public class HomeControllerTests
{
    private HomeController _controller;
    private Mock<ILogger<HomeController>> _mockLogger;
    private Mock<IParticipantService> _mockService;
    private Mock<UserManager<Participant>> _mockUserManager;
    private Mock<SignInManager<Participant>> _mockSignInManager;
    private Mock<HttpContext> _mockHttpContext;
    private TempDataDictionary _tempData; // Utiliser un vrai TempDataDictionary pour tester
    private Mock<IAuthenticationService> _mockAuthService;
    private Mock<IServiceProvider> _mockServiceProvider;
    private Mock<IUrlHelperFactory> _mockUrlHelperFactory;
    private Mock<IUrlHelper> _mockUrlHelper;

    public HomeControllerTests()
    {
        // Initialisation des mocks
        _mockLogger = new Mock<ILogger<HomeController>>();
        _mockService = new Mock<IParticipantService>();
        _mockHttpContext = new Mock<HttpContext>();
        _mockAuthService = new Mock<IAuthenticationService>();
        _mockServiceProvider = new Mock<IServiceProvider>();
        _mockUrlHelperFactory = new Mock<IUrlHelperFactory>();
        _mockUrlHelper = new Mock<IUrlHelper>();


        // Utilisation d'une véritable instance de TempDataDictionary
        _tempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
        // Configuration du mock du service provider pour renvoyer le IAuthenticationService
        _mockServiceProvider.Setup(sp => sp.GetService(typeof(IAuthenticationService))).Returns(_mockAuthService.Object);
        _mockServiceProvider.Setup(sp => sp.GetService(typeof(IUrlHelperFactory))).Returns(_mockUrlHelperFactory.Object);

        // Configuration du mock de IUrlHelperFactory pour renvoyer le mock d'IUrlHelper
        _mockUrlHelperFactory.Setup(f => f.GetUrlHelper(It.IsAny<ActionContext>())).Returns(_mockUrlHelper.Object);

        // Ajouter le service provider au HttpContext
        _mockHttpContext.Setup(ctx => ctx.RequestServices).Returns(_mockServiceProvider.Object);

        // Mock pour SignOutAsync de HttpContext
        _mockAuthService.Setup(auth => auth.SignOutAsync(_mockHttpContext.Object,CookieAuthenticationDefaults.AuthenticationScheme, It.IsAny<AuthenticationProperties>()))
                        .Returns(Task.CompletedTask);

        // Création des mocks de UserManager et SignInManager
        _mockUserManager = new Mock<UserManager<Participant>>(Mock.Of<IUserStore<Participant>>(), null, null, null, null, null, null, null, null);
        _mockSignInManager = new Mock<SignInManager<Participant>>(_mockUserManager.Object, Mock.Of<IHttpContextAccessor>(), Mock.Of<IUserClaimsPrincipalFactory<Participant>>(), null, null, null, null);

        // Initialisation du contrôleur avec les mocks
        _controller = new HomeController(_mockLogger.Object, _mockService.Object, _mockUserManager.Object, _mockSignInManager.Object)
        {
            TempData = _tempData,
            ControllerContext = new ControllerContext
            {
                HttpContext = _mockHttpContext.Object
            }
        };
    }


    [Fact]
    public async Task Index_ReturnsViewWithListOfParticipants()
    {
        // Arrange
        var participantsVM = new List<ScoreParticipantsVM>
        {
            new ScoreParticipantsVM { Pseudo = "User1", Pointage = 10 },
            new ScoreParticipantsVM { Pseudo = "User2", Pointage = 20 },
            new ScoreParticipantsVM { Pseudo = "User3", Pointage = 30 },
            new ScoreParticipantsVM { Pseudo = "User4", Pointage = 40 },
            new ScoreParticipantsVM { Pseudo = "User5", Pointage = 50 }
        };
        _mockService.Setup(s => s.GetScoreParticipantsVM()).ReturnsAsync(participantsVM);

        // Act
        var result = await _controller.Index();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsAssignableFrom<List<ScoreParticipantsVM>>(viewResult.Model);
        Assert.Equal(participantsVM.Count, model.Count);
    }


    [Fact]
    public void Inscription_ReturnsView()
    {
        // Act
        var result = _controller.Inscription();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
    }


    [Fact]
    public async Task Inscription_Post_Failure_ReturnsViewWithErrors()
    {
        // Arrange
        var inscriptionVM = new InscriptionVM
        {
            Pseudo = "takenuser",
            Nom = "Test",
            Prenom = "User",
            Courriel = "takenuser@example.com",
            MotPasse = "password123",
            MotPasseConfirmation = "password123",
            EstAvise = true
        };

        // Simuler une erreur lors de la création d'un utilisateur
        var errors = new List<IdentityError> { new IdentityError { Description = "Le pseudo est déjà pris" } };

        // Mock des dépendances
        var mockLogger = new Mock<ILogger<HomeController>>();
        var mockService = new Mock<IParticipantService>();

        // Création d'un mock de UserManager avec un store factice
        var mockUserManager = new Mock<UserManager<Participant>>(Mock.Of<IUserStore<Participant>>(), null, null, null, null, null, null, null, null);
        var mockSignInManager = new Mock<SignInManager<Participant>>(mockUserManager.Object, Mock.Of<IHttpContextAccessor>(), Mock.Of<IUserClaimsPrincipalFactory<Participant>>(), null, null, null, null);

        // Configurer le mock pour qu'il retourne un IdentityResult avec une erreur
        mockUserManager.Setup(um => um.CreateAsync(It.IsAny<Participant>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));  // Retourner un IdentityResult avec des erreurs

        mockUserManager.Setup(um => um.AddToRoleAsync(It.IsAny<Participant>(), "participant"))
            .ReturnsAsync(IdentityResult.Success);

        // Création du contrôleur avec les dépendances mockées
        var controller = new HomeController(mockLogger.Object, mockService.Object, mockUserManager.Object, mockSignInManager.Object);

        // Act
        var result = await controller.Inscription(inscriptionVM);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.True(viewResult.ViewData.ModelState.ContainsKey(string.Empty)); // Vérifie qu'il y a une erreur globale
        var errorMessage = viewResult.ViewData.ModelState[string.Empty].Errors.First().ErrorMessage;
        Assert.Equal("Le pseudo est déjà pris", errorMessage); // Vérifie que l'erreur correspond à celle que nous avons simulée
    }


    [Fact]
    public async Task Inscription_Post_InvalidPasswordConfirmation_ReturnsViewWithError()
    {
        // Arrange
        var inscriptionVM = new InscriptionVM
        {
            Pseudo = "testuser",
            Nom = "Test",
            Prenom = "User",
            Courriel = "test@example.com",
            MotPasse = "password123",
            MotPasseConfirmation = "differentpassword123", // Mot de passe ne correspondant pas
            EstAvise = true
        };

        // Mock des dépendances
        var mockLogger = new Mock<ILogger<HomeController>>();
        var mockService = new Mock<IParticipantService>();

        // Création d'un mock de UserManager avec un store factice
        var mockUserManager = new Mock<UserManager<Participant>>(Mock.Of<IUserStore<Participant>>(), null, null, null, null, null, null, null, null);
        var mockSignInManager = new Mock<SignInManager<Participant>>(mockUserManager.Object, Mock.Of<IHttpContextAccessor>(), Mock.Of<IUserClaimsPrincipalFactory<Participant>>(), null, null, null, null);

        // Simuler une erreur lors de la création d'un utilisateur
        var errors = new List<IdentityError> { new IdentityError { Description = "" } };

        // Configurer le mock pour qu'il retourne un IdentityResult avec une erreur
        mockUserManager.Setup(um => um.CreateAsync(It.IsAny<Participant>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(errors.ToArray()));  // Retourner un IdentityResult avec des erreurs

        // Création du contrôleur avec les dépendances mockées
        var controller = new HomeController(mockLogger.Object, mockService.Object, mockUserManager.Object, mockSignInManager.Object);

        // Act
        var result = await controller.Inscription(inscriptionVM);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.True(viewResult.ViewData.ModelState.ContainsKey("MotPasseConfirmation"));
        var errorMessage = viewResult.ViewData.ModelState["MotPasseConfirmation"].Errors.First().ErrorMessage;
        Assert.Equal("Les mots de passe ne correspondent pas.", errorMessage); // Vérifie l'erreur attendue
    }


    [Fact]
    public async Task Inscription_Post_ValidData_RedirectsToIndex_WithTempDataSuccessMessage()
    {
        // Arrange
        var inscriptionVM = new InscriptionVM
        {
            Pseudo = "validuser",
            Nom = "Test",
            Prenom = "User",
            Courriel = "validuser@example.com",
            MotPasse = "password123",
            MotPasseConfirmation = "password123",
            EstAvise = true
        };

        // Mock de la méthode CreateAsync pour simuler un succès
        _mockUserManager.Setup(um => um.CreateAsync(It.IsAny<Participant>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Success);  // Inscription réussie

        // Mock de l'ajout au rôle
        _mockUserManager.Setup(um => um.AddToRoleAsync(It.IsAny<Participant>(), "participant"))
            .ReturnsAsync(IdentityResult.Success);  // Ajout au rôle réussi

        // Simulation de TempData
        var tempDataProvider = new Mock<ITempDataProvider>();
        var tempData = new TempDataDictionary(new DefaultHttpContext(), tempDataProvider.Object);

        // Création du contrôleur avec les dépendances mockées et TempData simulé
        _controller.TempData = tempData;

        // Act
        var result = await _controller.Inscription(inscriptionVM);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);  // Vérifie que c'est bien une redirection
        Assert.Equal("Index", redirectResult.ActionName);  // Vérifie que la redirection se fait vers "Index"
        Assert.Equal("Home", redirectResult.ControllerName);  // Vérifie que le contrôleur est bien "Home"

        // Vérifie que TempData contient la clé "Success"
        var tempDataSuccessMessage = _controller.TempData["Success"];
        Assert.Equal("Bienvenue dans le pool, User", tempDataSuccessMessage);  // Vérifie que le message de succès est correct
    }


    [Fact]
    public async Task Connexion_Successful_Returns_RedirectToHome()
    {
        // Arrange
        var connexionVM = new ConnexionVM { Identifiant = "validuser", MotDePasse = "password" };
        var user = new Participant { Id = 1, Pseudo = "validuser", Email = "validuser@example.com" };

        // Créer une liste simulée d'utilisateurs et la convertir en IQueryable
        var users = new List<Participant> { user }.AsQueryable();

        // Moquer la méthode Users pour retourner la liste simulée d'utilisateurs
        var mockUsersDbSet = new Mock<DbSet<Participant>>();
        mockUsersDbSet.As<IQueryable<Participant>>().Setup(m => m.Provider).Returns(users.Provider);
        mockUsersDbSet.As<IQueryable<Participant>>().Setup(m => m.Expression).Returns(users.Expression);
        mockUsersDbSet.As<IQueryable<Participant>>().Setup(m => m.ElementType).Returns(users.ElementType);
        mockUsersDbSet.As<IQueryable<Participant>>().Setup(m => m.GetEnumerator()).Returns(users.GetEnumerator());

        _mockUserManager.Setup(um => um.Users).Returns(mockUsersDbSet.Object);
        _mockUserManager.Setup(um => um.CheckPasswordAsync(user, "password")).ReturnsAsync(true);
        _mockSignInManager.Setup(sm => sm.CanSignInAsync(user)).ReturnsAsync(true);

        // Act
        var result = await _controller.Connexion(connexionVM);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Home", redirectResult.ControllerName);
        //_tempData.Verify(tempData => tempData.Add(It.Is<string>(s => s == AppConstants.Success), It.Is<string>(s => s.Contains("Bienvenue"))), Times.Once);
    }


    [Fact]
    public async Task Connexion_InvalidPassword_Returns_ErrorMessage()
    {
        // Arrange
        var connexionVM = new ConnexionVM { Identifiant = "validuser", MotDePasse = "wrongpassword" };
        var user = new Participant { Id = 1, Pseudo = "validuser", Email = "validuser@example.com" };

        // Créer une liste d'utilisateurs pour la simulation
        var users = new List<Participant> { user };

        // Créer un mock DbSet et simuler IQueryable<Participant>
        var mockUsersDbSet = new Mock<DbSet<Participant>>();

        mockUsersDbSet.As<IQueryable<Participant>>()
                      .Setup(m => m.Provider).Returns(users.AsQueryable().Provider);
        mockUsersDbSet.As<IQueryable<Participant>>()
                      .Setup(m => m.Expression).Returns(users.AsQueryable().Expression);
        mockUsersDbSet.As<IQueryable<Participant>>()
                      .Setup(m => m.ElementType).Returns(users.AsQueryable().ElementType);
        mockUsersDbSet.As<IQueryable<Participant>>()
                      .Setup(m => m.GetEnumerator()).Returns(users.GetEnumerator());

        // Moquer la propriété Users de _mockUserManager pour qu'elle retourne le DbSet simulé
        _mockUserManager.Setup(um => um.Users).Returns(mockUsersDbSet.Object);

        // Moquer CheckPasswordAsync pour un mot de passe incorrect
        _mockUserManager.Setup(um => um.CheckPasswordAsync(It.IsAny<Participant>(), It.IsAny<string>())).ReturnsAsync(false);

        // Act
        var result = await _controller.Connexion(connexionVM);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Home", redirectResult.ControllerName);
        //_tempData.Verify(tempData => tempData.Add(It.Is<string>(s => s == AppConstants.Error),
                                                      //It.Is<string>(s => s.Contains("identifiant ou le mot de passe"))), Times.Once);
    }


    [Fact]
    public async Task Connexion_UserNotFound_Returns_ErrorMessage()
    {
        // Arrange
        var connexionVM = new ConnexionVM { Identifiant = "nonexistentuser", MotDePasse = "password" };

        // Créer une liste simulée d'utilisateurs et la convertir en IQueryable
        var users = new List<Participant>().AsQueryable(); // Aucune correspondance ici

        // Créer un mock de DbSet pour simuler la recherche d'un utilisateur
        var mockUsersDbSet = new Mock<DbSet<Participant>>();
        mockUsersDbSet.As<IQueryable<Participant>>().Setup(m => m.Provider).Returns(users.Provider);
        mockUsersDbSet.As<IQueryable<Participant>>().Setup(m => m.Expression).Returns(users.Expression);
        mockUsersDbSet.As<IQueryable<Participant>>().Setup(m => m.ElementType).Returns(users.ElementType);
        mockUsersDbSet.As<IQueryable<Participant>>().Setup(m => m.GetEnumerator()).Returns(users.GetEnumerator());

        // Moquer _userManager.Users pour retourner le mock de DbSet
        _mockUserManager.Setup(um => um.Users).Returns(mockUsersDbSet.Object);

        // Simuler que FirstOrDefaultAsync retourne null si aucun utilisateur n'est trouvé
        _mockUserManager.Setup(um => um.Users
            .FirstOrDefaultAsync(It.IsAny<Expression<Func<Participant, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Participant)null);

        // Act
        var result = await _controller.Connexion(connexionVM);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Home", redirectResult.ControllerName);

        // Vérifier que TempData contient bien le message d'erreur
        Assert.True(_tempData.ContainsKey(AppConstants.Error)); // Vérifie si la clé d'erreur existe
        Assert.Equal("L'identifiant ou le mot de passe est invalide.", _tempData[AppConstants.Error]); // Vérifie le message
    }



    [Fact]
    public async Task Connexion_ModelStateInvalid_Returns_ErrorMessage()
    {
        // Arrange
        var connexionVM = new ConnexionVM(); // Données invalides
        _controller.ModelState.AddModelError("Identifiant", "Identifiant is required");

        // Act
        var result = await _controller.Connexion(connexionVM);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Home", redirectResult.ControllerName);
    }


    [Fact]
    public async Task Deconnexion_Success_RedirectsToHomeIndex()
    {
        // Act
        var result = await _controller.Deconnexion();

        // Vérifier que SignOutAsync a été appelé sur IAuthenticationService
        _mockAuthService.Verify(auth => auth.SignOutAsync(_mockHttpContext.Object, CookieAuthenticationDefaults.AuthenticationScheme, It.IsAny<AuthenticationProperties>()), Times.Once);

        // Vérifier que TempData contient bien la clé "Success" avec le message attendu
        Assert.Equal("Deconnexion reussie", _tempData[AppConstants.Success]); // Vérifie le message ajouté

        // Vérifier que la redirection se fait bien vers l'action Index du contrôleur Home
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Home", redirectResult.ControllerName);
    }
}