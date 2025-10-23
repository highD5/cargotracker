var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {


    $scope.SaveRemoteContainerStuffing = function (ContainerStuffingId) {
        debugger;
        try {
            $("#btnsave").attr('disabled', true);
            $("#btnsave").html('Saving...');
            $("#closeit").removeClass('no-display');
            var getstEle = document.getElementById('ContainerStuffing');
            var objValidationSummary = cv_getValidationSummary(getstEle);
            //if (objValidationSummary != null || objValidationSummary != '') {
            //    $("#lblvalidate").html('Please enter all mandatory feilds');
            //}
            //else {
            //    $("#lblvalidate").html('');
            //} 
            var captureInputFile;
            var captureInputFile1;
            var captureInputFile2;

            var galleryInputFile1; var galleryInputFile2; var galleryInputFile3;
            if (isUpload == 1) {
                galleryInputFile1 = document.getElementById('getgallery1');
            }
            else {
                captureInputFile = document.getElementById("capture1");

            }

            if (isUpload1 == 1) {
                galleryInputFile2 = document.getElementById('getgallery3');
            }
            else {
                captureInputFile1 = document.getElementById("capture3");
            }

            if (isUpload2 == 1) {
                galleryInputFile2 = document.getElementById('getgallery5');
            }
            else {
                captureInputFile2 = document.getElementById("capture5");
            }



            if (objValidationSummary.IsAllValid) {
            //if (objValidationSummary.IsAllValid && captureInputFile != 0 && captureInputFile1 != 0 && captureInputFile2 != 0) {
                cv_clearAllErrorLabelAndClass();
                var ContainerStuffingform = document.getElementById("ContainerStuffing");
                var lblGelPackets = $("#lblGelPackets").html();
                var lblFumType = $("#lblFumType").html();
                var formdata = new FormData();
                var elements = ContainerStuffingform.querySelectorAll("input[name],select[name],textarea[name]");
                elements.forEach(ele => {

                    formdata.append(ele.getAttribute("name"), ele.value);
                });
                //var querystring = $(ContainerStuffingform).serialize();

                if (ContainerStuffingId == 0) {
                    // querystring += "&ContainerStuffingId=" + ContainerStuffingId + "&mode=I";
                    formdata.append("ContainerStuffingId", ContainerStuffingId);
                    formdata.append("mode", "I");
                    formdata.append("lblGelPackets", lblGelPackets);
                    formdata.append("lblFumType", lblFumType);
                }

                else {
                    //querystring += "&ContainerStuffingId=" + ContainerStuffingId + "&mode=U";
                    formdata.append("ContainerStuffingId", ContainerStuffingId);
                    formdata.append("mode", "U");
                    formdata.append("lblGelPackets", lblGelPackets);
                    formdata.append("lblFumType", lblFumType);
                }
                if (isUpload == 1) {
                    if (galleryInputFile1.files.length != 0) {
                        formdata.append(galleryInputFile1.files[0].name, galleryInputFile1.files[0]);
                        formdata.append("isliner", 1);
                    }
                    else {
                        var src = $('#showimage1').prop('src');
                        formdata.append("LinerSrc", src);
                    }

                }
                else {
                    if (captureInputFile.files.length != 0) {
                        formdata.append(captureInputFile.files[0].name, captureInputFile.files[0]);
                        formdata.append("isliner", 1);
                    }
                    else {
                        var src = $('#showimage1').prop('src');
                        formdata.append("LinerSrc", src);
                    }
                }

                if (isUpload1 == 1) {
                    if (galleryInputFile2.files.length != 0) {
                        formdata.append(galleryInputFile2.files[0].name, galleryInputFile2.files[0]);
                        formdata.append("iscustom", 1);
                    }
                    else {
                        var src1 = $('#showimage3').prop('src');
                        formdata.append("CustomSrc", src1);
                    }
                }
                else {

                    if (captureInputFile1.files.length != 0) {
                        formdata.append(captureInputFile1.files[0].name, captureInputFile1.files[0]);
                        formdata.append("iscustom", 1);
                    }
                    else {
                        var src1 = $('#showimage3').prop('src');
                        formdata.append("CustomSrc", src1);
                    }
                }

                if (isUpload2 == 1) {
                    if (galleryInputFile3.files.length != 0) {
                        formdata.append(galleryInputFile3.files[0].name, galleryInputFile3.files[0]);
                        formdata.append("isfumi", 1);
                    }
                    else {
                        var src2 = $('#showimage5').prop('src');
                        formdata.append("FumigationSrc", src2);
                    }
                }
                else {

                    if (captureInputFile2.files.length != 0) {
                        formdata.append(captureInputFile2.files[0].name, captureInputFile2.files[0]);
                        formdata.append("isfumi", 1);
                    }
                    else {
                        var src2 = $('#showimage5').prop('src');
                        formdata.append("FumigationSrc", src2);
                    }

                }




                $.ajax({
                    url: "/RemoteUser/RemoteContainerStuffing_Save",
                    data: formdata,
                    method: "Post",
                    dataType: 'json',
                    contentType: false,
                    processData: false,
                    success: function (data) {
                        if (data.result == 1 || data.result == 2) {
                            toastr['success']("Saved successfully.");
                            $('#btnsave').html('Save');
                            $("#lblvalidate").html('');
                            $('#btnsave').attr('disabled', false);
                            setTimeout(function () {
                                window.location.href = "/RemoteUser/RemoteContainerStuffing_View";
                            }, 2000);
                        }
                        else {
                            $('#btnsave').html('Save');
                            $("#lblvalidate").html('');
                            $('#btnsave').attr('disabled', false);
                            toastr['error']("Something went wrong,Data not saved.");
                        }
                    },
                    error: function (data) {
                        alert(data.responseText);
                    }
                });

            }
            else {
                $('#btnsave').html('Save');
                $('#btnsave').attr('disabled', false);
                //if (captureInputFile == 0) {
                //    $("#lblerr1").html('*Required');
                //}
                //else {
                //    $("#lblerr1").html('')
                //}
                //if (captureInputFile1 == 0) {
                //    $("#lblerr").html('*Required');
                //}
                //else {
                //    $("#lblerr").html('');
                //}
                //if (captureInputFile2 == 0) {
                //    $("#lblerr2").html('*Required');
                //}
                //else {
                //    $("#lblerr2").html('');
                //}
            }
        }
        catch (err) {
            alert(err.message);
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

    //function resizeBase64Img(base64, width, height) {
    //    debugger;
    //    var canvas = document.getElementById("canvas");
    //    width = canvas.width ;
    //    height = canvas.height;
    //    var context = canvas.getContext("2d");
    //    var deferred = $.Deferred();
    //    $("<img/>").attr("src", "data:image/jpeg;base64," + base64).load(function () {
    //        context.scale(width / this.width, height / this.height);
    //        context.drawImage(this, 0, 0);
    //        deferred.resolve($("<img/>").attr("src", canvas.toDataURL()));
    //    });
    //    return deferred.promise();
    //}

    $scope.RemoteContainerStuffing_SaveWebCam = function (ContainerStuffingId) {

        $("#btnsave").attr('disabled', true);
        $("#btnsave").html('Saving...');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('ContainerStuffing');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        var captureInputFile1; var captureInputFile2; var captureInputFile3;
        var imagebase64data;
        var image;
        var image2;

        if (isclick == 1) {//for vechile photo

            if (isUpload == 1) {
                var CargoUnloadingform = document.getElementById("RemoteCargoUnloading");
                captureInputFile1 = document.getElementById('capture2');

            } else {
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
            captureInputFile1 = 0;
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
            var ContainerStuffingform = document.getElementById("ContainerStuffing");
            var lblGelPackets = $("#lblGelPackets").html();
            var lblFumType = $("#lblFumType").html();

            var formdata = new FormData();
            var elements = ContainerStuffingform.querySelectorAll("input[name],select[name],textarea[name]");
            elements.forEach(ele => {
                formdata.append(ele.getAttribute("name"), ele.value);
            });
            // var querystring = $(CargoArraivalform).serialize();

            if (ContainerStuffingId == 0) {
                //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=I";
                formdata.append("ContainerStuffingId", ContainerStuffingId);
                formdata.append("mode", "I");
                formdata.append("lblGelPackets", lblGelPackets);
                formdata.append("lblFumType", lblFumType);
            }

            else {
                //querystring += "&CargoArrivalId=" + CargoArrivalId + "&mode=U";
                formdata.append("ContainerStuffingId", ContainerStuffingId);
                formdata.append("mode", "U");
                formdata.append("lblGelPackets", lblGelPackets);
                formdata.append("lblFumType", lblFumType);
            }
            debugger;
            if (isUpload == 1) {
                if (captureInputFile1.files.length != 0) {
                    formdata.append(captureInputFile1.files[0].name, captureInputFile1.files[0]);
                    formdata.append("isliner", 1);
                }
                else {
                    var src = $('#showimage2').prop('src');
                    formdata.append("LinerImgSrc", src);
                }
            } else { formdata.append("LinerImgSrc", imagebase64data); }//container

            if (isUpload1 == 1) {
                if (captureInputFile2.files.length != 0) {
                    formdata.append(captureInputFile2.files[0].name, captureInputFile2.files[0]);
                    formdata.append("iscustom", 1);
                }
                else {
                    var src = $('#showimage4').prop('src');
                    formdata.append("CustomImgSrc", src);
                }
            } else { formdata.append("CustomImgSrc", image); }//cutomeliner

            if (isUpload2 == 1) {
                if (captureInputFile3.files.length != 0) {
                    formdata.append(captureInputFile3.files[0].name, captureInputFile3.files[0]);
                    formdata.append("isfumi", 1);
                }
                else {
                    var src = $('#showimage6').prop('src');
                    formdata.append("FumigationImgSrc", src);
                }
            } else { formdata.append("FumigationImgSrc", image1); }//fumigation

            formdata.append("isUpload", isUpload);
            formdata.append("isUpload1", isUpload1);
            formdata.append("isUpload2", isUpload2);

       


            $.ajax({
                url: "/RemoteUser/RemoteContainerStuffing_SaveWebCam",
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
                            window.location.href = "/RemoteUser/RemoteContainerStuffing_View";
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
            //if (imagebase64data == 0) {
            //    $("#lblerr1").html('*Required');
            //}
            //else {
            //    $("#lblerr1").html('')
            //}
            //if (image == 0) {
            //    $("#lblerr").html('*Required');
            //}
            //else {
            //    $("#lblerr").html('');
            //}
            //if (image2 == 0) {
            //    $("#lblerr2").html('*Required');
            //}
            //else {
            //    $("#lblerr2").html('');
            //}

        }
    }

});