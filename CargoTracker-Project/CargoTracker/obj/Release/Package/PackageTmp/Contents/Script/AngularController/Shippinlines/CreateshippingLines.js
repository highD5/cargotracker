var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {


    $scope.SaveShipping = function (shippingId) {
        debugger;
        $('#btnsave').attr('disabled', true);
        $('#btnsave').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('shippingfrm');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
            var shippingfrm = document.getElementById("shippingfrm");
            var querystring = $(shippingfrm).serialize();

            if (shippingId == 0) {
                debugger;
                querystring += "&ShippingLineId=" + shippingId + "&mode=I";
            }
            else {
                debugger;
                querystring += "&ShippingLineId=" + shippingId + "&mode=U";
            }


            $.ajax({
                url: "/ShippingLines/SaveShippingline",
                data: querystring,
                method: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2) {
                        toastr['success']("Saved successfully.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        setTimeout(function () {
                            window.location.href = "/ShippingLines/ShippingLines_View";
                        }, 2000);
                    }
                    else {
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        toastr['error']("Shippingline already exist in database.");
                    }
                }, error: function (data, status, xhr) {

                    toastr['error']("Internal Server Error, please try again later");
                    $('#btnsave').html('Save');
                    $('#btnsave').attr('disabled', false);

                }
            });

        }
        else {
            $('#btnsave').html('Save');
            $('#btnsave').attr('disabled', false);

        }
    }


});