document.querySelectorAll('.btn-delete').forEach(button => {
	button.addEventListener('click', function () {
		const shoppyCartId = this.getAttribute('data-id');
		const productName = this.getAttribute('data-name');
		console.log("Product: " + productName);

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
				console.log(JSON.stringify(shoppyCartId));
				const url = `?handler=Delete&shoppyCartId=${shoppyCartId}`;
				fetch(url, {
					method: "POST",
					headers: {
						"Content-Type": "application/json",
						"RequestVerificationToken": document.querySelector('input[name="__RequestVerificationToken"]').value
					},
				})
					.then(response => response.json())
					.then(data => {
						if (data.success) {
							Swal.fire(
								"Eliminado",
								`El producto "${productName}" ha sido eliminada.`,
								"success"
							).then(() => {
								window.location.reload();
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
});