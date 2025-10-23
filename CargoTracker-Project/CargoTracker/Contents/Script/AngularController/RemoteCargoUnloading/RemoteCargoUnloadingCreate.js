var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {


    $scope.SaveRemoteCargoUnloading = function (CargoUnloadingId) {
        debugger;
        try {
            $("#btnsave").attr('disabled', true);
            $("#btnsave").html('Saving...');
            $("#closeit").removeClass('no-display');
            var getstEle = document.getElementById('RemoteCargoUnloading');
            var objValidationSummary = cv_getValidationSummary(getstEle);
           
            var captureInputFile;
            var captureInputFile1;
            var captureInputFile2;

            var galleryInputFile1; var galleryInputFile2; var galleryInputFile3;
            if (isUpload==1)
            {
                galleryInputFile1 = document.getElementById('getgallery1');
            }
            else
            {
                captureInputFile = document.getElementById("capture1");
              
            }

            if (isUpload1 == 1) {
                galleryInputFile2 = document.getElementById('getgallery3');
            }
            else {
                 captureInputFile1 = document.getElementById("capture3");
            }

            if (isUpload2 == 1) {
                galleryInputFile3 = document.getElementById('getgallery5');
            }
            else {
                captureInputFile2 = document.getElementById("capture5");
            }

          
           
           

            
             if (objValidationSummary.IsAllValid) {
           
                cv_clearAllErrorLabelAndClass();
                var CargoUnloadingform = document.getElementById("RemoteCargoUnloading");
             
                var RECDWT = $("#lblRECDWT").html();
                var NETTWT = $("#lblNETTWT").html();

                var formdata = new FormData();
                var elements = CargoUnloadingform.querySelectorAll("input[name],select[name],textarea[name]");
                elements.forEach(ele => {
                    formdata.append(ele.getAttribute("name"), ele.value);
                });
                if (CargoUnloadingId == 0) {

                    formdata.append("CargoUnloadingId", CargoUnloadingId);
                    formdata.append("mode", "I");
                    formdata.append("RECDWT", RECDWT);
                    formdata.append("NETTWT", NETTWT);
                }

                else {
                   
                    formdata.append("CargoUnloadingId", CargoUnloadingId);
                    formdata.append("mode", "U");
                    formdata.append("RECDWT", RECDWT);
                    formdata.append("NETTWT", NETTWT);
                }


                if (isUpload == 1) {
                    if (galleryInputFile1.files.length != 0) {
                        formdata.append(galleryInputFile1.files[0].name, galleryInputFile1.files[0]);
                        formdata.append("isvehicle", 1);
                    }
                    else {
                        var src = $('#showimage1').prop('src');
                        formdata.append("VechlSrc", src);
                    }
                    
                }
                else
                {
                    if (captureInputFile.files.length != 0) {
                        formdata.append(captureInputFile.files[0].name, captureInputFile.files[0]);
                        formdata.append("isvehicle", 1);
                    }
                    else {
                        var src = $('#showimage1').prop('src');
                        formdata.append("VechlSrc", src);
                    }
                }

                if (isUpload1 == 1) {
                    if (galleryInputFile2.files.length != 0) {
                        formdata.append(galleryInputFile2.files[0].name, galleryInputFile2.files[0]);
                        formdata.append("issupplier", 1);
                    }
                    else {
                        var src1 = $('#showimage3').prop('src');
                        formdata.append("SupplierSrc", src1);
                    }
                }
                else {

                    if (captureInputFile1.files.length != 0) {
                        formdata.append(captureInputFile1.files[0].name, captureInputFile1.files[0]);
                        formdata.append("issupplier", 1);
                    }
                    else {
                        var src1 = $('#showimage3').prop('src');
                        formdata.append("SupplierSrc", src1);
                    }
                }

                if (isUpload2 == 1) {
                    if (galleryInputFile3.files.length != 0) {
                        formdata.append(galleryInputFile3.files[0].name, galleryInputFile3.files[0]);
                        formdata.append("isslip", 1);
                    }
                    else {
                        var src2 = $('#showimage5').prop('src');
                        formdata.append("SlipSrc", src2);
                    }
                }
                else {

                    if (captureInputFile2.files.length != 0) {
                        formdata.append(captureInputFile2.files[0].name, captureInputFile2.files[0]);
                        formdata.append("isslip", 1);
                    }
                    else {
                        var src2 = $('#showimage5').prop('src');
                        formdata.append("SlipSrc", src2);
                    }

                }

               




                $.ajax({
                    url: "/RemoteUser/RemoteCargoUnloading_Save",
                    data: formdata,
                    method: "Post",
                    dataType: 'json',
                    contentType: false,
                    processData: false,
                    success: function (data) {
                        debugger;
                        if (data.result == 1 || data.result == 2) {
                            toastr['success']("Saved successfully.");
                            $('#btnsave').html('Save');
                            $("#lblvalidate").html('');
                            $('#btnsave').attr('disabled', false);
                            setTimeout(function () {
                                window.location.href = "/RemoteUser/RemoteCargoUnloading_View";
                            }, 2000);
                        }
                        else {
                            $('#btnsave').attr('disabled', false);
                            $('#btnsave').html('Save');
                            $("#lblvalidate").html('');
                            toastr['error']("Something went wrong,Data not saved.");
                        }
                    },
                    error: function (data) {
                        alert(data.responseText);
                    }
                });

            }
            else {
                $("#btnsave").attr('disabled', false);
                $("#btnsave").html('Save');
                if (captureInputFile == 0) {
           
                }
                else {

                }
                if (captureInputFile1 == 0) {
                  
                }
                else {
                  
                }
                if (captureInputFile2 == 0) {
                 
                }
                else {
                
                }
            }
        }
        catch (err) {
            alert(err.message);
        }
    }


    function rotateBase64Image(base64data) {
        debugger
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

    $scope.SaveRemoteCargoUnloadingWebCam = function (CargoUnloadingId) {
        debugger;
        $("#btnsave").attr('disabled', true);
        $("#btnsave").html('Saving...');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('RemoteCargoUnloading');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        var captureInputFile1; var captureInputFile2; var captureInputFile3;
        var imagebase64data;
        var image;
        var image1;

        if (isclick == 1) {//for vechile photo

            if (isUpload == 1)
            {
                var CargoUnloadingform = document.getElementById("RemoteCargoUnloading");
                captureInputFile1 = document.getElementById('capture2');

            } else
            {
                var CargoUnloadingform = document.getElementById("RemoteCargoUnloading");
                var destinationCanvas = document.getElementById("canvas2");
                var imagebase64data1 = destinationCanvas.toDataURL("image/jpeg");

                var destinationCanvas1 = document.getElementById("canvas2");
                imagebase64data = destinationCanvas1.toDataURL("image/jpeg");
                imagebase64data = imagebase64data.replace('data:image/jpeg;base64,', '')
            }

           
        }
        else {
            imagebase64data = 0;
            captureInputFile1=0;
        }

        if (isclick1 == 1) {//for invoice photo
            if (isUpload1 == 1) {
                var CargoUnloadingform = document.getElementById("RemoteCargoUnloading");
                captureInputFile2 = document.getElementById('capture4');

            } else {
                var CargoUnloadingform = document.getElementById("RemoteCargoUnloading");
                var Canvas1 = document.getElementById("canvas4");
                var imagebase64data2 = Canvas1.toDataURL("image/jpeg");

                var destinationCanvas2 = document.getElementById("canvas4");
                image = destinationCanvas2.toDataURL("image/jpeg");

                image = image.replace('data:image/jpeg;base64,', '');
            }
        }
        else {
            image = 0;
            captureInputFile2 = 0;
        }

        if (isclick2 == 1) {//for weightmnt slip
            if (isUpload2 == 1) {
                var CargoUnloadingform = document.getElementById("RemoteCargoUnloading");
                captureInputFile3 = document.getElementById('capture6');

            } else {
                var CargoUnloadingform = document.getElementById("RemoteCargoUnloading");
                var Canvas2 = document.getElementById("canvas6");
                var imagebase64data3 = Canvas2.toDataURL("image/jpeg");

                var destinationCanvas3 = document.getElementById("canvas6");
                image1 = destinationCanvas3.toDataURL("image/jpeg");

                image1 = image1.replace('data:image/jpeg;base64,', '');
            }
        }
        else {
            image1 = 0;
            captureInputFile3 = 0;
        }

        if (objValidationSummary.IsAllValid) {
        
            cv_clearAllErrorLabelAndClass();
            var CargoUnloadingform = document.getElementById("RemoteCargoUnloading");
            var RECDWT = $("#lblRECDWT").html();
            var NETTWT = $("#lblNETTWT").html();

            var formdata = new FormData();
            var elements = CargoUnloadingform.querySelectorAll("input[name],select[name],textarea[name]");
            elements.forEach(ele => {
                formdata.append(ele.getAttribute("name"), ele.value);
            });
           

            if (CargoUnloadingId == 0) {
           

                formdata.append("CargoUnloadingId", CargoUnloadingId);
                formdata.append("mode", "I");
                formdata.append("RECDWT", RECDWT);
                formdata.append("NETTWT", NETTWT);
            }

            else {
                
                formdata.append("CargoUnloadingId", CargoUnloadingId);
                formdata.append("mode", "U");
                formdata.append("RECDWT", RECDWT);
                formdata.append("NETTWT", NETTWT);
            }

            debugger;
            if (isUpload == 1) {
                if (captureInputFile1.files.length != 0) {
                    formdata.append(captureInputFile1.files[0].name, captureInputFile1.files[0]);
                    formdata.append("isvehicle", 1);
                }
                else {
                    var src = $('#showimage2').prop('src');
                    formdata.append("Vech_ImgSrc", src);
                }
            } else { formdata.append("Vech_ImgSrc", imagebase64data); }

            if (isUpload1 == 1) {
                if (captureInputFile2.files.length != 0) {
                    formdata.append(captureInputFile2.files[0].name, captureInputFile2.files[0]);
                    formdata.append("issupplier", 1);
                }
                else {
                    var src = $('#showimage4').prop('src');
                    formdata.append("Supplier_ImgSrc", src);
                }
            } else { formdata.append("Supplier_ImgSrc", image); }

            if (isUpload2 == 1) {
                if (captureInputFile3.files.length != 0) {
                    formdata.append(captureInputFile3.files[0].name, captureInputFile3.files[0]);
                    formdata.append("isslip", 1);
                }
                else {
                    var src = $('#showimage6').prop('src');
                    formdata.append("WeighmentSlip_ImgSrc", src);
                }
            } else { formdata.append("WeighmentSlip_ImgSrc", image1); }

            formdata.append("isUpload", isUpload);
            formdata.append("isUpload1", isUpload1);
            formdata.append("isUpload2", isUpload2);
            
           
          

            $.ajax({
                url: "/RemoteUser/RemoteCargoUnloading_SaveWebCam",
                data: formdata,
                method: "Post",
                dataType: 'json',
                contentType: false,
                processData: false,
                success: function (data) {
                    if (data.result == 1 || data.result == 2) {
                        $("#btnsave").attr('disabled', false);
                        $("#btnsave").html('Save');
                        $("#lblvalidate").html('');
                        toastr['success']("Saved successfully.");
                        setTimeout(function () {
                            window.location.href = "/RemoteUser/RemoteCargoUnloading_View";
                        }, 2000);
                    }
                    else {
                        $("#btnsave").attr('disabled', false);
                        $("#btnsave").html('Save');
                        $("#lblvalidate").html('');
                        toastr['error']("Something went wrong,Data not saved.");
                    }
                }
            });

        }
        else {
            $("#btnsave").attr('disabled', false);
            $("#btnsave").html('Save');
            if (imagebase64data == 0) {
               
            }
            else {
                
            }
            if (image == 0) {
             
            }
            else {
             
            }
            if (image1 == 0) {
             
            }
            else {
             
            }
        }
    }

});


function initializeDependingElements(eleSelector) {
    debugger;
    $(document).on("blur", eleSelector, function (e) {
        validateDependingValue(e.target);
        event.stopPropagation();
        event.preventDefault();
    });

    function validateDependingValue(ele) {
        debugger;
        var result;
        var sourceId = ele.getAttribute("sourceId"), sourceEle = document.getElementById(sourceId), sourceValue;
        if (sourceEle.tagName == "INPUT") sourceValue = +sourceEle.value
        else sourceValue = +sourceEle.innerText;
        var value = +ele.value;
        if (value > sourceValue) {
            
            if (ele.getAttribute("errMsg"))
             
                fn_showErrorLabel(ele, ele.getAttribute("errMsg"));
            else
              
                fn_showErrorLabel(ele, ele.getAttribute("errMsg"));
            result = false;
        }
        else {
            fn_hideErrorLabel(ele);
            result = true;
        }
        return result;
    }
}

