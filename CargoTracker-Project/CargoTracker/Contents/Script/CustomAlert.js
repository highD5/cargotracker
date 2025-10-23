function showCustomAlert(message, flag, autoCloseAfterSec, zIndex) {
    var div_customAlert = document.createElement("div");
    var span_closeButton = document.createElement("span");
    var label = document.createElement("label");
    var body = document.getElementsByTagName("body")[0];
    var fadeInOutAnimationSpeed = 300;
    div_customAlert.classList.add("custom-alert");
    span_closeButton.classList.add("custom-alert-closebutton");
    span_closeButton.innerText = "X";
    label.innerHTML = message;

    var customAlertWidth = 300, bodyWidth = document.defaultView.getComputedStyle(body).getPropertyValue("width");
    bodyWidth = parseFloat(bodyWidth.replace("px", ""));
    var customAlertLeft = bodyWidth / 2 - customAlertWidth / 2, customAlertTop = 50;
    div_customAlert.style.left = customAlertLeft + "px";
    div_customAlert.style.top = customAlertTop + "px";

    if (flag == 1) {
        div_customAlert.style.border = "2px solid #FF0022";
        span_closeButton.style.color = "#FF0022";
    }
    else {
        div_customAlert.style.border = "2px solid #36648b";
        span_closeButton.style.color = "#36648b";
    }

    if (zIndex != undefined && typeof zIndex == "number")
        div_customAlert.style.zIndex = zIndex;
    else
        div_customAlert.style.zIndex = 2000;

    if (autoCloseAfterSec != undefined && typeof autoCloseAfterSec == "number" && autoCloseAfterSec > 0)
    {
        setTimeout(function () {
            $(div_customAlert).fadeOut(fadeInOutAnimationSpeed, function () {
                div_customAlert.remove();
            });
        }, autoCloseAfterSec * 1000);
    }
    span_closeButton.addEventListener("click", function () {
        div_customAlert.remove();
    });
    div_customAlert.appendChild(span_closeButton);
    div_customAlert.appendChild(label);

    body.appendChild(div_customAlert);
    $(div_customAlert).fadeIn(fadeInOutAnimationSpeed);
}
function convertToQueryString(parentElement)
{
    var elements = $(parentElement).find("input, textarea, select"), queryString = '';
    for (var i = 0; i < elements.length; i++)
    {
        var elementName = elements[i].getAttribute("name"), elementValue = elements[i].value;
        if (elementName != undefined && elementName.trim() != "")
            queryString += elementName + "=" + elementValue + "&";
    }
    if (queryString.length > 0)
        queryString = queryString.substring(0, queryString.length - 1);
    return queryString;
}
function insertAfter(newNode, referenceNode) {
    referenceNode.parentNode.insertBefore(newNode, referenceNode.nextSibling);
}


//obj=> {Title: 'Your Title', Message:'Your Message', Buttons: ['Yes', 'No'], CallBacks: [function() {}, function() {}]} response

function showDialogBox(obj) {

    var alertString = ' <div class="modal show" id="customAlertBox" tabindex="-1" role="dialog" aria-modal="true" style="display: block; ">' +
        // '<div class="modal-dialog " role="document" style="top: 3%;width: 60% !important;">' +
        '<div class="modal-dialog" role="document" style="top: 3%; width: 300px !important;">' +
            '<div class="modal-content">' +
                '<div class="modal-header" style="background-color: silver;">' +
                    '<h5 class="modal-title">' + obj.Title + '</h5>' +
                    '<button type="button" class="close" onclick="document.getElementById(\'customAlertBox\').remove()" aria-label="Close">' +
                       '<span aria-hidden="true">×</span>' +
                    '</button>' +
                '</div>' +
                '<div class="modal-body">' +
                        '<div class="row">' +
                            '<div class="col-md-12">' +
                                '<p>' + obj.Message + '</p>' +
                           '</div>' +
                       '</div>' +
               '</div>' +
               '<div class="modal-footer alertButtons">';
    // for (var i = 0; i < obj.Buttons.length; i++) {

    alertString += '<button type="button" id="' + obj.Buttons[1] + '" class="btn btn-danger">' + obj.Buttons[1] + '</button>';
    alertString += '<button type="button" id="' + obj.Buttons[0] + '" class="btn btn-success">' + obj.Buttons[0] + '</button>';

   // }
    alertString += '</div></div></div></div>';
    document.body.append(new DOMParser().parseFromString(alertString, "text/xml").documentElement);
    var alertElement = document.getElementById("customAlertBox");
    alertElement.outerHTML = alertElement.outerHTML;

    for (var i = 0; i < obj.Buttons.length; i++) {
        $(".alertButtons").find("button[id=" + obj.Buttons[i] + "]").on("click", obj.CallBacks[i]);
      //  $(".alertButtons").find("button[id=" + obj.Buttons[i] + "]").on("keyup", obj.CallBacks[i]);
    }

}

//Added By rahul 28/11/2019


//start-common popup message box dated 28 Aug,2019
var getClosePopupID;
function fnCommonAddPopup(getClosePopupID) {
    var addPopupFlag = false;
    var getInputLength = $('#' + getClosePopupID).closest('#' + getClosePopupID).find('input');
    $(getInputLength).each(function (index) {
        if (getInputLength[index].value.length > 0)
        {
            addPopupFlag = true;
            return false;
        }
    });
    if (addPopupFlag) {        
        var getngfunction = $("*[ng-click]").closest("#" + getClosePopupID + " .btn-primary").attr('ng-click');        
        showDialogBox({
            Title: "RMS",
            Message: "Do you want to save ?",
            Buttons: ["Yes", "No"],
            CallBacks: [function () {
                eval("angular.element(document.body).scope()." + getngfunction);
                //dividToClose = $('[role=dialog]').attr('id');
                //$("#" + getClosePopupID).modal('toggle');
                document.getElementById('customAlertBox').remove();
            }, function () {
                dividToClose = $('[role=dialog]').attr('id');
                $("#" + getClosePopupID).modal('toggle');
                document.getElementById('customAlertBox').remove();
                cv_clearAllErrorLabelAndClass();
            }]
        });
    }
    else {
        $("#" + getClosePopupID).modal('hide');
    }
}
function fnCommonEditPopup(getClosePopupID) {
    var getngfunction = $("*[ng-click]").closest("#" + getClosePopupID + " .btn-primary").attr('ng-click');    
    showDialogBox({
        Title: "RMS",
        Message: "Do you want to save ?",
        Buttons: ["Yes", "No"],
        CallBacks: [function () {
            eval("angular.element(document.body).scope()." + getngfunction);
            document.getElementById('customAlertBox').remove();
        }, function () {
            dividToClose = $('[role=dialog]').attr('id');
            $("#" + getClosePopupID).modal('hide');
            document.getElementById('customAlertBox').remove();
            cv_clearAllErrorLabelAndClass();
        }]
    });
}
//end