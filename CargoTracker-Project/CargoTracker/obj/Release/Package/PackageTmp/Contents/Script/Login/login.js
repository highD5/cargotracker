function sendFormData(buttonElement, url) {
    debugger;
    $("#btnlogin").attr('disabled', true);
    var previousText = buttonElement.innerText;
    buttonElement.innerText = "Processing...";
    
    var formElement = buttonElement.form;
    //validating all the input elements of the form before sending form data to server
    var objValidationSummary = cv_getValidationSummary(formElement);
    if (objValidationSummary.IsAllValid) {
        var formQueryString = $(formElement).serialize();
        $.ajax({
            type: "POST",
            data: formQueryString,
            url: url,
            success: function (data, status, xhr) {
                debugger;
                if(data.result=="success")
                {
                    if (data.type == 1) {
                        window.location.href = "/Dashboard/Admin_Index";
                    }
                    else if (data.type == 2) {
                        if (data.IsFirstlogin)
                        {
                            $("form").hide();
                            $("form#setnewfrm").show();
                        }
                        else window.location.href = "/Dashboard/Customer_Index";
                    } else if (data.type == 3) {
                        window.location.href = "/Dashboard/Remote_Index";
                    }
                    else
                    {
                        toastr['error']("Access rights are not given to this user,contact admin to provide access rights.");
                        buttonElement.innerText = previousText;
                        $("#btnlogin").attr('disabled', false);
                    }
                }
                else if(data.result=="InvalidType")
                {
                    toastr['error']("Please select valid User Type.");
                    buttonElement.innerText = previousText;
                    $("#btnlogin").attr('disabled', false);
                   
                }
                else
                {
                    toastr['error']("User Id & Password doesn't match.");
                    buttonElement.innerText = previousText;
                    $("#btnlogin").attr('disabled', false);
                 
                }
            },
            error: function (data, status, xhr) {
                showCustomAlert("Internal Server Error<br/>Please try again later.", 1, 5);
                buttonElement.innerText = previousText;
                $("#btnlogin").attr('disabled', false);
            }
        });
    }
    else
    {
        buttonElement.innerText = previousText;
        $("#btnlogin").attr('disabled', false);
    }

    

}


function Tosetnewpass(buttonElement, url) {
    debugger;
    $("#btnsetnew").attr('disabled', true);
    
    var previousText = buttonElement.innerText;
    buttonElement.innerText = "Processing...";
    var formElement = buttonElement.form;
    //validating all the input elements of the form before sending form data to server
    var objValidationSummary = cv_getValidationSummary(formElement);
    //checking if all inputs validation is succeded
    if (objValidationSummary.IsAllValid) {
        var formQueryString = $(formElement).serialize();
        $.ajax({
            type: "POST",
            data: formQueryString,
            url: url,
            success: function (data, status, xhr) {
                if (data == "success") {
                    switchToLoginForm(3);
                    // toastr['success']("Email Sent.");
                    toastr['success']("If the email id exist then system will send the password reset information.");



                }
                else
                {
                    switchToLoginForm(3);
                    toastr['success']("If the email id exist then system will send the password reset information.");
                   
                }
                
                buttonElement.innerText = previousText;
                $('[name=frgtemail]').val('');
                $("#btnsetnew").attr('disabled', false);
            },
            error: function (data, status, xhr) {
                toastr['success']("If the email id exist then system will send the password reset information.");
                switchToLoginForm(3);
                // showCustomAlert("Internal Server Error<br/>Please try again later.", 1, 5);
                buttonElement.innerText = previousText;
                $("#btnsetnew").attr('disabled', false);

                $('[name=frgtemail]').val('');
            }
        });
    }
    else
        buttonElement.innerText = previousText;
    $("#btnsetnew").attr('disabled', false);


}

function sendForGotPwdEmail(buttonElement, url) {
    debugger;
    cv_clearAllErrorLabelAndClass();
    var previousText = buttonElement.innerText;
    buttonElement.innerText = "processing...";
    var formElement = buttonElement.form;
    //validating all the input elements of the form before sending form data to server
    var objValidationSummary = cv_getValidationSummary(formElement);
    //checking if all inputs validation is succeded
    if (objValidationSummary.IsAllValid) {
        var formQueryString = $(formElement).serialize();
        $.ajax({
            type: "POST",
            data: formQueryString,
            url: url,
            success: function (data, status, xhr) {
                if (data == "Yes") {
                    toastr['success']("Password changed successfully.");
                   // toastr['success']("Email Sent.");
                    setTimeout(function () {
                        //window.location.href = "/Home/Login";
                        window.location.href = "/Home/Login";
                    }, 5000);
                }
                else if (data == "UserNotExists") {
                    setTimeout(function () {
                        buttonElement.innerText = "Submit";
                        toastr['error']("User not exists in the system");
                        
                    }, 5000);
                  
                }
                else {
                    setTimeout(function () {
                        buttonElement.innerText = "Submit";
                        toastr['error']("please check your email id");
                       
                    }, 5000);
                }
            },
            error: function (data, status, xhr) {
                toastr['error']("Please Check Your Email Id.");
                //buttonElement.innerText = previousText;
            }
        });
    }
    else
        buttonElement.innerText = previousText;
}

function switchToLoginForm(delayInSeconds) {
    debugger;
    setTimeout(function () {
        $("#loginfrm").fadeIn(1000);
        $("#forgotfrm").hide();
        var $scope = angular.element($("body")[0]).scope();
    }, delayInSeconds * 1000);
}