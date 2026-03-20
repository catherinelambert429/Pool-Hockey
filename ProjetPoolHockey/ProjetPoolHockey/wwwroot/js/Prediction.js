$(document).ready(function () {
    // Appeler updateDisabledOptions au chargement pour synchroniser l'état des options
    updateDisabledOptions();

    // Chaque fois qu'une valeur est modifiée dans un select d'attribution, mettre à jour
    $('select.value-select').on('change', function () {
        updateDisabledOptions();
    });

    // Bouton d'auto-remplissage
    $('#autofill-btn').click(function (e) {
        e.preventDefault();

        // Auto-remplissage pour le choix de l'équipe gagnante
        $('select[id^="prediction-"]').each(function (index) {
            let firstTeamOption = $(this).find('option:not([value=""])').first();
            if (firstTeamOption.length) {
                $(this).val(firstTeamOption.val());
            }
        });

        // Auto-remplissage pour l'attribution des cases : ici, on peut attribuer une valeur séquentielle
        $('select.value-select').each(function (index) {
            $(this).val(index + 1);
        });

        // Mise à jour de l'historique (logos, etc.)
        actualizarHistorial();

        // Mise à jour des options désactivées après auto-remplissage
        updateDisabledOptions();
    });

    // fonction pour actualiser l'historique des logos 
    function actualizarHistorial() {
        $('.logo-container').html('');
        $('select[id^="prediction-"]').each(function () {
            var equipoSelect = $(this);
            var casillaSelect = equipoSelect.closest('.match-card').find('select.value-select');
            var equipoSeleccionado = equipoSelect.val();
            var casillaSeleccionada = casillaSelect.val();
            if (equipoSeleccionado && casillaSeleccionada) {
                var equipoTexto = equipoSelect.find('option:selected').text();
                var logoUrl = equipoSelect.find('option:selected').data('logo');
                if (logoUrl) {
                    $('#logo-casilla-' + casillaSeleccionada).html('<img src="' + logoUrl + '" alt="' + equipoTexto + '">');
                }
            }
        });
    }
    function updateDisabledOptions() {
        // Tableau pour stocker les valeurs choisies
        let selectedCases = [];

        // Parcourir chaque select et récupérer la valeur choisie (si non vide)
        $('select.value-select').each(function () {
            const val = $(this).val();
            if (val !== "") {
                selectedCases.push(val);
            }
        });

        // Pour chaque select, parcourir ses options
        $('select.value-select').each(function () {
            const currentSelect = $(this);
            const currentValue = currentSelect.val();

            currentSelect.find('option').each(function () {
                const optionValue = $(this).val();
                // On ignore l'option vide (placeholder)
                if (optionValue === "") return;

                // Si l'option est sélectionnée dans un autre select, on la désactive
                if (optionValue !== currentValue && selectedCases.includes(optionValue)) {
                    $(this).prop('disabled', true);
                } else {
                    $(this).prop('disabled', false);
                }
            });
        });
    }

    // Mettez aussi à jour l'historique lors des changements manuels
    $('select.value-select, select[id^="prediction-"]').on('change', function () {
        actualizarHistorial();
    });

    // Appel initial pour mettre à jour l'historique dès le chargement de la page
    actualizarHistorial();
});
