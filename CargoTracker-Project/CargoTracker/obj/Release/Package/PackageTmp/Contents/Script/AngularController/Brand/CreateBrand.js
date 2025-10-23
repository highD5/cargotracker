var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {

    $scope.SaveBrand = function (brandId) {
        debugger;
        $('#btnsave').attr('disabled', true);
        $('#btnsave').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('brandform');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
            var brandform = document.getElementById("brandform");
            var querystring = $(brandform).serialize();

            if (brandId == 0) {
                debugger;
                querystring += "&brandId=" + brandId + "&mode=I";
            }
            else {
                debugger;
                querystring += "&brandId=" + brandId + "&mode=U";
            }

            $.ajax({
                url: "/Brands/SaveBrand",
                data: querystring,
                method: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2) {
                        toastr['success']("Saved successfully.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        setTimeout(function () {
                            window.location.href = "/Brands/Brands_View";
                        }, 2000);
                    }
                    else {
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        toastr['error']("Brand already exist in database.");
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