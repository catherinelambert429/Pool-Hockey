// Sélectionner le box collapse, les éléments de collapse, et les boutons
const moreInfoContent = document.getElementById('moreInfoContent');
const logoutSection = document.getElementById('logoutSection');
const infoButton = document.querySelector('.info-container');

// Fonction pour fermer les collapses
function closeAllCollapses() {
    const collapseElements = document.querySelectorAll('.collapse.show');
    collapseElements.forEach(function (collapseElement) {
        const bootstrapCollapse = new bootstrap.Collapse(collapseElement, { toggle: false });
        bootstrapCollapse.hide();
    });
}

// Ajouter un écouteur d'événement pour fermer le collapse si on clique à l'extérieur
document.addEventListener('click', function (event) {
    // Vérifier si le clic est en dehors de la zone collapse ou du bouton
    if (!moreInfoContent.contains(event.target) && !logoutSection.contains(event.target) && !infoButton.contains(event.target)) {
        closeAllCollapses();
    }
});

// Empêcher la fermeture du collapse quand on clique sur l'un des éléments de collapse (info ou logout)
moreInfoContent.addEventListener('click', function (event) {
    event.stopPropagation();
});
logoutSection.addEventListener('click', function (event) {
    event.stopPropagation();
});