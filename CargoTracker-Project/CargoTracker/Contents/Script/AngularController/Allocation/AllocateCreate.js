var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {
    

    $scope.SaveAllocation = function ()
    {
        debugger;
        var arrRows = event.target.closest(".modal").querySelectorAll(".multi-fields .row"), json = [];
        arrRows.forEach(row => {
            json.push({
                orderid: row.querySelector("#InvoiceList").value,
                AllocateQty: row.querySelector("#allocate").value,
                BalanceQty: row.querySelector("#balance").innerHTML,
                shipperid: shipperid,
                brandid: brandid,
                AvailbleQty: qty
            });
        });
        //var data = JSON.stringify(json);
        $.ajax({
            url: "/Allocation/SaveAllocation",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            data: JSON.stringify(json),//{ data: data },
            method: "POST",
            success: function (data) {
                debugger;
                if(data.result==1)
                {
                    toastr['success']("Saved successfully.");
                    $("#addAllocation").modal('hide');
                    setTimeout(function () {
                        window.location.href = "/Allocation/Allocate_Create";
                    }, 2000);
                }
                else
                {
                    toastr['error']("Something went wrong,Data not saved.");
                    $("#addAllocation").modal('hide');
                }

            }
        });
    }


    $scope.UpdateAllocation = function () {
        debugger;
        $('#btnupdate').attr('disabled', true);
        $('#btnupdate').html('Saving......');
        $("#closeit").removeClass('no-display');
        var arrRows = event.target.closest(".modal").querySelectorAll(".multi-fields .row"), json = [];
        arrRows.forEach(row => {
            json.push({
                orderid: row.querySelector("#InvoiceList").value,
                AllocateQty: +row.querySelector("#allocate").value,
                BalanceQty: row.querySelector("#balance").innerHTML,
                shipperid: shipperid,
                brandid: brandid,
                AvailbleQty: qty

                
            });
        });
        //var data = JSON.stringify(json);
        $.ajax({
            url: "/Allocation/UpdateAllocation",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            data: JSON.stringify(json),//{ data: data },
            method: "POST",
            success: function (data) {
                debugger;
                if (data.result[0]["res"] == 1 || data.result[0]["res"] == 2) {
                    toastr['success']("Saved successfully.");
                    $('#btnupdate').html('Update');
                    $('#btnupdate').attr('disabled', false);
                    $('.modal').modal('toggle');
                    if(data.allocatedata.length>0)
                    {
                        $(currRow).find(".allocated").html(data.allocatedata[0].allocateqty);
                        $(currRow).find(".balance").html(data.allocatedata[0].balanceqty);
                        $(currRow).find(".weight").html(data.allocatedata[0].availbleqty);
                    }
                }
                
                else {
                    toastr['error']("Something went wrong,Data not saved.");
                    $('#btnupdate').html('Update');
                    $('#btnupdate').attr('disabled', false);
                    $('.modal').modal('toggle');
                }

            }
        });
    }

});

function SearchData() {
    debugger;
    var formElement = document.getElementById("frmsearchAllocate");
    var button = event.target, previousText = button.innerHTML;
    var queryString = $(formElement).serialize();
    var rowElement = button.closest("tr");
    queryString = "ddlshipper=" + $("[name='ddlshipper']").val() + "&ddlbrand=" + $("[name='ddlbrand']").val() + "&frmdate=" + $("[name='frmdate']").val() + "&todate=" + $("[name='todate']").val() + "&status=" + $("[name='status']").val()
    var json = JSON.parse("{" + queryString.split("&").map(function (item) { return '"' + item.split("=")[0] + '":"' + item.split("=")[1] + '"' }).join(",") + "}");
   // $('#myTable').DataTable().destroy();
    $("#myTable").load("/Allocation/SearchAllocation", json, function (data, status, xhr) {
        if (status == "success") {
            ViewReportCount = 1;
            var table = $('#myTable').DataTable({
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
             //  'order': [[1, 'asc']],
         	 // "bPaginate": true,
             //"bLengthChange": false,
             //"bFilter": true,
             //"bInfo": false,
             //"bAutoWidth": false
            });
        }
    });
}

function ViewSearchData() {
    debugger;
    var formElement = document.getElementById("ViewAllocation");
    var button = event.target, previousText = button.innerHTML;
    var queryString = $(formElement).serialize();
    var rowElement = button.closest("tr");
    queryString = "ddlshipper=" + $("[name='ddlshipper']").val() + "&ddlbrand=" + $("[name='ddlbrand']").val() + "&frmdate=" + $("[name='frmdate']").val() + "&todate=" + $("[name='todate']").val() + "&status=" + $("[name='status']").val() + "&source=" + $("[name='source']").val()
    var json = JSON.parse("{" + queryString.split("&").map(function (item) { return '"' + item.split("=")[0] + '":"' + item.split("=")[1] + '"' }).join(",") + "}");
    //$('#myTable2').DataTable().destroy();
    $("#myTable2").load("/Allocation/SearchViewAllocation_Data", json, function (data, status, xhr) {
        if (status == "success") {
            ViewReportCount = 1;
            var table = $('#myTable2').DataTable({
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
                //  'order': [[1, 'asc']],
                // "bPaginate": true,
                //"bLengthChange": false,
                //"bFilter": true,
                //"bInfo": false,
                //"bAutoWidth": false
            });

          
        }
    });
}