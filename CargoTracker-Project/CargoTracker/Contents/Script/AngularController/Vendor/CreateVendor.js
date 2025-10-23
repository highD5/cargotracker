var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {


    $scope.SaveVendor = function (vendorId) {
        debugger;
        $('#btnsave').attr('disabled', true);
        $('#btnsave').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('vendorform');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
            var vendorform = document.getElementById("vendorform");
            var querystring = $(vendorform).serialize();

            if (vendorId == 0) {
                debugger;
                querystring += "&vendorId=" + vendorId + "&mode=I";
            }
            else {
                debugger;
                querystring += "&vendorId=" + vendorId + "&mode=U";
            }

            $.ajax({
                url: "/Vendor/SaveVendor",
                data: querystring,
                method: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2)
                    {
                        toastr['success']("Saved successfully.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        setTimeout(function () {
                            window.location.href = "/Vendor/Vendor_View";
                        }, 2000);
                    }
                    else if (data.result == "duplicate_email") {
                        toastr['error']("EmailId already exist in database.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                    }
                    else if (data.result == "duplicate_phone") {
                        toastr['error']("Phone number already exist in database.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                    }
                    else
                    {
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        toastr['error']("Something went wrong,Data not saved.");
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