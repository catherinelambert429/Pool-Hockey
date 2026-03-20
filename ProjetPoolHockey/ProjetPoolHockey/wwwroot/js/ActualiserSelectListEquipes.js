function filterSelects() {
    // Récupérer tous les select elements
    var selects = document.querySelectorAll('select');
    var selectedValues = [];

    // Récupérer les valeurs sélectionnées dans chaque select
    selects.forEach(function (select) {
        var selectedValue = select.value;
        if (selectedValue) {
            selectedValues.push(selectedValue);
        }
    });

    // Masquer les options dans chaque select qui ont déjà été sélectionnées
    selects.forEach(function (select) {
        var options = select.options;
        for (var i = 0; i < options.length; i++) {
            var option = options[i];
            if (selectedValues.includes(option.value) && option.value !== "") {
                option.style.display = "none";  // Masquer l'option si elle est déjà sélectionnée ailleurs
            } else {
                option.style.display = "block";  // Afficher l'option si elle n'est pas sélectionnée
            }
        }
    });
}