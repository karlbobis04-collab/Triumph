

var table= $("#datatable").DataTable();
$("#langform").submit(function (e) {
    event.preventDefault(); //prevent default action 
    var post_url = $(this).attr("action"); //get form action url
    var form_data = $(this).serialize();
    $.ajax({
        type: "POST",
        url: post_url,
        data: form_data,
        dataType: "text",
        success: function (msg) {
            $("#myModal").modal("hide");
            var rep = JSON.parse(msg);
            if (rep.status == 1) {
                swal({
                    title: "Success!",
                    text: rep.message,
                    icon: "success",
                }).then((result) => {
                    location.reload();
                });
            } else {
                swal({
                    title: "Fail!",
                    text: rep.message,
                    icon: "error",
                });
            }
        }
    });
})
$("#changepass_form").submit(function (e) {
    event.preventDefault(); //prevent default action 
    var post_url = $(this).attr("action"); //get form action url
    var form_data = $(this).serialize();
    $.ajax({
        type: "POST",
        url: post_url,
        data: form_data,
        dataType: "text",
        success: function (msg) {
            var rep = JSON.parse(msg);
            if (rep.status == 1) {
                swal({
                    title: "Success!",
                    text: rep.message,
                    icon: "success",
                }).then((result) => {
                    $('#changepass_form')[0].reset();
                });
            } else {
                swal({
                    title: "Fail!",
                    text: rep.message,
                    icon: "error",
                });
            }
        }
    });
})
function editItem(Id) {
    $.ajax({
        type: "POST",
        url: '/admin/dashboard/get',
        data: {Id, Id},
        success: function (data) {
            $("#langform #id").val(data.data.id);
            $("#langform #langid").val(data.data.langId);
            $("#langform #langtext").val(data.data.langText);
            $("#myModal").modal("show");           
        }
    });
}
function deleteItem(Id) {
        swal({
            title: "Are you sure?",
            text: "Do you want to remove this record?",
            icon: "warning",
            buttons: true,
            dangerMode: true,
            buttons: ["Cancle", "Yes"],
        })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                     type: "POST",
                    url: '/admin/dashboard/delete',
                     data: { Id, Id },
                     success: function (rep) {
                         if (rep.status == 1) {
                             swal({
                                 title: "Success!",
                                 text: rep.message,
                                 icon: "success",
                             }).then((result) => {
                                 location.reload();
                             });
                         } else {
                             swal({
                                 title: "Fail!",
                                 text: rep.message,
                                 icon: "error",
                             });
                         }
                     }
                 });
            }
        });
    
}

var social_table = $("#social_table").DataTable();
$("#socialform").submit(function (e) {
    event.preventDefault(); //prevent default action 
    var post_url = $(this).attr("action"); //get form action url
    var form_data = $(this).serialize();
    $.ajax({
        type: "POST",
        url: post_url,
        data: form_data,
        dataType: "text",
        success: function (msg) {
            $("#socialModal").modal("hide");
            var rep = JSON.parse(msg);
            if (rep.status == 1) {
                swal({
                    title: "Success!",
                    text: rep.message,
                    icon: "success",
                }).then((result) => {
                    location.reload();
                });
            } else {
                swal({
                    title: "Fail!",
                    text: rep.message,
                    icon: "error",
                });
            }
        }
    });
})
function editSocial(Id) {
    $.ajax({
        type: "POST",
        url: '/admin/social/get',
        data: { Id, Id },
        success: function (data) {
            $("#socialform #id").val(data.data.id);
            $("#socialform #socialid").val(data.data.socialId);
            $("#socialform #socialurl").val(data.data.socialUrl);
            $("#socialModal").modal("show");
        }
    });
}
function deleteSocial(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancle", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/social/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
$("#newform").submit(function (e) {
    event.preventDefault(); //prevent default action 
    var post_url = $(this).attr("action"); //get form action url
    var form_data = $(this).serialize();
    $.ajax({
        type: "POST",
        url: post_url,
        data: form_data,
        dataType: "text",
        success: function (msg) {
            $("#newModal").modal("hide");
            var rep = JSON.parse(msg);
            if (rep.status == 1) {
                swal({
                    title: "Success!",
                    text: rep.message,
                    icon: "success",
                }).then((result) => {
                    location.reload();
                });
            } else {
                swal({
                    title: "Fail!",
                    text: rep.message,
                    icon: "error",
                });
            }
        }
    });
})
function editNew(Id) {
    $.ajax({
        type: "POST",
        url: '/admin/newes/get',
        data: { Id, Id },
        success: function (data) {
            console.log(data);
            $("#newform #id").val(data.data.id);
            $("#newform #title").val(data.data.title);
            $("#newform #text").val(data.data.text);
            $("#newform #publish_date").val(data.data.publishDate);
            $("#newform #hyperlink").val(data.data.hyperlink);
            $("#newform #imageurl").val(data.data.imageUrl);
            $("#newModal").modal("show");
        }
    });
}
function deleteNew(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancle", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/newes/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}
$("#sliderform").submit(function (e) {
    event.preventDefault(); //prevent default action 
    var post_url = $(this).attr("action"); //get form action url
    var form_data = $(this).serialize();
    $.ajax({
        type: "POST",
        url: post_url,
        data: form_data,
        dataType: "text",
        success: function (msg) {
            $("#sliderform").modal("hide");
            var rep = JSON.parse(msg);
            if (rep.status == 1) {
                swal({
                    title: "Success!",
                    text: rep.message,
                    icon: "success",
                }).then((result) => {
                    location.reload();
                });
            } else {
                swal({
                    title: "Fail!",
                    text: rep.message,
                    icon: "error",
                });
            }
        }
    });
})
function editSlider(Id) {
    $.ajax({
        type: "POST",
        url: '/admin/slider/get',
        data: { Id, Id },
        success: function (data) {
            console.log(data);
            $("#sliderform #id").val(data.data.id);
            $("#sliderform #title").val(data.data.title);
            $("#sliderform #text").val(data.data.text);
            $("#sliderform #imageurl").val(data.data.imageUrl);
            $("#sliderModal").modal("show");
        }
    });
}
function deleteSlider(Id) {
    swal({
        title: "Are you sure?",
        text: "Do you want to remove this record?",
        icon: "warning",
        buttons: true,
        dangerMode: true,
        buttons: ["Cancle", "Yes"],
    })
        .then((willDelete) => {
            if (willDelete) {
                $.ajax({
                    type: "POST",
                    url: '/admin/slider/delete',
                    data: { Id, Id },
                    success: function (rep) {
                        if (rep.status == 1) {
                            swal({
                                title: "Success!",
                                text: rep.message,
                                icon: "success",
                            }).then((result) => {
                                location.reload();
                            });
                        } else {
                            swal({
                                title: "Fail!",
                                text: rep.message,
                                icon: "error",
                            });
                        }
                    }
                });
            }
        });

}