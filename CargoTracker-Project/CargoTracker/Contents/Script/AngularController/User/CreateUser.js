var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {

    $scope.SaveUser = function (UserId) {
        debugger;
        $('#btnsave').attr('disabled', true);
        $('#btnsave').html('Saving......');
        $("#closeit").removeClass('no-display');
        UserId = $("#addUserPopup").attr("User_id");
        var getstEle = document.getElementById('frmUser');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if ($("#access_rights  input:checkbox:checked").length == 0) {
            $("#addUserPopup .nav-tabs li:last-child a").click();
            var customObj = {
                Title: "Confirm",
                Message: "Access rights are not given to user",
                Buttons: ["Proceed", "Cancel"],
                CallBacks: [function () {
                    dialogBoxEle = event.target.closest(".modal");
                    saveUsers()
                }, cancel]

            };
            showDialogBox(customObj);
        }
        else {
          
                if (objValidationSummary.IsAllValid) {
                    cv_clearAllErrorLabelAndClass();
                    var userfrm = document.getElementById("frmUser");
                    var querystring = $(userfrm).serialize();
                    if (UserId == 0) {
                        debugger;
                        querystring += "&UserId=" + UserId + "&mode=I";
                    }
                    else {
                        debugger;
                        querystring += "&UserId=" + UserId + "&mode=U";
                    }


                    $.ajax({
                        url: "/Users/SaveUser",
                        data: querystring,
                        method: "Post",
                        success: function (data) {
                            debugger;
                            if (data.result == 1 || data.result == 2) {
                                toastr['success']("Saved successfully.");
                                $('#btnsave').html('Save');
                                $('#btnsave').attr('disabled', false);
                                $('.modal').modal('toggle');
                                setTimeout(function () {
                                    window.location.href = "/Users/Users_View";
                                }, 2000);
                            }
                            else if (data.result == "duplicate_mobile") {
                                $('#btnsave').html('Save');
                                $('#btnsave').attr('disabled', false);
                                toastr['error']("Mobile number already exist in database.");
                            }
                            else if (data.result == "duplicate_email") {
                                $('#btnsave').html('Save');
                                $('#btnsave').attr('disabled', false);
                                toastr['error']("EmailId already exist in database.");
                            }
                            else {
                                $('#btnsave').html('Save');
                                $('#btnsave').attr('disabled', false);
                                toastr['error']("Something went wrong,Data not saved.");
                            }
                        }, error: function (data, status, xhr) {

                            toastr['error']("Internal Server Error, please try again later");
                            $('#btnsave').html('Save');
                            $('.modal').modal('toggle');
                            $('#btnsave').attr('disabled', false);

                        }
                    });
                }
                else {

                }
          
        
        }

        var saveUsers = function () {
            debugger;
            cancel();
            if (objValidationSummary.IsAllValid) {
                cv_clearAllErrorLabelAndClass();
                var userfrm = document.getElementById("frmUser");
                var querystring = $(userfrm).serialize();
                if (UserId == 0) {
                    debugger;
                    querystring += "&UserId=" + UserId + "&mode=I";
                }
                else {
                    debugger;
                    querystring += "&UserId=" + UserId + "&mode=U";
                }


                $.ajax({
                    url: "/Users/SaveUser",
                    data: querystring,
                    method: "Post",
                    success: function (data) {
                        debugger;
                        if (data.result == 1 || data.result == 2) {
                            toastr['success']("Saved successfully.");
                            $('#btnsave').html('Save');
                            $('#btnsave').attr('disabled', false);
                            $('.modal').modal('toggle');
                            setTimeout(function () {
                                window.location.href = "/Users/Users_View";
                            }, 2000);
                        }
                        else if (data.result == "duplicate_mobile") {
                            $('#btnsave').html('Save');
                            $('#btnsave').attr('disabled', false);
                            toastr['error']("Mobile number already exist in database.");
                        }
                        else if (data.result == "duplicate_email") {
                            $('#btnsave').html('Save');
                            $('#btnsave').attr('disabled', false);
                            toastr['error']("EmailId already exist in database.");
                        }
                        else {
                            $('#btnsave').html('Save');
                            $('#btnsave').attr('disabled', false);
                            toastr['error']("Something went wrong,Data not saved.");
                        }
                    }, error: function (data, status, xhr) {

                        toastr['error']("Internal Server Error, please try again later");
                        $('#btnsave').html('Save');
                        $('.modal').modal('toggle');
                        $('#btnsave').attr('disabled', false);

                    }
                });
            }
            else {

            }
        }
       

    }

    $scope.fnbtnEditGetUser = function (User_id) {
        debugger;
      
            $.ajax({
                url: "/Users/GetUserInfo_ById",
                data: { id: User_id },
                method: "Post",
                success: function (data) {
                    debugger;
                    $("#UName").val(data.data[0].Name);
                    $("#UEmailId").val(data.data[0].EmailId);
                    $("#ddlPhonecode").val(data.data[0].PhoneCode);
                    $("#UmobileNo").val(data.data[0].MobileNumber);
                    $("#Upassword").val(data.data[0].Password);
                    
                    if (data.data[0].Active==1){$("#chkUActive").prop("checked", true);}else{$("#chkUActive").prop("checked", false);}
                    
                    if (data.data[0].Arrival == 1) { $("#office_Cargo_arrival").prop("checked", true); } else { $("#office_Cargo_arrival").prop("checked", false); }
                    if (data.data[0].Allocation == 1) { $("#office_Cargo_Unloading").prop("checked", true); } else { $("#office_Cargo_Unloading").prop("checked", false); }
                    if (data.data[0].ManageMasters == 1) { $("#office_Manage_Master").prop("checked", true); } else { $("#office_Manage_Master").prop("checked", false); }
                    if (data.data[0].ManageUsers == 1) { $("#office_Manage_User").prop("checked", true); } else { $("#office_Manage_User").prop("checked", false); }

                    if (data.data[0].CargoArrivalPort == 1) { $("#remote_arrivalport").prop("checked", true); } else { $("#remote_arrivalport").prop("checked", false); }
                    if (data.data[0].CargoUnloadingPort == 1) { $("#remote_unloadingport").prop("checked", true); } else { $("#remote_unloadingport").prop("checked", false); }
                    if (data.data[0].ContainerStuffingPort == 1) { $("#remote_contstuffing").prop("checked", true); } else { $("#remote_contstuffing").prop("checked", false); }
                    $("#addUserPopup").attr("User_id", User_id);
                   
                }
            });
        
      

    }

});
function cancel() {
    modelEle = event.target.closest(".modal");
    modelEle.remove();

}