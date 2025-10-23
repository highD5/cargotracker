var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {

    $scope.SaveShipper = function (shipperId) {
        debugger;
        $('#btnsave').attr('disabled', true);
        $('#btnsave').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('shipperfrm');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
            var shipperFrm = document.getElementById("shipperfrm");
            var disabled = $('#shipperfrm').find(':input:disabled').removeAttr('disabled');
            var querystring = $(shipperFrm).serialize();

            if (shipperId == 0) {
                debugger;
                querystring += "&shipperId=" + shipperId + "&mode=I";
            }
            else {
                debugger;
                querystring += "&shipperId=" + shipperId + "&mode=U";
            }


            $.ajax({
                url: "/Shippers/SaveShipper",
                data: querystring,
                method: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2) {
                        toastr['success']("Saved successfully.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        setTimeout(function () {
                            window.location.href = "/Shippers/Shippers_View";
                        }, 2000);
                    }
                    else if (data.result == "duplicate_Mobile")
                    {
                        toastr['error']("Phone number already exist in database.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                    }
                    else if (data.result == "duplicate_Email") {
                        toastr['error']("EmailId already exist in database.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                    }
                    else if (data.result == "duplicate_Code") {
                        toastr['error']("Shippercode already exist in database.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                    }
                    else if (data.result == "duplicate_Username") {
                        toastr['error']("UserName already exist in database.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                    }
                    else {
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



    //called after ng-repeat completed with its last element
    $scope.finished = function (className) {
        setTimeout(function () {
            $("." + className).trigger("chosen:updated");
            $("." + className).chosen({
                width: "100%"
            });
        }, 10);
    };

    $scope.fn_GetState = function (getContryID) {
        debugger;
        if (stopChangeEvent) return;

        $scope.destroyChosen("chzn-selectStates", $scope.states);
        $scope.destroyChosen("chzn-selectCities", $scope.cities);

        var selectCountry = getSelectedValueFromChosenDropDown("ddlcountry");


        if (getContryID != null && typeof (getContryID) == "string")
            selectCountry = String(currnetcountryid);
        if (selectCountry != undefined && selectCountry.trim() != "") {
            $http.post("/Shippers/GetStatesByCountry", { country_id: selectCountry }).then(function (response) {
                if (response.data.data == "sessionOut")
                    sessionOut();
                else {

                    $scope.selectState = "";
                    $scope.createChosen("chzn-selectStates", response.data.States);
                    $scope.states = response.data.States;
                    $("[name=ddlPhonecode]").val(response.data.Phone_Code);
                    $("[name=ddlPhonecodeOp]").val(response.data.Phone_Code);
                }
            }, function (response) {
                showCustomAlert("Unable to get State list", 1, 5);
            });
        }

    };

    $scope.fn_GetCities = function (getStateId) {
        if (stopChangeEvent) return;

        $scope.destroyChosen("chzn-selectCities", $scope.cities);

            var selectState = getSelectedValueFromChosenDropDown("ddlstate");
       

        if (getStateId != undefined && typeof (getStateId) == "string")
            selectState = getStateId;
        if (selectState != undefined && selectState.trim() != "") {
            $http.post("/Shippers/GetCitiesByState", { state_id: selectState }).then(function (response) {
                if (response.data.data == "sessionOut")
                    sessionOut();
                else {
                    $scope.selectCity = "";
                    $scope.createChosen("chzn-selectCities", response.data);
                    $scope.cities = response.data;
                }
            }, function (response) {
                showCustomAlert("Unable to get City list", 1, 5);
            });
        }

    };


    $scope.destroyChosen = function (className, arrData) {
        var displayValue = getStyleValue($("." + className)[0], "display");
        if (displayValue == "none") {
            fn_hideErrorLabel($("." + className).next()[0]);
            $("." + className).chosen("destroy");
        }
        if (arrData != undefined)
            arrData.splice(0, arrData.length);
        $("." + className).val("");
        $("." + className).prop("disabled", true);

    }

    $scope.createChosen = function (className, arrData) {
        if (arrData.length == 0) {
            $("." + className).append("<option value='-1'>Not Exist</option>");
            $("." + className).val("-1");
            $("." + className).prop("disabled", true);
        }
        else {
            $("." + className).find("[value='-1']").remove();
            $("." + className).prop("disabled", false);
            $("." + className).val("");
        }
    }
});

function getSelectedValueFromChosenDropDown(name, callback) {
    // setTimeout(function () {
    debugger;
    var text = $("[name=" + name + "]").next().find("span").html(), value, liElement;

    if (text === "India") {
        value = 101;//liElement = $("[name=" + name + "]").next().find("[data-value=101]")[0]
    }
    else {
        liElement = $("[name=" + name + "]").next().find(".result-selected");
    }
    //liElement = $("[name=" + name + "]").next().find(".result-selected");
    if (value == undefined)
    {
        if (text === "India") {
            value = liElement.dataset.value
        }
        else {
            value = $("[name=" + name + "]").next().find("li:contains(" + text + ")").attr("data-value");
        }
    }

    return value;
}