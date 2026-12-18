$(function () {
    var hareketsiz = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    $(window).on('scroll', function () {
        $('.ust-menu').toggleClass('kaydi', $(window).scrollTop() > 10);
    });

    var secilenLink = null;
    $('.menu-link').each(function () {
        var adres = $(this).attr('href').toLowerCase();
        if (location.pathname.toLowerCase().indexOf(adres) === 0) {
            if (secilenLink === null || adres.length > secilenLink.attr('href').length) {
                secilenLink = $(this);
            }
        }
    });
    if (secilenLink !== null) secilenLink.addClass('aktif');

    $('main .card, main .karsilama').each(function (sira) {
        $(this).addClass('kayarak-gel').css('animation-delay', Math.min(sira, 12) * 70 + 'ms');
    });

    $('.sayac').each(function () {
        var kutu = $(this);
        var yazi = kutu.text().trim();
        var hedef = parseInt(yazi.replace(/\D/g, ''), 10);
        var ek = yazi.indexOf('₺') >= 0 ? ' ₺' : '';
        if (isNaN(hedef) || hareketsiz) return;

        var adim = 0;
        var toplamAdim = 40;
        kutu.text('0' + ek);
        var zamanlayici = setInterval(function () {
            adim++;
            var deger = Math.round(hedef * adim / toplamAdim);
            kutu.text(deger.toLocaleString('tr-TR') + ek);
            if (adim === toplamAdim) clearInterval(zamanlayici);
        }, 25);
    });
});
