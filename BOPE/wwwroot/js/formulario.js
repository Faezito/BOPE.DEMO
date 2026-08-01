async function deletarFormAsync(url, btnSelector) {
    const form = $(btnSelector).closest('form');

    const confirmacao = await Swal.fire({
        icon: 'warning',
        title: 'Confirmar exclusão?',
        text: 'Esta ação não pode ser desfeita.',
        showCancelButton: true,
        confirmButtonText: 'Sim, excluir',
        cancelButtonText: 'Cancelar'
    });

    if (!confirmacao.isConfirmed) {
        return { success: false, cancelado: true };
    }

    const $btn = $(btnSelector);

    try {
        $btn.prop('disabled', true);

        const response = await $.ajax({
            url: url,
            type: 'POST',
            data: $(form).serialize(),
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });

        if (!response?.success) {
            await Swal.fire({
                icon: 'error',
                title: response?.title ?? 'Erro',
                html: response?.detail ?? 'Erro ao excluir.'
            });
            return response;
        }

        await Swal.fire({
            icon: 'success',
            title: response?.title ?? 'Excluído',
            html: response?.detail ?? 'Registro excluído com sucesso!'
        });

        return response;

    } catch (xhr) {
        const json = xhr.responseJSON;
        await Swal.fire({
            icon: 'error',
            title: json?.title ?? 'Erro',
            html: json?.detail ?? 'Erro inesperado ao excluir.'
        });
        return { success: false };

    } finally {
        $btn.prop('disabled', false);
    }
}

async function submitFormAsync(url, btnSelector) {
    const $form = $(btnSelector).closest('form');
    const $btn = $(btnSelector);
    const form = $form.get(0);

    if (!form) {
        console.error(`Formulário não encontrado.`);
        return { success: false };
    }

    const formData = new FormData(form);

    try {
        $btn.prop('disabled', true);

        const response = await $.ajax({
            url: url,
            type: 'POST',
            data: formData,
            processData: false,
            contentType: false,
            headers: { 'X-Requested-With': 'XMLHttpRequest' }
        });

        if (!response?.success) {
            await Swal.fire({
                icon: 'error',
                title: response?.title ?? 'Erro',
                html: response?.detail ?? 'Erro ao processar a solicitação.'
            });
            return response;
        }

        await Swal.fire({
            icon: 'success',
            title: response?.title ?? 'Sucesso',
            html: response?.detail ?? 'Solicitação concluída com sucesso!'
        });

        return response;

    } catch (xhr) {
        const json = xhr.responseJSON;
        await Swal.fire({
            icon: 'error',
            title: json?.title ?? 'Erro',
            html: json?.detail ?? 'Erro inesperado ao processar a requisição.'
        });
        return { success: false };

    } finally {
        $btn.prop('disabled', false);
    }
}

