// ---------Responsive-navbar-active-animation-----------
$(document).ready(function () {
    setTimeout(test, 100);

    // Recalcula selector ao clicar nos itens do menu
    $("#navbarSupportedContent").on("click", "li", function () {
        $('#navbarSupportedContent ul li').removeClass("active");
        $(this).addClass('active');

        // animação suave do hori-selector
        var activeItem = $(this);
        var height = activeItem.innerHeight();
        var width = activeItem.innerWidth();
        var position = activeItem.position();

        $(".hori-selector").stop().animate({
            top: position.top + "px",
            left: position.left + "px",
            height: height + "px",
            width: width + "px"
        }, 300); // duração da animação
    });

    // Recalcula selector ao redimensionar a tela
    $(window).on('resize', function () {
        setTimeout(test, 500);
    });

    // Recalcula selector ao abrir/fechar menu mobile
    $(".navbar-toggler").click(function () {
        $(".navbar-collapse").slideToggle(300, function () {
            test(); // reposiciona o selector
        });
    });
});

// Função test() que pega o .active atual
function test() {
    var tabs = $('#navbarSupportedContent');
    var activeItem = tabs.find('.active');

    if (activeItem.length == 0) return;

    var height = activeItem.innerHeight();
    var width = activeItem.innerWidth();
    var position = activeItem.position();

    $(".hori-selector").stop().animate({
        top: position.top + "px",
        left: position.left + "px",
        height: height + "px",
        width: width + "px"
    }, 300);
}
