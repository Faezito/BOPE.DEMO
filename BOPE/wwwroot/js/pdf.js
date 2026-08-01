/**
 * Dependência: jsPDF + jsPDF-AutoTable
 * Inclua no HTML antes de usar:
 *   <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/2.5.1/jspdf.umd.min.js"></script>
 *   <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf-autotable/3.8.2/jspdf.plugin.autotable.min.js"></script>
 */

var tableToPDF = (function () {

    return function (table, name) {
        try {
            const { jsPDF } = window.jspdf;
            const doc = new jsPDF({ orientation: 'landscape', unit: 'pt', format: 'a4' });

            // Título do documento
            const title = name || 'Relatorio';
            doc.setFontSize(13);
            doc.setFont('helvetica', 'bold');
            doc.text(title, 40, 36);

            // Data de geração
            const now = new Date();
            const dataFormatada = now.toLocaleDateString('pt-BR') + ' ' + now.toLocaleTimeString('pt-BR');
            doc.setFontSize(8);
            doc.setFont('helvetica', 'normal');
            doc.text('Gerado em: ' + dataFormatada, 40, 50);

            // Extrai cabeçalhos
            const headers = [];
            const headerCells = table.querySelectorAll('thead tr th');
            headerCells.forEach(th => {
                headers.push(th.innerText.trim());
            });

            // Extrai linhas do corpo
            const rows = [];
            table.querySelectorAll('tbody tr').forEach(tr => {
                const row = [];
                tr.querySelectorAll('td').forEach(td => {
                    // Remove elementos com [data-nopdf] (equivalente ao data-noexcel)
                    const clone = td.cloneNode(true);
                    clone.querySelectorAll('[data-nopdf]').forEach(el => el.remove());
                    row.push(clone.innerText.trim());
                });
                if (row.length > 0) rows.push(row);
            });

            // Gera a tabela no PDF
            doc.autoTable({
                head: headers.length > 0 ? [headers] : [],
                body: rows,
                startY: 62,
                styles: {
                    fontSize: 8,
                    cellPadding: 4,
                    overflow: 'linebreak',
                    font: 'helvetica',
                },
                headStyles: {
                    fillColor: [41, 128, 185],
                    textColor: 255,
                    fontStyle: 'bold',
                    halign: 'center',
                },
                alternateRowStyles: {
                    fillColor: [240, 245, 255],
                },
                bodyStyles: {
                    textColor: [33, 33, 33],
                },
                margin: { left: 40, right: 40 },
                tableWidth: 'auto',
            });

            // Rodapé com número de página
            const pageCount = doc.internal.getNumberOfPages();
            for (let i = 1; i <= pageCount; i++) {
                doc.setPage(i);
                doc.setFontSize(7);
                doc.setTextColor(150);
                doc.text(
                    'Página ' + i + ' de ' + pageCount,
                    doc.internal.pageSize.getWidth() - 80,
                    doc.internal.pageSize.getHeight() - 20
                );
            }

            // Faz o download
            doc.save(title + '.pdf');

            Swal.fire({
                position: "top-end",
                title: 'Relatório gerado!',
                icon: 'success',
                html: `O arquivo <strong>${title}.pdf</strong> foi baixado com sucesso.`,
                confirmButtonText: 'OK',
                timer: 1500
            });

        } catch (e) {
            console.log('Erro ao exportar para PDF: ' + e);
        }
    };

})();


/**
 * Uso:
 *
 *   $('body').on('click', '#btnPDF', function () {
 *       fn_gera_pdf('lista', 'nova-pagina');
 *   });
 *
 *   OU
 *
 *   $('body').on('click', '#btnPDF', function () {
 *       fn_gera_pdf('tbl', '');
 *   });
 */
function fn_gera_pdf(tabelaID, pagina, titulo = 'Relatório') {
    const rows = $(`#${tabelaID} tbody tr`).length;

    if (rows === 0) {
        Swal.fire({
            title: '<strong>Ops!</strong>',
            icon: 'info',
            html: 'Não há dados para gerar o PDF.',
            showCloseButton: false,
            showCancelButton: false,
            focusConfirm: false,
            confirmButtonText: 'Fechar',
            confirmButtonAriaLabel: 'Fechar'
        });
        return false;
    }

    const tableOri = document.getElementById(tabelaID);

    if (!pagina || pagina === '') {
        tableToPDF(tableOri, titulo);

    } else if (pagina === titulo) {
        const tableClo = tableOri.cloneNode(true);

        // Mesmo tratamento do fn_gera_excel: zera células não numéricas a partir da 2ª coluna/linha
        tableClo.querySelectorAll('tr:nth-child(n+2) td:nth-child(n+2)').forEach((a) => {
            a.querySelector('[data-nopdf]')?.remove();

            const textA = a.closest('td').querySelector('a')?.innerText;
            const textT = a.closest('td')?.innerText;

            if (textA !== undefined && isNaN(parseInt(textA))) {
                a.closest('td').querySelector('a').innerText = 0;
            }
            if (textT !== undefined && isNaN(parseInt(textT))) {
                a.closest('td').innerText = 0;
            }
        });

        tableToPDF(tableClo, titulo);
    }
}