/*--=====================================
=            Aonomy Fixed Navbar        =
======================================--*/


(function ($) {
    "use strict";
    $(window).scroll(function () {
        if ($(this).scrollTop() > 1) {
            $('header').addClass("scroll-header");
            $(".homepage_header .navbar-brand img").css("display", "block");
        }
        else {
            $('header').removeClass("scroll-header");
            $(".homepage_header .navbar-brand img").css("display", "none");
        }
    });
})(jQuery);


if (typeof href === 'undefined') {
    (function ($) {
        "use strict";
        $('.navbar-nav a').on('click', function (event) {
            $('html, body').animate({
                scrollTop: $($.attr(this, 'href')).offset().top - 100
            }, 1500);
            return false;
        });
        $('.animation_link').on('click', function () {
            $('html, body').animate({
                scrollTop: $($.attr(this, 'href')).offset().top - 100
            }, 1500);
            return false;
        });
        
    })(jQuery);
}

/*--=====================================
=      Aonomy Animation on Scroll       =
======================================--*/

(function ($) {
    "use strict";
    $(window).on('load', function () {
        AOS.init({
            offset: 200,
            duration: 500,
            easing: 'ease-in-sine',
            delay: 100,
            disable: 'mobile'
        });
    });
})(jQuery);

const scrollTopBtn = document.getElementById("scrollTopBtn");

// Show button after scrolling 200px
window.onscroll = function () {
    if (document.body.scrollTop > 200 || document.documentElement.scrollTop > 200) {
        scrollTopBtn.style.display = "block";
    } else {
        scrollTopBtn.style.display = "none";
    }
};

// When clicked, scroll smoothly to top
scrollTopBtn.addEventListener("click", function () {
    window.scrollTo({ top: 0, behavior: 'smooth' });
});


function acceptCookies() {
    document.getElementById("cookieBanner").style.display = "none";
    localStorage.setItem("cookiesChoice", "accepted");
    console.log("Cookies accepted ✅");
}

function rejectCookies() {
    document.getElementById("cookieBanner").style.display = "none";
    localStorage.setItem("cookiesChoice", "rejected");
    console.log("Cookies rejected ❌");
}

// Check if user already made a choice
window.onload = function () {
    if (localStorage.getItem("cookiesChoice")) {
        document.getElementById("cookieBanner").style.display = "none";
    }
};