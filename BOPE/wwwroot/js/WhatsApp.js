function enviarMensagemWhatsapp(mensagem, telefone) {
    let numero = "55" + telefone;
    var url = "https://wa.me/" + numero + "?text=" + encodeURIComponent(mensagem);
    window.open(url, '_blank');
}