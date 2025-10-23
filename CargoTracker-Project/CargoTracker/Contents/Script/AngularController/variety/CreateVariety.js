var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {


    $scope.SaveVarity = function (varietyId) {
        debugger;
        $('#btnsave').attr('disabled', true);
        $('#btnsave').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('varityfrm');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
            var varietyfrm = document.getElementById("varityfrm");
            var querystring = $(varietyfrm).serialize();

            if (varietyId == 0) {
                debugger;
                querystring += "&varietyId=" + varietyId + "&mode=I";
            }
            else {
                debugger;
                querystring += "&varietyId=" + varietyId + "&mode=U";
            }

           
            $.ajax({
                url: "/Varieties/SaveVarity",
                data: querystring,
                method: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2) {
                        toastr['success']("Saved successfully.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        setTimeout(function () {
                            window.location.href = "/Varieties/Varieties_View";
                        }, 2000);
                    }
                    else {
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        toastr['error']("Variety already exist in database.");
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