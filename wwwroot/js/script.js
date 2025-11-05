var owl = $('.owl-carousel');
    owl.owlCarousel({
        margin: 10,
        loop: true,
        lazyLoad: true,
        autoplay: true,
        autoplayTimeout: 3000,
        autoplayHoverPause: true,
        items: 1,
    })

$("#sendmessage_form").submit(function(e) {
    e.preventDefault(); //prevent default action 
    $('#loadingModal').show();
    var site_key = $("#site_key").val();
    grecaptcha.ready(function () {
        try {
            grecaptcha.execute(site_key, { action: 'submit' }).then(function (token) {
                if (!token) {
                    $('#loadingModal').hide();
                    alert('reCAPTCHA failed. Please try again.');
                    return;
                }
                $('#recaptcha_token').val(token);
                var post_url = $("#sendmessage_form").attr("action"); //get form action url
                var form_data = $("#sendmessage_form").serialize();
                $.ajax({
                    type: "POST",
                    url: post_url,
                    data: form_data,
                    dataType: "text",
                    success: function (msg) {
                        var rep = JSON.parse(msg);
                        $('#loadingModal').hide();
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            });
                            $('#sendmessage_form')[0].reset();
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });

            }).catch(function (error) {
                $('#loadingModal').hide();
                console.error('reCAPTCHA execution error (caught in .catch):', error);
                alert('Error during reCAPTCHA. Please reload the page.');
            });
        } catch (err) {
            $('#loadingModal').hide();
            console.error('reCAPTCHA execution exception:', err);
            alert('Unexpected error during reCAPTCHA. Please try again.');
        }
    });

   
})
$("#subscribe_form").submit(function (e) {
    e.preventDefault(); //prevent default action 
    $('#loadingModal').show();
    var site_key = $("#site_key").val();
    console.log(site_key);
    grecaptcha.ready(function () {
        try {
            grecaptcha.execute(site_key, { action: 'submit' }).then(function (token) {
                if (!token) {
                    $('#loadingModal').hide();
                    alert('reCAPTCHA failed. Please try again.');
                    return;
                }
                $('#recaptcha_token').val(token);
                var post_url = $("#subscribe_form").attr("action"); //get form action url
                var form_data = $("#subscribe_form").serialize();
                $.ajax({
                    type: "POST",
                    url: post_url,
                    data: form_data,
                    dataType: "text",
                    success: function (msg) {
                        var rep = JSON.parse(msg);
                        $('#loadingModal').hide();
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                        $('#subscribe_form')[0].reset();
                    }
                });

            }).catch(function (error) {
                $('#loadingModal').hide();
                console.error('reCAPTCHA execution error (caught in .catch):', error);
                alert('Error during reCAPTCHA. Please reload the page.');
            });
        } catch (err) {
            $('#loadingModal').hide();
            console.error('reCAPTCHA execution exception:', err);
            alert('Unexpected error during reCAPTCHA. Please try again.');
        }
    });

    
})
$("body").on("click", "#btnUpload", function () {
    var allowedFiles = [".doc", ".docx", ".pdf"];
    var fileUpload = $("#customFile");
    var regex = new RegExp("([a-zA-Z0-9\s_\\.\-:])+(" + allowedFiles.join('|') + ")$");
    if (!regex.test(fileUpload.val().toLowerCase())) {
         swal({
            title: "Fail!",
             text: "You can only upload PDF or Word Documents",
            icon: "error",
        });
        return false;
    }
   
    return true;
});
$("#touch_form").submit(function (e) {
    e.preventDefault(); //prevent default action
    $('#loadingModal').show(); 
    var site_key = $("#site_key").val();
    grecaptcha.ready(function () {
        try {
            grecaptcha.execute(site_key, { action: 'submit' }).then(function (token) {
                if (!token) {
                    $('#loadingModal').hide();
                    alert('reCAPTCHA failed. Please try again.');
                    return;
                }
                $('#recaptcha_token').val(token);
                var post_url = $("#touch_form").attr("action");
                var form_data = $("#touch_form").serialize();
                $.ajax({
                    type: "POST",
                    url: post_url,
                    data: form_data,
                    dataType: "text",
                    success: function (msg) {
                        console.log(msg);
                        var rep = JSON.parse(msg);
                        $('#loadingModal').hide();
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            });
                            
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                        $('#touch_form')[0].reset();
                    }
                });

            }).catch(function (error) {
                $('#loadingModal').hide();
                console.error('reCAPTCHA execution error (caught in .catch):', error);
                alert('Error during reCAPTCHA. Please reload the page.');
            });
        } catch (err) {
            $('#loadingModal').hide();
            console.error('reCAPTCHA execution exception:', err);
            alert('Unexpected error during reCAPTCHA. Please try again.');
        }
    });
})
$("#annual_form").submit(function (e) {
    e.preventDefault(); //prevent default action 
    $('#loadingModal').show();
    var site_key = $("#site_key").val();
    grecaptcha.ready(function () {
        try {
            grecaptcha.execute(site_key, { action: 'submit' }).then(function (token) {
                if (!token) {
                    $('#loadingModal').hide();
                    alert('reCAPTCHA failed. Please try again.');
                    return;
                }
                $('#recaptcha_token').val(token);
                var post_url = $("#annual_form").attr("action"); //get form action url
                var form_data = $("#annual_form").serialize();
                $.ajax({
                    type: "POST",
                    url: post_url,
                    data: form_data,
                    dataType: "text",
                    success: function (msg) {
                        var rep = JSON.parse(msg);
                        $('#loadingModal').hide();
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                        $('#annual_form')[0].reset();
                    }
                });

            }).catch(function (error) {
                $('#loadingModal').hide();
                console.error('reCAPTCHA execution error (caught in .catch):', error);
                alert('Error during reCAPTCHA. Please reload the page.');
            });
        } catch (err) {
            $('#loadingModal').hide();
            console.error('reCAPTCHA execution exception:', err);
            alert('Unexpected error during reCAPTCHA. Please try again.');
        }
    });
    
})
$("#consulting_form").submit(function (e) {
    e.preventDefault(); //prevent default action 
    var site_key = $("#site_key").val();
    $('#loadingModal').show();
    grecaptcha.ready(function () {
        try {
            grecaptcha.execute(site_key, { action: 'submit' }).then(function (token) {
                if (!token) {
                    $('#loadingModal').hide();
                    alert('reCAPTCHA failed. Please try again.');
                    return;
                }
                $('#recaptcha_token').val(token);
                var post_url = $("#consulting_form").attr("action"); //get form action url
                var form_data = $("#consulting_form").serialize();
                $.ajax({
                    type: "POST",
                    url: post_url,
                    data: form_data,
                    dataType: "text",
                    success: function (msg) {
                        var rep = JSON.parse(msg);
                        $('#loadingModal').hide();
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                        $('#consulting_form')[0].reset();
                    }
                });

            }).catch(function (error) {
                $('#loadingModal').hide();
                console.error('reCAPTCHA execution error (caught in .catch):', error);
                alert('Error during reCAPTCHA. Please reload the page.');
            });
        } catch (err) {
            $('#loadingModal').hide();
            console.error('reCAPTCHA execution exception:', err);
            alert('Unexpected error during reCAPTCHA. Please try again.');
        }
    });
    
})