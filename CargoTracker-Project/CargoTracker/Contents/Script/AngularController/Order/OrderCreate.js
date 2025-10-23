var app = angular.module("Lms", []);
var orderBrandId = 0;
var controller = app.controller("Ctrl", function ($scope, $http, $compile) {

    $scope.SaveOrder = function (orderId) {
        debugger;
        $('#btnsave').attr('disabled', true);
        $('#btnsave').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('frmorder');

        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            cv_clearAllErrorLabelAndClass();
            var frmorder = document.getElementById("frmorder");
            var querystring = $(frmorder).serialize();

            if (orderId == 0) {
                debugger;
                querystring += "&orderId=" + orderId + "&mode=I&InvoiceStatus=" + InvoiceStatus + "";
            }
            else {
                debugger;
                querystring += "&orderId=" + orderId + "&mode=U&InvoiceStatus=" + InvoiceStatus + "";
            }


            $.ajax({
                url: "/Order/SaveOrder",
                data: querystring,
                method: "POST",
                success: function (data) {
                    debugger;
                    console.log("SaveOrder Response:", data);
                    console.log("data.result:", data.result);
                    
                    if (data.result != 0) {
                        toastr['success']("Saved successfully,Please add brand details.");
                        $('#btnsave').html('Save');
                        // $('#btnsave').attr('disabled', false);
                        $("#btnAdd").attr('disabled', false);
                        if (orderId != 0)
                        {
                            $("#btnsave").attr('disabled', false);
                        }
                        
                        console.log("Redirecting to Order_View in 2 seconds...");
                        setTimeout(function () {
                            console.log("Executing redirect now...");
                            window.location.href = "/Order/Order_View";
                        }, 2000);
                    }
                    else if (data.result == 0)
                    {
                        toastr['error']("Invoice number already exits.");
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                    }
                    else {
                        $('#btnsave').html('Save');
                        $('#btnsave').attr('disabled', false);
                        toastr['error']("Something went wrong,Data not saved.");
                        $("#btnAdd").attr('disabled', true);
                    }
                }
            });

        }
        else {
            $('#btnsave').html('Save');
            $('#btnsave').attr('disabled', false);

        }
    }




    $scope.SaveBrandDetasils = function (eleSelector) {
        debugger;
        //var orderBrandId = 0;
        var tr;
        $('#btnsaveBrand').attr('disabled', true);
        $('#btnsaveBrand').html('Saving......');
        $("#closeit").removeClass('no-display');
        var Container = $("#containerCountT").val();
    
        var getstEle = document.getElementById('addBrandDetails');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        if (objValidationSummary.IsAllValid) {
            var querystring = serialize("#addBrandDetails");
            querystring += "&Totalbags=" + $("#lblbags").html() + "&OrderBrandsId=" + orderBrandId + "";

            //if ($("#btnsaveBrand").html() == "Update")
            //{

            //    orderBrandId = $("#addBrandDetails").attr("OrderBrandId");
            //    querystring += "&mode=U&Totalbags=" + $("#lblbags").html()+ "&OrderBrandsId=" + orderBrandId + "";
            //    tr = document.getElementById("myTable").querySelector("tr[orderbrandid='" + orderBrandId + "']");
            //}
            //else
            //{
            //    querystring += "&mode=I&Totalbags=" + $("#lblbags").html() + "&OrderBrandsId=" + orderBrandId + "";

            //}


            $.ajax({
                url: "/Order/SaveBrandDetasils",
                data: querystring,
                method: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1) {
                        debugger;
                        toastr['success']("Saved successfully.");
                        $('#btnsaveBrand').html('Save');
                        $('#btnsaveBrand').attr('disabled', false);
                        $('#ddlvariety').val('').trigger('chosen:updated');
                        $('#ddlbrand').val('').trigger('chosen:updated');
                        $("#perbag").val('');
                        $("#orderqty").val('');
                        $("#lblbags").html('');
                        $("#containerCountT").val('');
                        $("#addBrandDetails").modal('hide');
                        $("#lbltotalContainer").html(data.totalContainer);


                        var newAdded = data.list[data.list.length - 1];

                        var lastTr = $('<tr orderbrandid=' + newAdded.OrderBrandsId + '>' +

                                     '<td class="text-left">' + newAdded.VarietyName + '</td>' +
                                      '<td class="text-left">' + newAdded.BrandName + '</td>' +
                                     '<td>' + newAdded.PerBagQty + '</td>' +
                                     '<td>' + newAdded.OrderQty + '</td>' +
                                     '<td>' + newAdded.AllocatedQty + '</td>' +
                                     '<td><a href="#" data-toggle="modal" data-target="#containerCount" title="Edit Brand Wise Container" ng-click="GetBrandwiseContainer(' + newAdded.OrderBrandsId + ')">' + newAdded.ContainerCount + '</a></td>' +
                                     '<td><a href="#" data-toggle="modal" data-target="#addBrandDetails" title="Edit Brand Details" ng-click="EditOrderBrand(' + newAdded.OrderBrandsId + ')"><i class="fa fa-edit"></i></a>||<a href="#" class="deleteButton" title="Delete" ng-click="showConfirmBox(' + newAdded.OrderBrandsId + ')"><i class="fa fa-trash"></i></a></a></td>' +
                                     '</tr>');

                        table.destroy();

                        // $('#myTable').find("tbody").prepend(lastTr);
                        lastTr.prependTo($('#myTable').find("tbody"));//.prepend(lastTr);
                        $("html").scrollTop(0);



                        table = $('#myTable').DataTable({
                            /*'ajax': 'https://api.myjson.com/bins/1us28',*/

                            'select': {
                                'style': 'multi'
                            },
                            'order': [[1, 'asc']],
                            "bPaginate": true,
                            "bLengthChange": false,
                            "bFilter": true,
                            "bInfo": true,
                            "bAutoWidth": false
                        });
                        $compile($('#myTable').find("tbody"))($scope);


                    }
                    else if (data.result == 2) {
                        debugger;
                        toastr['success']("Saved successfully.");
                        $('#btnsaveBrand').html('Update');
                        $('#btnsaveBrand').attr('disabled', false);
                        var newAdded = data.list[data.list.length - 1];
                        tr = document.getElementById("myTable").querySelector("tr[orderbrandid='" + orderBrandId + "']");

                        tr.children[5].querySelector("a").innerText = newAdded.ContainerCount;
                        tr.children[4].innerText = newAdded.AllocatedQty;
                        tr.children[3].innerText = newAdded.OrderQty;
                        tr.children[2].innerText = newAdded.PerBagQty;
                        tr.children[1].innerText = newAdded.BrandName;
                        tr.children[0].innerText = newAdded.VarietyName;

                        $("#addBrandDetails").modal('hide');
                    }

                    else {
                        $("#addBrandDetails").modal('hide');
                        $('#btnsaveBrand').html('Save');
                        $('#btnsaveBrand').attr('disabled', false);

                        toastr['error']("Something went wrong,Data not saved.");
                    }
                    updateTotal();
                }
            });
        }
        else {
           // $("#addBrandDetails").modal('hide');
            $('#btnsaveBrand').html('Update');
            $('#btnsaveBrand').attr('disabled', false);
        }




    }
    $scope.SaveOrderContainer = function () {
        debugger;
        $('#btnsaveOrderContainer').attr('disabled', true);
        $('#btnsaveOrderContainer').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('totalcontainer');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        var data = $("#myTable2 input").toArray();
        var rowNo = data.length / 3;
        fn_hideAllErrorLabel(data);
        var modalEle = $(event.target.closest(".modal"));
        var valResult = validateOrderContainerAll();
        if (valResult)//(objValidationSummary.IsAllValid) {
        {
            var arrTr = $("#myTable2 tr").toArray(), arrInput = [];
            arrTr.forEach(tr => {
                var isAllFilled = true, inputs = $(tr).find("input").toArray();
                if (inputs.length && inputs[0].value.trim() == "")
                    isAllFilled = false;
                //inputs.forEach(i => {
                //    if (i.value.trim() == "") {
                //    isAllFilled = false;
                //    }
                //})
                if (isAllFilled)
                    arrInput = arrInput.concat(inputs);
            });
            var querystring = serializeSelectedElements(arrInput);// serialize("#totalcontainer");

            if ($("#btnsaveOrderContainer").html() == "Update") {
                querystring += "&mode=U&Count=" + rowNo + "";
            }
            else {
                querystring += "&mode=I&Count=" + rowNo + "";
            }



            $.ajax({
                url: "/Order/SaveOrderContainer",
                data: querystring,
                method: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2) {

                        toastr['success']("Saved successfully.");
                        $('#btnsaveOrderContainer').html('Update');
                        $('#btnsaveOrderContainer').attr('disabled', false);

                    }
                    else {
                        $('#btnsaveOrderContainer').html('Update');
                        $('#btnsaveOrderContainer').attr('disabled', false);
                        toastr['error']("Something went wrong,Data not saved.");
                    }
                    modalEle.modal("hide");
                }
            });
        }
        else {
            $('#btnsaveOrderContainer').html('Update');
            $('#btnsaveOrderContainer').attr('disabled', false);
        }

    }



    $scope.SavebranwiseContainer = function () {
        debugger;
        $('#btnsavebranwiseContainer').attr('disabled', true);
        $('#btnsavebranwiseContainer').html('Saving......');
        $("#closeit").removeClass('no-display');
        var getstEle = document.getElementById('containerCount');
        var objValidationSummary = cv_getValidationSummary(getstEle);
        var data = $("#myTable3 input").toArray();
        var rowNo = data.length / 3;
        if (objValidationSummary.IsAllValid && $(".errorLabel").is(":visible") == false && rowNo!=0) {

            var brandid = +$("#containerCount").attr("brandId");
            var varietyid = +$("#containerCount").attr("varietyId");

            var selectedRows = $("#myTable3 tbody tr");//.filter((i, j) => $(j).find("input[type='checkbox']").prop("checked") == true);
            var queryString = "";
            for (var i = 0; i < selectedRows.length; i++) {
                var checked = selectedRows[i].children[0].querySelector("input[type='checkbox']").checked;
                checked = checked ? 1 : 0;
                var label = selectedRows[i].children[1].querySelector("label");
                var orderbrandconid = selectedRows[i].children[1].querySelector("input");
                var bag = selectedRows[i].children[2].querySelector("input");
                queryString += label.getAttribute("name") + "=" + label.innerHTML + "&" + bag.getAttribute("name") + "=" +( bag.value ? bag.value:0)  + "&" + orderbrandconid.getAttribute("name") + "=" + orderbrandconid.value + "&" + "isChecked_" + label.getAttribute("name").split("_")[1] + "=" + checked + "&"
            }
            queryString = queryString.substring(0, queryString.length - 1);


            if ($("#btnsavebranwiseContainer").html() == "Update") {
                queryString += "&mode=U&brandid=" + brandid + "&varietyid=" + varietyid + "&Count=" + selectedRows.length + "";
            }
            else {
                queryString += "&mode=I&brandid=" + brandid + "&varietyid=" + varietyid + "&Count=" + selectedRows.length + "";
            }



            $.ajax({
                url: "/Order/SavebrandwiseContainer",
                data: queryString,
                method: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1 || data.result == 2) {
                        toastr['success']("Saved successfully.");
                        $('#btnsavebranwiseContainer').html('Save');
                        $('#btnsavebranwiseContainer').attr('disabled', false);
                        $("#containerCount").modal('hide');
                    }
                    else {
                        toastr['error']("Something went wrong,Data not saved.");
                        $('#btnsavebranwiseContainer').html('Save');
                        $('#btnsavebranwiseContainer').attr('disabled', false);
                        $("#containerCount").modal('hide');
                    }
                }
            });
        }
        else {
            $("#containerCount").modal('hide');
            $('#btnsavebranwiseContainer').html('Save');
            $('#btnsavebranwiseContainer').attr('disabled', false);
        }

    }

    $scope.GetBrandwiseContainer = function (id) {
        debugger;
        // table3.destroy();
        var Trs = '';
        $.ajax({
            url: "/Order/GetBrandwiseContainer",
            data: { id: id },
            method: "Post",
            success: function (data) {
                debugger;

                var brandinfo = data.orderBrandlist[0];
                var Containerinfo = data.orderContainerList;

                $("#containerCount").attr("brandId", brandinfo.brandid);
                $("#containerCount").attr("varietyId", brandinfo.varietyid);

                $("#lblbrandName").html(brandinfo.BrandName);
                $("#lblperbagKG").html(brandinfo.PerBagQty);
                $("#lblorderQtyMTS").html(brandinfo.OrderQty);
                $("#lbltotalbags").html(brandinfo.allocatedqty);
                $("#lblbrandcontainer").html(brandinfo.ContainerCount);

                //add container rows
                var Count = Containerinfo[0].TotalContainer;
                var bags = Math.round(brandinfo.allocatedqty / Count);


                for (var i = 0; i < Containerinfo.length; i++) {
                    if (Containerinfo[i].Ischecked == 1) {
                        if (Containerinfo[i].bagscount != 0) {
                            Trs += '<tr style="background-color: #D3D3D3;">' +
                             '<td class="text-left"><label class="container-check"><input type="checkbox" class="chkme" checked name="chkConatiner_' + i + '" id="chkConatiner_' + i + '" ><span class="checkmark"></span></label></td>' +
                         '<td class="text-left"><label id="lblConNumber_' + i + '" name="lblConNumber_' + i + '">' + Containerinfo[i].ContainerNumber + '</label><input type="hidden" name="orderbrandcontainerId_' + i + '" value="' + Containerinfo[i].orderbrandcontainerid + '" orderContainerId="' + Containerinfo[i].orderContainerId + '"></td>' +
                         '<td> <input type="text" onkeypress="return restrictNonNumber(event)" intLen="5"  name="bags_' + i + '" class="form-control"  value="' + Containerinfo[i].bagscount + '" ></td>' +
                         '</tr>';
                        }
                        else {
                            Trs += '<tr>' +
                            '<td class="text-left"><label class="container-check"><input type="checkbox" class="chkme" checked name="chkConatiner_' + i + '" id="chkConatiner_' + i + '" ><span class="checkmark"></span></label></td>' +
                        '<td class="text-left"><label id="lblConNumber_' + i + '" name="lblConNumber_' + i + '">' + Containerinfo[i].ContainerNumber + '</label><input type="hidden" name="orderbrandcontainerId_' + i + '" value="' + Containerinfo[i].orderbrandcontainerid + '" orderContainerId="' + Containerinfo[i].orderContainerId + '"></td>' +
                        '<td> <input type="text" onkeypress="return restrictNonNumber(event)" intLen="5" name="bags_' + i + '" class="form-control" value="' + Containerinfo[i].bagscount + '"  ></td>' +
                        '</tr>';
                        }

                    }
                    else {

                        if (Containerinfo[i].bagscount != 0) {
                            Trs += '<tr style="background-color: #D3D3D3;">' +
                            '<td class="text-left"><label class="container-check"><input type="checkbox" class="chkme"  name="chkConatiner_' + i + '" id="chkConatiner_' + i + '" ><span class="checkmark"></span></label></td>' +
                        '<td class="text-left"><label id="lblConNumber_' + i + '" name="lblConNumber_' + i + '">' + Containerinfo[i].ContainerNumber + '</label><input type="hidden" name="orderbrandcontainerId_' + i + '" value="' + Containerinfo[i].orderbrandcontainerid + '" orderContainerId="' + Containerinfo[i].orderContainerId + '"></td>' +
                        '<td> <input type="text" onkeypress="return restrictNonNumber(event)" intLen="5" name="bags_' + i + '" class="form-control"  ></td>' +
                        '</tr>';
                        }
                        else {
                            Trs += '<tr>' +
                                   '<td class="text-left"><label class="container-check"><input type="checkbox" class="chkme"  name="chkConatiner_' + i + '" id="chkConatiner_' + i + '" ><span class="checkmark"></span></label></td>' +
                               '<td class="text-left"><label id="lblConNumber_' + i + '" name="lblConNumber_' + i + '">' + Containerinfo[i].ContainerNumber + '</label><input type="hidden" name="orderbrandcontainerId_' + i + '" value="0"></td>' +
                               '<td> <input type="text" onkeypress="return restrictNonNumber(event)" intLen="5" name="bags_' + i + '" class="form-control"  ></td>' +
                               '</tr>';
                        }



                    }

                }
                table3.destroy();
                $('#myTable3').find("tbody").html("");
                $('#myTable3').find("tbody").append(Trs);
                $("html").scrollTop(0);
                table3 = $('#myTable3').DataTable({
                    /*'ajax': 'https://api.myjson.com/bins/1us28',*/

                    'select': {
                        'style': 'multi'
                    },
                    'order': [[1, 'asc']],
                    "bPaginate": false,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bInfo": false,
                    "bAutoWidth": false
                });

                debugger;
                var arrTd = $("#myTable3 tbody td");
                var allCheckBoxes = arrTd.find("input[type='checkbox']").prop("checked", false).toArray();
                for (var i = 0; i < data.bindingList.length; i++) {
                    for (var j = 0; j < data.orderContainerList.length; j++) {
                        if (data.orderContainerList[j].orderbrandcontainerid != "0") {
                            if (data.bindingList[i].OrderContainerID == data.orderContainerList[j].orderContainerId && data.orderContainerList[j].Ischecked == "1" && (+data.orderContainerList[j].bagscount) > 0) {
                                var tr = arrTd.find("input[type='hidden'][orderContainerId='" + data.bindingList[i].OrderContainerID + "']").closest("tr");
                                var checkbox = tr.find("input[type='checkbox']");
                                checkbox.prop("checked", true);
                                //   tr.css("backgroundColor", "#D3D3D3");
                                allCheckBoxes.splice(allCheckBoxes.indexOf(checkbox[0]), 1);
                                break;
                            }
                        }

                    }
                }
                allCheckBoxes.forEach(chk => {
                    chk.closest("tr").children[2].querySelector("input").value = "";
                    //   chk.closest("tr").style.backgroundColor = "";
                });
                arrTd.closest("tr").css("backgroundColor", "");
                var colors = ["#FFFDE7", "#FFE0B2", "#4dd0e1"];
                for (var i = 0; i < data.orderContainerList.length; i++)
                {
                    var tr = arrTd.find("input[type='hidden'][value='" + data.orderContainerList[i].orderbrandcontainerid + "']").closest("tr");
                    if (tr.length)
                    {
                        var allocatedCount =  data.orderContainerList[i].allocatedCount;
                        allocatedCount = allocatedCount > 1 ? 2 : allocatedCount;
                        tr.css("backgroundColor", colors[allocatedCount]);
                    }
                }
              
            }

        });

    }

    $scope.AddRow = function (U) {
        debugger;
        var Trs = '';
        var isupdate = U;
        var e = document.getElementById("ddlshipper");
        var strShipper = e.options[e.selectedIndex].text;
        var count = $("#lbltotalContainer").html();
        // $('#myTable2').dataTable().fnClearTable();
        var data = $("#myTable2 input").toArray();
        var rowNo = data.length / 4;
        if (rowNo > count) {
            $('#myTable2').dataTable().fnClearTable();
        }
        if (isupdate != 1) {
            debugger;
            $("#lblRefNo").html($("#refvalue").html());
            $("#lblInvoice").html($("#shipInvoiceNo").val());
            $("#lblshipperName").html(strShipper);



            if (rowNo != count) {
                for (var i = 0; i < count; i++) {
                    Trs += '<tr>' +
                    '<td class="text-left"><input type="text" maxlength="20" name="ContainerName_' + i + '" id="ContainerName_' + i + '" class="form-control"><input type="hidden" name="ordercontainerId_' + i + '" value="0"></td>' +
                     //'<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value=""></td>' +
                    '<td class="text-left"><input type="text" maxlength="10" name="LinerSeal_' + i + '" id="LinerSeal_' + i + '" class="form-control"> </td>' +
                     '<td class="text-left"><input type="text" maxlength="10" name="CustomSeal_' + i + '" id="CustomSeal_' + i + '" class="form-control"> </td>' +
                      '<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value=""></td>' +
                     //'<td><a href="#" class="deleteButton" title="Delete" ng-click="DeleteContainerDetails(0)"><i class="fa fa-trash"></i></a></td>' +
                     '<td></td>'
                    '</tr>';
                }




                $('#myTable2').DataTable().destroy();

                // $('#myTable').find("tbody").prepend(lastTr);
                //Trs.append($('#myTable2').find("tbody"));//.prepend(lastTr);

                $('#myTable2').find("tbody").html(Trs);


                table2 = $('#myTable2').DataTable({
                    /*'ajax': 'https://api.myjson.com/bins/1us28',*/

                    'select': {
                        'style': 'multi'
                    },
                    'order': [[1, 'asc']],
                    "bPaginate": false,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bInfo": false,
                    "bAutoWidth": false
                });
                $compile($('#myTable2').find("tbody"))($scope);
            }
            $("#totalcontainer").modal("show");
        }
        else {


            $("#btnsaveOrderContainer").html('Update');
            debugger;
            //get container seal data
            $.ajax({
                url: "/Order/GetOrderContainer_ById",
                data: {},
                method: "Post",
                success: function (data) {
                    debugger;
                    var ContInfo = data.list;
                    var remRow = count - ContInfo.length;



                    if (rowNo != ContInfo.length) {
                        for (var i = 0; i < ContInfo.length; i++) {
                            if (count >= ContInfo.length) {
                                Trs += '<tr ordercontainerId=' + ContInfo[i].ordercontainerId + '>' +
                                '<td class="text-left"><input type="text" maxlength="20" name="ContainerName_' + i + '" id="ContainerName_' + i + '" class="form-control ContainerNumber" value="' + ContInfo[i].ContainerNumber + '"><input type="hidden" name="ordercontainerId_' + i + '" value="' + ContInfo[i].ordercontainerId + '"></td>' +

                                //'<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value="' + ContInfo[i].Date + '"></td>' +
                                '<td class="text-left"><input type="text" maxlength="10" name="LinerSeal_' + i + '" id="LinerSeal_' + i + '" class="form-control LinerSeal" value="' + ContInfo[i].LinerSeal + '"></td>' +
                                 '<td class="text-left"><input type="text" maxlength="10" name="CustomSeal_' + i + '" id="CustomSeal_' + i + '" class="form-control CustomSeal" value="' + ContInfo[i].CustomSeal + '"></td>' +
                                 '<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value="' + ContInfo[i].Date + '"></td>' +

                                    '<td style="display:none;"><a href="#" class="deleteButton disme" title="Delete" ng-click="showConfirmBox1(' + ContInfo[i].ordercontainerId + ')"><i class="fa fa-trash"></i></a></td>' +
                                    '</tr>';
                            }
                            else {
                                Trs += '<tr ordercontainerId=' + ContInfo[i].ordercontainerId + '>' +
                           '<td class="text-left"><input type="text" maxlength="20" name="ContainerName_' + i + '" id="ContainerName_' + i + '" class="form-control ContainerNumber" value="' + ContInfo[i].ContainerNumber + '"><input type="hidden" name="ordercontainerId_' + i + '" value="' + ContInfo[i].ordercontainerId + '"></td>' +

                            //'<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value="' + ContInfo[i].Date + '"></td>' +
                           '<td class="text-left"><input type="text" maxlength="10" name="LinerSeal_' + i + '" id="LinerSeal_' + i + '" class="form-control LinerSeal" value="' + ContInfo[i].LinerSeal + '"></td>' +
                            '<td class="text-left"><input type="text" maxlength="10" name="CustomSeal_' + i + '" id="CustomSeal_' + i + '" class="form-control CustomSeal" value="' + ContInfo[i].CustomSeal + '"></td>' +
                            '<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value="' + ContInfo[i].Date + '"></td>' +
                               '<td><a href="#" class="deleteButton" disabled title="Delete" ng-click="showConfirmBox1(' + ContInfo[i].ordercontainerId + ')"><i class="fa fa-trash"></i></a></td>' +
                               '</tr>';
                                '<td><a href="#" class="deleteButton" title="Delete" ng-click="showConfirmBox1(' + ContInfo[i].ordercontainerId + ')"><i class="fa fa-trash"></i></a></td>' +
                           '</tr>';
                            }

                        }
                        for (var j = remRow + 1; j <= remRow + remRow; j++, i++) {
                            Trs += '<tr>' +
               '<td class="text-left"><input type="text" maxlength="20" name="ContainerName_' + i + '" id="ContainerName_' + i + '" class="form-control ContainerNumber"><input type="hidden" name="ordercontainerId_' + i + '" value="0"></td>' +

                //'<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value=""></td>' +
               '<td class="text-left"><input type="text" maxlength="10" name="LinerSeal_' + i + '" id="LinerSeal_' + i + '" class="form-control LinerSeal"> </td>' +
                '<td class="text-left"><input type="text" maxlength="10" name="CustomSeal_' + i + '" id="CustomSeal_' + i + '" class="form-control CustomSeal"> </td>' +
                 '<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value=""></td>' +
               //'<td><a href="#" class="deleteButton" title="Delete" ng-click="DeleteContainerDetails(0)"><i class="fa fa-trash"></i></a></td>' +
                '<td></td>' +
               '</tr>';
                        }



                        $('#myTable2').DataTable().destroy();

                        // $('#myTable').find("tbody").prepend(lastTr);
                        //Trs.append($('#myTable2').find("tbody"));//.prepend(lastTr);

                        $('#myTable2').find("tbody").html(Trs);

                        table2 = $('#myTable2').DataTable({
                            /*'ajax': 'https://api.myjson.com/bins/1us28',*/

                            'select': {
                                'style': 'multi'
                            },
                            'order': [[1, 'asc']],
                            "bPaginate": false,
                            "bLengthChange": false,
                            "bFilter": false,
                            "bInfo": false,
                            "bAutoWidth": false
                        });
                        $compile($('#myTable2').find("tbody"))($scope);
                    }
                    else {
                        var rowss = $("#lbltotalContainer").html();
                        for (var i = 0; i < rowss; i++) {
                            Trs += '<tr>' +
               '<td class="text-left"><input type="text" maxlength="20" name="ContainerName_' + i + '" id="ContainerName_' + i + '" class="form-control ContainerName"><input type="hidden" name="ordercontainerId_' + i + '" value="0"></td>' +
                 //'<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value=""></td>' +
               '<td class="text-left"><input type="text" maxlength="10" name="LinerSeal_' + i + '" id="LinerSeal_' + i + '" class="form-control LinerSeal"> </td>' +
                '<td class="text-left"><input type="text" maxlength="10" name="CustomSeal_' + i + '" id="CustomSeal_' + i + '" class="form-control CustomSeal"> </td>' +
                 '<td><input type="text" readonly="true" name="ContainerDetailsDate_' + i + '" id="ContainerDetailsDate_' + i + '" class="form-control date-picker hasDatepicker" placeholder="Select Date..." cv-validations="" value=""></td>' +
               '<td></td>' +
               '</tr>';
                        }
                        $('#myTable2').DataTable().destroy();

                        // $('#myTable').find("tbody").prepend(lastTr);
                        //Trs.append($('#myTable2').find("tbody"));//.prepend(lastTr);

                        $('#myTable2').find("tbody").html(Trs);


                        table2 = $('#myTable2').DataTable({
                            /*'ajax': 'https://api.myjson.com/bins/1us28',*/

                            'select': {
                                'style': 'multi'
                            },
                            'order': [[1, 'asc']],
                            "bPaginate": false,
                            "bLengthChange": false,
                            "bFilter": false,
                            "bInfo": false,
                            "bAutoWidth": false
                        });
                        $compile($('#myTable2').find("tbody"))($scope);
                    }

                    for (var i = 0; i < ContInfo.length; i++) {
                        $("#ContainerName_" + i + "").val(ContInfo[i].ContainerNumber);
                        //$("#ContainerDetailsDate_" + i + "").val(ContInfo[i].Date);
                        $("#LinerSeal_" + i + "").val(ContInfo[i].LinerSeal);
                        $("#CustomSeal_" + i + "").val(ContInfo[i].CustomSeal);
                        $("#ContainerDetailsDate_" + i + "").val(ContInfo[i].Date);
                    }
                    $("#totalcontainer").modal("show");
                }
            });
        }





    }


    $scope.DeleteContainerDetails = function (id) {
        debugger;
        var tr = document.getElementById("myTable2").querySelector("tr[ordercontainerid='" + id + "']");
        var TotalContainer = $("#lbltotalContainer").html(), modelEle = event.target.closest(".modal");
        $.ajax({
            url: "/Order/DeleteContainerBy_Id",
            data: { id: id },
            method: "Post",
            success: function (data) {
                debugger;
                if (data.result == 1) {
                    $("#myTable2").DataTable().destroy();
                    toastr['success']("Deleted successfully.");
                    document.getElementById("myTable2").querySelector("tr[ordercontainerid='" + id + "']").remove();
                    $("#lbltotalContainer").html(data.totalContainer);
                    var contavalue = tr.children[3].innerText.trim();
                    $("#lbltotalContainer").html(TotalContainer - contavalue);

                    table2 = $('#myTable2').DataTable({
                    /*'ajax': 'https://api.myjson.com/bins/1us28',*/

                    'select': {
                        'style': 'multi'
                    },
                    'order': [[1, 'asc']],
                    "bPaginate": false,
                    "bLengthChange": false,
                    "bFilter": false,
                    "bInfo": false,
                    "bAutoWidth": false
                });
                    modelEle.remove();
                }
                else {
                    toastr['error']("Something went wrong,Data not deleted.");
                    modelEle.remove();
                }
                
                enableOrDisableContainer();
            }
        });
    }
    function enableOrDisableContainer() {
        var maxContainer = $("#lbltotalContainer").html();
        if (maxContainer) {
            var containerRows = document.querySelectorAll("#myTable2 tbody tr");
            var currContainerCount = containerRows.length;
            if (maxContainer >= currContainerCount) {
                containerRows.forEach(tr => {
                    tr.querySelector("a.deleteButton").classList.add("disme");
                });
            }
            else {
                containerRows.forEach(tr => {
                    tr.querySelector("a.deleteButton").classList.remove("disme");
                });
            }
        }
    }

    $scope.EditOrderBrand = function (id,orderid,shipperid) {
        fn_hideAllErrorLabel($("[cv-validations]"));
        orderBrandId = id;
        resetBrand();
        debugger;
        $.ajax({
            url: "/Order/GetOrderBrandBy_Id",
            data: { id: id, orderid: orderid, shipperid: shipperid },
            method: "Post",
            success: function (data) {
                debugger;
                $("#btnsaveBrand").html('Update');
                $("#perbag").val(data.list[0].perBagQty);
                $("#orderqty").val(data.list[0].OrderQty);
                $("#lblbags").html(data.list[0].AllocatedQty);
                $("#containerCountT").val(data.list[0].ContainerCount);
                // orderBrandId = $('#addBrandDetails').attr('orderbrandid');
                //   orderBrandId = $("#addBrandDetails").attr("OrderBrandId", id);
                setTimeout(function () {
                    debugger;
                    $("[name=ddlvariety]").chosen().val(data.list[0].Varietyid);
                    $("[name=ddlbrand]").chosen().val(data.list[0].BrandId);

                    $("[name=ddlvariety]").trigger("chosen:updated");
                    $("[name=ddlbrand]").trigger("chosen:updated");
                    stopChangeEvent = false;

                    if (data.list[0].isArrival == 1)//disable ddl brand variety
                    {
                        $('#ddlvariety').prop('disabled', true).trigger("chosen:updated");
                        $('#ddlbrand').prop('disabled', true).trigger("chosen:updated");
                    }
                }, 2000);
               

            }
        });
    }


    $scope.showConfirmBox = function (a) {
        debugger;
        var customObj = {
            Title: "Confirm",
            Message: "This will delete the selected brand details",
            Buttons: ["Proceed", "Cancel"],
            CallBacks: [function () { deleteOrderBrand(a) }, cancel]

        };
        showDialogBox(customObj);
    }

    $scope.showConfirmBox1 = function (a) {
        debugger;
        var customObj = {
            Title: "Confirm",
            Message: "This will delete the selected container details ",
            Buttons: ["Proceed", "Cancel"],
            CallBacks: [function () { $scope.DeleteContainerDetails(a) }, cancel]

        };
        showDialogBox(customObj);
    }

    function deleteOrderBrand(id) {
        debugger;
        modelEle = event.target.closest(".modal");
        var tr = document.getElementById("myTable").querySelector("tr[orderbrandid='" + id + "']");
        var TotalContainer = $("#lbltotalContainer").html();
        $http({
            method: 'Post',
            async: false,
            url: '/Order/DeleteOrderBrand',
            params: { id: id }
        }).then(function (data) {
            debugger;
            if (data.data.result == 1) {
                toastr['success']("Deleted successfully.");
                document.getElementById("myTable").querySelector("tr[orderbrandid='" + id + "']").remove();
                $("#lbltotalContainer").html(data.totalContainer);
                var contavalue = tr.children[5].innerText.trim();
                $("#lbltotalContainer").html(TotalContainer - contavalue);
                modelEle.remove();
            }
            else {
                toastr['error']("Something went wrong,Data not deleted.");
                modelEle.remove();
            }
        }
        );
    }


    function cancel() {
        modelEle = event.target.closest(".modal");
        modelEle.remove();

    }

});



$(document).on("paste", "#myTable2 tbody td input", function () {
    debugger;

    var target = event.target, td = target.closest("td");
    var pastedText = event.clipboardData.getData("text"), arrTd = [];
    if (td) {
        applyClipboardDataToTable(pastedText, td, function (tdEle, value) {
            var inputEle = tdEle.querySelector("input");
            if (inputEle) {
                var maxlen = inputEle.getAttribute("maxlength");
                if (maxlen) {
                    maxlen = +maxlen;
                    inputEle.value = value.substring(0, maxlen);
                    if (value.length > maxlen)
                        fn_showErrorLabel(inputEle, "Maximum Length: " + maxlen);
                    //else
                    //    validateOrderContainer(td.closest("tr"));
                }
                else inputEle.value = value;
                $(inputEle).trigger("input");
            }
        }, function () {

        });
    }

    event.preventDefault();
    
});

$(document).on("input", "#myTable2 tbody td input", function (e) {
    debugger
    var maxLen = e.target.getAttribute("maxlength"), value = e.target.value;
    if (maxLen) {
        maxLen = parseInt(maxLen);
        if (value.length > maxLen) {
            fn_showErrorLabel(e.target, "Maximum Length: " + maxLen);
            if (value.length > maxLen)
                return e.preventDefault();
        }
        else {
            fn_hideErrorLabel(e.target);
            var tr = e.target.closest("tr");
            validateOrderContainer(tr);
        }
    }
    else {
        fn_hideErrorLabel(e.target);
        var tr = e.target.closest("tr");
        validateOrderContainer(tr);

    }

    var dupInputs = e.target.closest("table").querySelectorAll("input[dupInpId='" + e.target.id + "']");
    debugger
    if (dupInputs.length) {
        dupInputs.forEach(i => validateOrderContainer(i.closest("tr")));
    }
    event.preventDefault();
    event.stopPropagation();
});
function checkLength(value, maxLen) {
    var res = true;
    if (value && maxLen)
        res = value.length <= maxLen;
    return res;
}
function validateOrderContainerAll() {
    var validationResult = true;
    var tableEle = document.getElementById("myTable2");
    var rows = tableEle.rows, len = rows.length, inputs, empInputs, firstInput, isAllInputsEmpty = true;
    var notEmptyOrderInputs = [];
    for (var i = 1; i < len; i++) {
        var res = validateOrderContainer(rows[i]);
        if (!res)
            validationResult = false;
        inputs = $(rows[i]).find("input:not([type='hidden'])").toArray()
        if (firstInput == undefined)
            firstInput = inputs[0];
        inputs = inputs.filter(inp => inp.value.trim() != "");
        if (inputs.length)
            isAllInputsEmpty = false;
    }
    if (isAllInputsEmpty) {
        fn_showErrorLabel(firstInput, "*Required");
        validationResult = false;
    }
    return validationResult;
}
function validateOrderContainer(tr) {
    var validationResult = true;
    var tableEle = document.getElementById("myTable2");
    var rows = tableEle.querySelectorAll("tbody tr"), len = rows.length, row;
    var inputs = $(tr).find("input:not([type='hidden'],.hasDatepicker)").toArray(), inputDates = $(tr).find("input.hasDatepicker").toArray();
    var empInputs = [], dupInputs = [], invalidDates = [], firstInputVal = inputs[0].value;
    for (var k = 0; k < inputs.length; k++) {
        //if (inputs[k].value.trim() == "")
        //    empInputs.push(inputs[k]);
        if (k != 0 && firstInputVal == "" && inputs[k].value)
            empInputs.push(inputs[0]);
        else {
            for (var i = 0; i < len; i++) {
                row = rows[i];
                if (row != tr) {
                    var inputs2 = $(row).find("input:not([type='hidden'],.hasDatepicker)").toArray();
                    for (var l = 0; l < inputs2.length; l++) {
                        if (inputs[l].value.trim() && inputs[l].value == inputs2[l].value) {
                            dupInputs.push(inputs[l]);
                            inputs[l].setAttribute("dupInpId", inputs2[l].id);
                            break;
                        }
                    }
                }
            }
        }
    }
    for (var k = 0; k < inputDates.length; k++)
    {
        if (inputDates[k].value.trim())
        {
            var result = validateDate(inputDates[k].value);
            if (result.Result) {
                inputDates[k].value = result.Date;
                fn_hideErrorLabel(inputDates[k]);
            }
            else {
                invalidDates.push(inputDates[k]);
                // inputDates[k].value = "";
            }
        }
    }
    if (empInputs.length) {
        if (empInputs.length < inputs.length) {
            validationResult = false;
            for (var k = 0; k < empInputs.length; k++)
                fn_showErrorLabel(empInputs[k], "*Required");
        }
        else
            for (var k = 0; k < empInputs.length; k++)
                fn_hideErrorLabel(empInputs[k]);
    }
    if (dupInputs.length) {
        validationResult = false;
        for (var k = 0; k < dupInputs.length; k++)
            fn_showErrorLabel(dupInputs[k], "*Duplicate Value");
    }
    if (invalidDates.length) {
        validationResult = false;
        for (var k = 0; k < invalidDates.length; k++)
            fn_showErrorLabel(invalidDates[k], "*Invalid format");
    }
    inputs = inputs.filter(i => !empInputs.includes(i) && !dupInputs.includes(i));
    for (var k = 0; k < inputs.length; k++) {
        fn_hideErrorLabel(inputs[k]);
    }
    return validationResult;
}

//function validateOrderContainer(tr) {
//    var validationResult = true;
//    var tableEle = document.getElementById("myTable2");
//    var rows = tableEle.querySelectorAll("tbody tr"), len = rows.length, row;
//    var inputs = $(tr).find("input:not([type='hidden'])").toArray();
//    var empInputs = [], dupInputs = [];
//    for (var k = 0; k < inputs.length; k++) {
//        if (inputs[k].value.trim() == "")
//            empInputs.push(inputs[k]);
//        else {
//            for (var i = 0; i < len; i++) {
//                row = rows[i];
//                if (row != tr) {
//                    var inputs2 = row.querySelectorAll("input:not([type='hidden'])");
//                    for (var l = 0; l < inputs2.length; l++) {
//                        if (inputs[l].value.trim() && inputs[l].value == inputs2[l].value) {
//                            dupInputs.push(inputs[l]);
//                            inputs[l].setAttribute("dupInpId", inputs2[l].id);
//                            break;
//                        }
//                    }
//                }
//            }

//        }
//    }
//    if (empInputs.length) {
//        if (empInputs.length < inputs.length) {
//            validationResult = false;
//            for (var k = 0; k < empInputs.length; k++)
//                fn_showErrorLabel(empInputs[k], "*Required");
//        }
//        else
//            for (var k = 0; k < empInputs.length; k++)
//                fn_hideErrorLabel(empInputs[k]);
//    }
//    if (dupInputs.length) {
//        validationResult = false;
//        for (var k = 0; k < dupInputs.length; k++)
//            fn_showErrorLabel(dupInputs[k], "*Duplicate Value");
//    }
//    inputs = inputs.filter(i => !empInputs.includes(i) && !dupInputs.includes(i));
//    for (var k = 0; k < inputs.length; k++) {
//        fn_hideErrorLabel(inputs[k]);
//    }
//    return validationResult;
//}

function validateOrderContainerForDuplicate(tr) {
    var validationResult = true;
    var tableEle = document.getElementById("myTable2");
    var rows = tableEle.rows, len = rows.length;
    var row, inputs1 = tr.querySelectorAll("input:not([type='hidden'])");

    for (var i = 0; i < len; i++) {
        row = rows[i];
        if (row != tr) {
            var inputs2 = row.querySelectorAll("input:not([type='hidden'])");
            for (var k = 0; k < inputs2.length; k++) {
                if (inputs1[k].value.trim() && inputs1[k].value == inputs2[k].value) {
                    validationResult = false;
                    fn_showErrorLabel(inputs1[k], "*Duplicate Value");
                }
                else
                    fn_hideErrorLabel(inputs1[k]);
            }
        }
    }
    return validationResult;
}


function GetData() {
    debugger
    var formElement = document.getElementById("FrmOrderView");
    $('#btnsaveok').html('Processing...');
    var button = event.target, previousText = button.innerHTML;
    var queryString = $(formElement).serialize();
    var rowElement = button.closest("tr");
    queryString = "FromDate=" + $("[name='FromDate']").val() + "&ToDate=" + $("[name='ToDate']").val() + "&BillFrmDt=" + $("[name='BillFrmDt']").val() + "&BillToDt=" + $("[name='BillToDt']").val() + "&Status=" + $("[name='Status']").val()
    var json = JSON.parse("{" + queryString.split("&").map(function (item) { return '"' + item.split("=")[0] + '":"' + item.split("=")[1] + '"' }).join(",") + "}");
    $("#myTable").load("/Order/SearchData", json, function (data, status, xhr) {
        if (status == "success") {
            $('#btnsaveok').html('Ok');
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
                //"bPaginate": true,
                //"bLengthChange": true,
                //"bFilter": true,
                //"bInfo": true,
                //"bAutoWidth": false
            });
        }
    });
}
function updateTotal() {
    var arrTr = document.querySelectorAll("#myTable tbody tr");
    var total = 0;
    arrTr.forEach(tr => {
        var value = tr.children[5].querySelector("a").innerText;
        if (value) total += +value;
    });
    document.getElementById("lbltotalContainer").innerText = total;
}
function clearBrandDetails() {
    $('#ddlvariety').prop('disabled', false).trigger("chosen:updated");
    $('#ddlbrand').prop('disabled', false).trigger("chosen:updated");
    var modal = $("#addBrandDetails");
    modal.find("select").val("").trigger("chosen:updated");
    modal.find("#lblbags").html("0");
    modal.find("input").val("");
}


$(document).ready(function () {

    $('.hasDatepicker').datepicker({
        format: 'dd-M-yyyy',
        todayHighlight: true,
    });

});

var currentDatePicker;
$(document).on("click", ".hasDatepicker", function () {
    currentDatePicker = this;
}); 
$(document).on("mouseup", ".datepicker-dropdown .day", function () {
    debugger;
    setTimeout(function () { 
        $(currentDatePicker).trigger("input");
    }, 200);
})
$('body').on('focus', ".hasDatepicker", function () {
    $(this).datepicker({
        format: 'dd-M-yyyy'
     });
});

function validateDate(value)
{
    var result = false, modifiedDate;
    var split = value.split("-");
    if(split.length == 3)
    {
        var days = parseInt(split[0]), month = split[1], year = parseInt(split[2]), monthAbbr;
        if(days != 0 && year > 1)
        {
           if(year.toString().length == 2)
               year = parseInt("20" + year);
           monthIndex = parseInt(month);
           if(monthIndex == 0 || isNaN(monthIndex))
           {
               if(month.toString().length == 3)
               {
			       switch(month.toString().toLowerCase())
				   {
				       case "jan": monthIndex = 1; break;
				       case "feb": monthIndex = 2; break;
				       case "mar": monthIndex = 3; break;
				       case "apr": monthIndex = 4; break;
				       case "may": monthIndex = 5; break;
				       case "jun": monthIndex = 6; break;
				       case "jul": monthIndex = 7; break;
				       case "aug": monthIndex = 8; break;
				       case "sep": monthIndex = 9; break;
				       case "oct": monthIndex = 10; break;
				       case "nov": monthIndex = 11; break;
				       case "dec": monthIndex = 12; break;
				   }
               }
           }
           if(monthIndex != 0 && !isNaN(monthIndex) && monthIndex <= 12)
           {
		        var actualDays = getDays(monthIndex, year);
				if(days <= actualDays)
				{
				    result = true;
					if(days.toString().length == 1) days = "0" + days;
					switch(monthIndex)
				   {
				       case 1: monthAbbr = "Jan"; break;
				       case 2: monthAbbr = "Feb"; break;
				       case 3: monthAbbr = "Mar"; break;
				       case 4: monthAbbr = "Apr"; break;
				       case 5: monthAbbr = "May"; break;
				       case 6: monthAbbr = "Jun"; break;
				       case 7: monthAbbr = "Jul"; break;
				       case 8: monthAbbr = "Aug"; break;
				       case 9: monthAbbr = "Sep"; break;
				       case 10: monthAbbr = "Oct"; break;
				       case 11: monthAbbr = "Nov"; break;
				       case 12: monthAbbr = "Dec"; break;
				   }
					modifiedDate = days + "-" + monthAbbr + "-" + year;
				}
		   }
        }
    }
	return { Result: result, Date: modifiedDate }
}
function getDays(month, year)
{
     var days;
        switch(month)
        {
            case 1: days = 31; break;
            case 2: {
                if((year % 4 == 0 && year % 100 != 0) || year % 400 == 0)
                    days = 29;
                else
                    days = 28;
            } break;
            case 3: days = 31; break;
            case 4: days = 30; break;
            case 5: days = 31; break;
            case 6: days = 30; break;
            case 7: days = 31; break;
            case 8: days = 31; break;
            case 9: days = 30; break;
            case 10: days = 31; break;
            case 11: days = 30; break;
            case 12: days = 31; break;
        }
        return days;
}

function resetBrand()
{
    var brandEle = $("[name=ddlbrand]");
    brandEle.chosen("destroy");
    //setTimeout(function () {
    brandEle.html('<option value="" selected>Select</option>');
        arrAllBrands.forEach(i => {
            brandEle.append("<option value='" + i.value + "'>" + i.text + "</option>");
        });
   // }, 500);
}