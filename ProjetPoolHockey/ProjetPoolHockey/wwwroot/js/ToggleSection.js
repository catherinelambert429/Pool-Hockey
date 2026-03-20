function toggleSection(section) {
    const columns = document.querySelectorAll(`#tableClassement th.${section}, #tableClassement td.${section}`);
    columns.forEach(col => {
        col.classList.toggle('hidden');
    });
}