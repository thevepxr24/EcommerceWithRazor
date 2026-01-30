$(document).ready(function () {
    $("#categoriesTable").DataTable({
        language: {
            URL: '//cdn.datatables.net/plug-ins/1.13.4/i18n/es-ES.json'
        },
        pageLength: 10,
        ordering: true,
        searching: true
    })
}
)