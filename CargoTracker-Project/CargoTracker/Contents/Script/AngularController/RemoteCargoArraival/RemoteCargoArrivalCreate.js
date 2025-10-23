var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {


    $scope.SaveRemoteCargoArraival = function (CargoArrivalId) {
        debugger;
       // defaultenter = "click";
        $("#btnsave").attr('disabled',true);
        $("#btnsave").html('Saving...');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('RemoteCargoArrival');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        var captureInputFile;
        var galleryInputFile;
        if (isclick == 1)
        {
            if (isUpload == 1) {
                $("#lblerr").html('');
                var CargoArraivalform = document.getElementById("RemoteCargoArrival");
                galleryInputFile = document.getElementById('getgallery');
                
            }
            else
            {

                $("#lblerr").html('');
                var CargoArraivalform = document.getElementById("RemoteCargoArrival");
                captureInputFile = document.getElementById('capture1');
                
            }

        }
        else
        {
            galleryInputFile = 0;
            captureInputFile = 0;
        }
        if (objValidationSummary.IsAllValid && (captureInputFile!=0|| galleryInputFile!=0)) {
            cv_clearAllErrorLabelAndClass();
           

            var formdata = new FormData();
            var elements = CargoArraivalform.querySelectorAll("input[name],select[name],textarea[name]");
            elements.forEach(ele => {
                formdata.append(ele.getAttribute("name"), ele.value);
            });
           // var querystring = $(CargoArraivalform).serialize();
           
                if (CargoArrivalId == 0) {
                    //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=I";

                    formdata.append("CargoArrivalId", CargoArrivalId);
                    formdata.append("mode", "I");
                }           
            
            else {
                //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=U";
                formdata.append("CargoArrivalId", CargoArrivalId);
                formdata.append("mode", "U");
                }


                if (isUpload == 1) {
                    for (i = 0; i < galleryInputFile.files.length; i++) {
                        //Appending each file to FormData object
                        formdata.append(galleryInputFile.files[i].name, galleryInputFile.files[i]);
                    }
                } else {
                    for (i = 0; i < captureInputFile.files.length; i++) {
                        //Appending each file to FormData object
                        formdata.append(captureInputFile.files[i].name, captureInputFile.files[i]);
                    }
                }
                
             //   formdata.append("queryString", querystring);
            $.ajax({
                url: "/RemoteUser/RemoteCargoArrival_Save",
                data: formdata,
                method: "Post",
                dataType: 'json',
                contentType: false,
                processData: false,
                success: function (data) {
                    if (data.result == 1 || data.result == 2) {
                        $("#btnsave").attr('disabled', false);
                        $("#btnsave").html('Save');
                        toastr['success']("Saved successfully.");
                        setTimeout(function () {
                            window.location.href = "/RemoteUser/RemoteCargoArrival_View";
                        }, 2000);
                    }
                    //else if (data.result == "duplicate") {
                    //    $("#btnsave").attr('disabled', false);
                    //    $("#btnsave").html('Save');
                    //    toastr['error']("The arrival entry for this combination already exist for today.");
                    //}
                    else {
                        $("#btnsave").attr('disabled', false);
                        $("#btnsave").html('Save');
                        toastr['error']("Something went wrong,Data not saved.");
                    }
                }
            });

        }
        else {
            $("#lblerr").html('*Required');
            $("#btnsave").attr('disabled', false);
            $("#btnsave").html('Save');

        }
    }

    function rotateBase64Image(base64data) {
        var canvas = document.getElementById("canvas");
        var ctx = canvas.getContext("2d");

        var image = new Image();
        image.src = base64data;
        image.onload = function () {
            ctx.translate(image.width, image.height);
            ctx.rotate(360 * Math.PI /360)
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
        
        debugger;
        var captureInputFile;
        var imagebase64data;
        if (isclick == 1)
        {
            if (isUpload == 1)
            {
                $("#lblerr").html('');
                var CargoArraivalform = document.getElementById("RemoteCargoArrival");
                captureInputFile = document.getElementById('capture');
            }
            else
            {
                $("#lblerr").html('');
                var CargoArraivalform = document.getElementById("RemoteCargoArrival");
                // Below new canvas to generate flip/mirron image from existing canvas
                var destinationCanvas = document.getElementById("canvas");
                var imagebase64data1 = destinationCanvas.toDataURL("image/jpeg");
                //rotateBase64Image(imagebase64data1);
                var destinationCanvas1 = document.getElementById("canvas");
                imagebase64data = destinationCanvas1.toDataURL("image/jpeg");
                imagebase64data = imagebase64data.replace('data:image/jpeg;base64,', '');
            }

          
        }
        else
        {
            var CargoArraivalform = document.getElementById("RemoteCargoArrival");
            captureInputFile = 0;
            imagebase64data = 0;
        }
       

        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
          
      
            var formdata = new FormData();
            var elements = CargoArraivalform.querySelectorAll("input[name],select[name]");
            elements.forEach(ele => {
                formdata.append(ele.getAttribute("name"), ele.value);
            });
            // var querystring = $(CargoArraivalform).serialize();

            if (CargoArrivalId == 0) {
                //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=I";

                formdata.append("CargoArrivalId", CargoArrivalId);
                formdata.append("mode", "I");
            }

            else {
                //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=U";
                formdata.append("CargoArrivalId", CargoArrivalId);
                formdata.append("mode", "U");
            }
            if (isUpload == 1) {
                for (i = 0; i < captureInputFile.files.length; i++) {
                    //Appending each file to FormData object
                    formdata.append(captureInputFile.files[i].name, captureInputFile.files[i]);
                }
            } else {
                formdata.append("ImgSrc", imagebase64data);
            }
            formdata.append("isUpload", isUpload);
           
        
            $.ajax({
                url: "/RemoteUser/RemoteCargoArrival_SaveWebCam",
                data: formdata,
                method: "Post",
                dataType: 'json',
                contentType: false,
                processData: false,
                success: function (data) {
                    if (data.result == 1 || data.result == 2) {
                        $("#btnsave").attr('disabled', false);
                        $("#btnsave").html('Save');
                        toastr['success']("Saved successfully.");
                        setTimeout(function () {
                            window.location.href = "/RemoteUser/RemoteCargoArrival_View";
                        }, 2000);
                    }
                    //else if (data.result == "duplicate")
                    //{
                    //    $("#btnsave").attr('disabled', false);
                    //    $("#btnsave").html('Save');
                    //    toastr['error']("The arrival entry for this combination already exist for today.");
                    //}
                    else {
                        $("#btnsave").attr('disabled', false);
                        $("#btnsave").html('Save');
                        toastr['error']("Something went wrong,Data not saved.");
                    }
                }
            });

        }
        else {
            $("#btnsave").attr('disabled', false);
            $("#btnsave").html('Save');
            $("#lblerr").html('*Required');
        }
    }



});