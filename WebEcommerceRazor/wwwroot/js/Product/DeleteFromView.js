document.querySelector('.btn-delete').addEventListener('click', function () {
    const productId = this.getAttribute('data-id');
    const productName = this.getAttribute('data-name');

    Swal.fire({
        title: `¿Estás seguro de eliminar el producto "${productName}"?`,
        text: "Esta acción no se puede deshacer.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#d33",
        cancelButtonColor: "#3085d6",
        confirmButtonText: "Sí, eliminar",
        cancelButtonText: "Cancelar"
    }).then((result) => {
        if (result.isConfirmed) {
            console.log(JSON.stringify(productId));
            fetch("?handler=Delete", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json",
                    "RequestVerificationToken": document.querySelector('input[name="__RequestVerificationToken"]').value
                },
                body: JSON.stringify(productId)

            })
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        Swal.fire(
                            "Eliminado",
                            `El producto "${productName}" ha sido eliminada.`,
                            "success"
                        ).then(() => {
                            if (data.url) {
                                window.location.href = data.url;
                            }
                        });
                    } else {
                        Swal.fire(
                            "Error",
                            data.message || "Ocurrió un problema al eliminar el producto.",
                            "error"
                        );
                    }
                });
        }
    });
});