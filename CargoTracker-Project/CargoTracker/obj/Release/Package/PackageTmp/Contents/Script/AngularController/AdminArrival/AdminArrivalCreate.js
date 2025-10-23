var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {


    $scope.SaveRemoteCargoArraival = function (CargoArrivalId) {
        debugger;
        $('#btnsave').attr('disabled', true);
        $('#btnsave').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('RemoteCargoArrival');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
            var CargoArraivalform = document.getElementById("RemoteCargoArrival");
            var captureInputFile = document.getElementById('capture');

            var formdata = new FormData();
            var elements = CargoArraivalform.querySelectorAll("input[name],select[name],textarea[name]");
            elements.forEach(ele => {
                formdata.append(ele.getAttribute("name"), ele.value);
            });
            // var querystring = $(CargoArraivalform).serialize();

            if (CargoArrivalId == 0) {
                debugger;
                //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=I";

                formdata.append("CargoArrivalId", CargoArrivalId);
                formdata.append("mode", "I");
            }

            else {
                debugger;
                //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=U";
                formdata.append("CargoArrivalId", CargoArrivalId);
                formdata.append("mode", "U");
            }
            for (i = 0; i < captureInputFile.files.length; i++) {
                //Appending each file to FormData object
                formdata.append(captureInputFile.files[i].name, captureInputFile.files[i]);
            }
            //   formdata.append("queryString", querystring);
            $.ajax({
                url: "/Arrival/ArrivalAdmin_Save",
                data: formdata,
                method: "Post",
                dataType: 'json',
                contentType: false,
                processData: false,
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2) {
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        toastr['success']("Saved successfully.");
                        setTimeout(function () {
                            window.location.href = "/Arrival/Arrival_AdminView";
                        }, 2000);
                    }
                    else {
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        toastr['error']("Something went wrong,Data not saved.");
                    }
                }
            });

        }
        else {

            debugger;
            $('#btnsave').html('Save');
            $('#btnsave').attr('disabled', false);

        }
    }

    function rotateBase64Image(base64data) {
        var canvas = document.getElementById("canvas");
        var ctx = canvas.getContext("2d");

        var image = new Image();
        image.src = base64data;
        image.onload = function () {
            ctx.translate(image.width, image.height);
            ctx.rotate(360 * Math.PI / 360)
            ctx.drawImage(image, 0, 0);
            return canvas.toDataURL();
        };

    }

    $scope.SaveRemoteCargoArraivalWebCam = function (CargoArrivalId) {
        debugger;
        $("#btnsave").attr('disabled', true);
        $("#btnsave").html('Saving...');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('RemoteCargoArrival');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
            var CargoArraivalform = document.getElementById("RemoteCargoArrival");
            var captureInputFile = document.getElementById('capture');
            // Below new canvas to generate flip/mirron image from existing canvas
            var destinationCanvas = document.getElementById("canvas");
            var imagebase64data1 = destinationCanvas.toDataURL("image/jpeg");
            rotateBase64Image(imagebase64data1);
            var destinationCanvas1 = document.getElementById("canvas");
            if (document.getElementById("CapturePhoto").checked == true) {
                var imagebase64data = destinationCanvas1.toDataURL("image/jpeg");
                debugger
                imagebase64data = imagebase64data.replace('data:image/jpeg;base64,', '');

            }
            
          
            var formdata = new FormData();
            var elements = CargoArraivalform.querySelectorAll("input[name],select[name],textarea[name]");
            elements.forEach(ele => {
                formdata.append(ele.getAttribute("name"), ele.value);
            });
            // var querystring = $(CargoArraivalform).serialize();

            if (CargoArrivalId == 0) {
                debugger;
                //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=I";

                formdata.append("CargoArrivalId", CargoArrivalId);
                formdata.append("mode", "I");
            }

            else {
                debugger;
                //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=U";
                formdata.append("CargoArrivalId", CargoArrivalId);
                formdata.append("mode", "U");
            }

            if (document.getElementById("CapturePhoto").checked == true) {
                formdata.append("ImgSrc", imagebase64data);
                formdata.append("IsCam", 1);
            }
            else {
                for (i = 0; i < captureInputFile.files.length; i++) {
                    //Appending each file to FormData object
                    formdata.append(captureInputFile.files[i].name, captureInputFile.files[i]);
                }
                formdata.append("IsCam", 0);
            }
           

            $.ajax({
                url: "/Arrival/RemoteCargoArrival_SaveWebCam",
                data: formdata,
                method: "Post",
                dataType: 'json',
                contentType: false,
                processData: false,
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2) {
                        $("#btnsave").attr('disabled', false);
                        $("#btnsave").html('Save');
                        toastr['success']("Saved successfully.");
                        setTimeout(function () {
                            window.location.href = "/Arrival/Arrival_AdminView";
                        }, 2000);
                    }
                    else {
                        $("#btnsave").attr('disabled', false);
                        $("#btnsave").html('Save');
                        toastr['error']("Something went wrong,Data not saved.");
                    }
                }
            });

        }
        else {

            debugger;
            $("#btnsave").attr('disabled', false);
            $("#btnsave").html('Save');

        }
    }

    //$scope.GetButton = function () {
    //    debugger
    //    if (document.getElementById("Click").checked = true) {
    //        $("#divClick").show();
    //        $("#divCapture").hide();
    //    }
    //    else {
    //        $("#divClick").hide();
    //        $("#divCapture").show();
    //    }
    //}


});


function GetData() {
    debugger
    var formElement = document.getElementById("FrmArrivalView");
    var button = event.target, previousText = button.innerHTML;
    var queryString = $(formElement).serialize();
    var rowElement = button.closest("tr");
    queryString = "Shipper=" + $("[name='shipperId']").val() + "&Brand=" + $("[name='BrandId']").val() + "&Status=" + $("[name='Status']").val()
    var json = JSON.parse("{" + queryString.split("&").map(function (item) { return '"' + item.split("=")[0] + '":"' + item.split("=")[1] + '"' }).join(",") + "}");
    $("#myTable").load("/Arrival/SearchData", json, function (data, status, xhr) {
        if (status == "success") {
            ViewReportCount = 1;
            $('#myTable').DataTable({
               searching: true, paging: true, info: true,
              'bDestroy': true,
              "bLengthChange": true,
              "bFilter": true,
            //"scrollY": 250,
            //"scrollX": true,
              'scrollCollapse': true,
            /*'ajax': 'https://api.myjson.com/bins/1us28',*/

              'select': {
                'style': 'multi'
            },
            'order': [[1, 'asc']]

              
                
            });
        }
    });
}