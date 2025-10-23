var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {
    $scope.SaveUnLocation = function (UNL_Id) {
        debugger;
        $('#btnsave').attr('disabled', true);
        $('#btnsave').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('UNLfrm');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
            var UNLfrm = document.getElementById("UNLfrm");
            var querystring = $(UNLfrm).serialize();

            if (UNL_Id == 0) {
                debugger;
                querystring += "&UNL_Id=" + UNL_Id + "&mode=I";
            }
            else {
                debugger;
                querystring += "&UNL_Id=" + UNL_Id + "&mode=U";
            }


            $.ajax({
                url: "/UnloadingLocation/SaveUNLocation",
                data: querystring,
                method: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2) {
                        toastr['success']("Saved successfully.");

                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        setTimeout(function () {
                            window.location.href = "/UnloadingLocation/UnloadingLocation_View";
                        }, 2000);
                    }
                    else {

                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        toastr['error']("Location already exist in database.");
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