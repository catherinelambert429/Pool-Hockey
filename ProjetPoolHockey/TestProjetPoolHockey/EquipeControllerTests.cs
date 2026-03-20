using Moq;
using Microsoft.AspNetCore.Mvc;
using ProjetPoolHockey.Controllers;
using ProjetPoolHockey.Services.IServices;
using ProjetPoolHockey.ViewModels;
using ProjetPoolHockey.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using ProjetPoolHockey.Utility;
using Microsoft.AspNetCore.Http;

public class EquipeControllerTests
{
    private readonly Mock<IEquipeService> _mockServiceEquipe;
    private readonly Mock<IRondeService> _mockRondeService;
    private readonly Mock<HttpClient> _mockHttpClient;
    private TempDataDictionary _tempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>()); // Utiliser un vrai TempDataDictionary pour tester
    private readonly EquipeController _controller;

    public EquipeControllerTests()
    {
        _mockServiceEquipe = new Mock<IEquipeService>();
        _mockRondeService = new Mock<IRondeService>();
        _mockHttpClient = new Mock<HttpClient>();
        _controller = new EquipeController(_mockServiceEquipe.Object, _mockHttpClient.Object, null, _mockRondeService.Object)
        {
            // Utilisation d'une véritable instance de TempDataDictionary
            TempData = _tempData
        };
    }


    [Fact]
    public async Task SchemaSeries_ReturnsView_WhenSeriesVMIsNotNull()
    {
        // Arrange
        var mockSeriesVM = new SeriesVM(); // Créez un objet SeriesVM valide

        // Moquer le service pour retourner un SeriesVM valide
        _mockServiceEquipe.Setup(service => service.GetSeriesAsync()).ReturnsAsync(mockSeriesVM);

        // Act
        var result = await _controller.SchemaSeries();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result); // Vérifie que la méthode retourne une vue
        Assert.Equal(mockSeriesVM, viewResult.Model); // Vérifie que le modèle retourné est bien le SeriesVM
    }


    [Fact]
    public async Task SchemaSeries_RedirectsToIndex_WhenSeriesVMIsNull()
    {
        // Arrange
        // Moquer le service pour retourner null
        _mockServiceEquipe.Setup(service => service.GetSeriesAsync()).ReturnsAsync((SeriesVM)null);

        // Act
        var result = await _controller.SchemaSeries();

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result); // Vérifie que la méthode retourne une redirection
        Assert.Equal("Index", redirectResult.ActionName); // Vérifie que la redirection est vers l'action "Index"
        Assert.Equal("Home", redirectResult.ControllerName); // Vérifie que la redirection est vers le contrôleur "Home"

        // Vérifie que TempData contient un message d'erreur
        Assert.True(_tempData.ContainsKey(AppConstants.Error)); // Vérifie que la clé d'erreur existe
        Assert.Equal("Erreur de connexion à la BD. Réesayer plus tard.", _tempData[AppConstants.Error]); // Vérifie le message d'erreur
    }



    [Fact]
    public async Task ChoixAffrontement_ReturnsViewResult_WhenSeriesAlreadyChosen()
    {
        // Arrange
        var mockRonde = new Ronde { Numero = 1 }; // Ronde en cours
        _mockRondeService.Setup(service => service.GetRondeEnCours()).ReturnsAsync(mockRonde);

        // Simule les résultats des services GetEquipesOuest_SelectList et GetEquipesEst_SelectList
        var equipesOuest = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Equipe Ouest 1" },
        new SelectListItem { Value = "2", Text = "Equipe Ouest 2" }
    };
        var equipesEst = new List<SelectListItem>
    {
        new SelectListItem { Value = "3", Text = "Equipe Est 1" },
        new SelectListItem { Value = "4", Text = "Equipe Est 2" }
    };

        _mockServiceEquipe.Setup(service => service.GetEquipes("Ouest")).ReturnsAsync(new SelectList(equipesOuest, "Value", "Text"));
        _mockServiceEquipe.Setup(service => service.GetEquipes("Est")).ReturnsAsync(new SelectList(equipesEst, "Value", "Text"));

        // Simule la vérification des séries déjà choisies
        _mockServiceEquipe.Setup(service => service.VerifierSeriesDejaChoisies()).ReturnsAsync(true);

        // Simule le résultat de GetEquipesChoisies
        var mockChoixAffrontement = new ChoixAffrontementsVM
        {
            AssOuest_SecCentrale_Serie1_Equipe1_Id = 1,
            AssOuest_SecCentrale_Serie1_Equipe2_Id = 2,
            AssOuest_SecPacifique_Serie1_Equipe1_Id = 3,
            AssOuest_SecPacifique_Serie1_Equipe2_Id = 4,
        };
        _mockServiceEquipe.Setup(service => service.GetEquipesChoisies()).ReturnsAsync(mockChoixAffrontement);

        // Act
        var result = await _controller.ChoixAffrontement();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var returnValue = Assert.IsType<ChoixAffrontementsVM>(viewResult.Model);
        Assert.Equal(1, returnValue.AssOuest_SecCentrale_Serie1_Equipe1_Id);
        Assert.Equal(2, returnValue.AssOuest_SecCentrale_Serie1_Equipe2_Id);

        // Vérification de ViewBag pour les listes d'équipes
        var equipesOuestResult = Assert.IsAssignableFrom<SelectList>(viewResult.ViewData["ListeEquipesOuest"]);
        var equipesEstResult = Assert.IsAssignableFrom<SelectList>(viewResult.ViewData["ListeEquipesEst"]);

        Assert.Equal(2, equipesOuestResult.Count());
        Assert.Equal(2, equipesEstResult.Count());
    }

    [Fact]
    public async Task ChoixAffrontement_ReturnsViewResult_WithEmptyChoixAffrontementsVM_WhenNoSeriesChosen()
    {
        // Arrange
        var mockRonde = new Ronde { Numero = 1 }; // Ronde en cours
        _mockRondeService.Setup(service => service.GetRondeEnCours()).ReturnsAsync(mockRonde);

        // Simule les résultats des services GetEquipesOuest_SelectList et GetEquipesEst_SelectList
        var equipesOuest = new List<SelectListItem>
    {
        new SelectListItem { Value = "1", Text = "Equipe Ouest 1" },
        new SelectListItem { Value = "2", Text = "Equipe Ouest 2" }
    };
        var equipesEst = new List<SelectListItem>
    {
        new SelectListItem { Value = "3", Text = "Equipe Est 1" },
        new SelectListItem { Value = "4", Text = "Equipe Est 2" }
    };

        _mockServiceEquipe.Setup(service => service.GetEquipes("Ouest")).ReturnsAsync(new SelectList(equipesOuest, "Value", "Text"));
        _mockServiceEquipe.Setup(service => service.GetEquipes("Est")).ReturnsAsync(new SelectList(equipesEst, "Value", "Text"));

        // Simule la vérification des séries déjà choisies
        _mockServiceEquipe.Setup(service => service.VerifierSeriesDejaChoisies()).ReturnsAsync(false);

        // Act
        var result = await _controller.ChoixAffrontement();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var returnValue = Assert.IsType<ChoixAffrontementsVM>(viewResult.Model);
        Assert.NotNull(returnValue); // Vérifie que la VM est bien retournée

        // Vérification de ViewBag pour les listes d'équipes
        var equipesOuestResult = Assert.IsAssignableFrom<SelectList>(viewResult.ViewData["ListeEquipesOuest"]);
        var equipesEstResult = Assert.IsAssignableFrom<SelectList>(viewResult.ViewData["ListeEquipesEst"]);

        Assert.Equal(2, equipesOuestResult.Count());
        Assert.Equal(2, equipesEstResult.Count());
    }

    [Fact]
    public async Task ChoixAffrontement_RedirectsToHomeIndex_WhenExceptionOccurs()
    {
        // Arrange
        _mockServiceEquipe.Setup(service => service.GetEquipes("Ouest")).ThrowsAsync(new Exception("Erreur de connexion à la BD"));

        // Act
        var result = await _controller.ChoixAffrontement();

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Home", redirectResult.ControllerName);
        Assert.Equal("Erreur de connexion à la BD. Réesayer plus tard.", _controller.TempData[AppConstants.Error]);
    }


    [Fact]
    public async Task ChoixAffrontement_RedirectsToRondeIndex_WhenRondeNotInProgress()
    {
        // Arrange
        var mockRonde = (Ronde)null; // Ronde non trouvée, simulons le cas où il n'y a pas de ronde en cours
        _mockRondeService.Setup(service => service.GetRondeEnCours()).ReturnsAsync(mockRonde);

        // Act
        var result = await _controller.ChoixAffrontement();

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Ronde", redirectResult.ControllerName);
        Assert.Equal("La ronde n'est pas en cours!", _controller.TempData[AppConstants.Error]);
    }


    [Fact]
    public async Task ChoixAffrontement_Post_Returns_ViewResult_When_ModelIsInvalid()
    {
        // Arrange : Créer un objet ChoixAffrontementsVM invalide (manque des valeurs, par exemple)
        var choixAffrontementsVM = new ChoixAffrontementsVM();

        // Ajouter une erreur de modèle manuelle pour simuler un échec de validation
        _controller.ModelState.AddModelError("Equipe1_Id", "L'équipe 1 est requise");

        // Simuler des SelectListItem pour l'Ouest et l'Est (List<SelectListItem>)
        var equipesOuest = new List<SelectListItem>
        {
            new SelectListItem { Text = "Equipe Ouest 1", Value = "1" },
            new SelectListItem { Text = "Equipe Ouest 2", Value = "2" }
        };

        var equipesEst = new List<SelectListItem>
        {
            new SelectListItem { Text = "Equipe Est 1", Value = "3" },
            new SelectListItem { Text = "Equipe Est 2", Value = "4" }
        };

        // Créer des instances de SelectList à partir des listes SelectListItem
        var selectListOuest = new SelectList(equipesOuest, "Value", "Text");
        var selectListEst = new SelectList(equipesEst, "Value", "Text");

        // Configurer les méthodes mockées pour retourner ces SelectList
        _mockServiceEquipe.Setup(s => s.GetEquipes("Ouest")).ReturnsAsync(selectListOuest);
        _mockServiceEquipe.Setup(s => s.GetEquipes("Est")).ReturnsAsync(selectListEst);

        // Act : Soumettre le modèle invalide avec une requête POST
        var result = await _controller.ChoixAffrontement(choixAffrontementsVM);

        // Assert : Vérifier que la vue est retournée avec les équipes dans ViewBag
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Equal(selectListOuest, viewResult.ViewData["ListeEquipesOuest"]);
        Assert.Equal(selectListEst, viewResult.ViewData["ListeEquipesEst"]);
    }
}
