var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {

});


    function SearchData() {
        debugger
        $('#btnArrival').html('Processing...');
        var formElement = document.getElementById("frmshipperfilter");
        var button = event.target, previousText = button.innerHTML;
        var queryString = $(formElement).serialize();
        var rowElement = button.closest("tr");
        queryString = "FromDate=" + $("[name='FromDate']").val() + "&ToDate=" + $("[name='ToDate']").val() + "&shipperId=" + $("[name='shipperId']").val() + "&BrandId=" + $("[name='BrandId']").val()
        var json = JSON.parse("{" + queryString.split("&").map(function (item) { return '"' + item.split("=")[0] + '":"' + item.split("=")[1] + '"' }).join(",") + "}");
        $('#myTable2').DataTable().destroy();
        $("#myTable2").load("/Dashboard/SearchData", json, function (data, status, xhr) {
            if (status == "success") {
                $('#btnArrival').html('OK');
                ViewReportCount = 1;
                $('#myTable2').DataTable({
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

    function GetData() {
        debugger
        var formElement = document.getElementById("FrmContainer");
        var button = event.target, previousText = button.innerHTML;
        var queryString = $(formElement).serialize();
        var rowElement = button.closest("tr");
        queryString = "Invoice=" + $("[name='Invoice']").val() + "&Shipper=" + $("[name='ShipperId']").val() + "&Brand=" + $("[name='BrandId']").val()
        var json = JSON.parse("{" + queryString.split("&").map(function (item) { return '"' + item.split("=")[0] + '":"' + item.split("=")[1] + '"' }).join(",") + "}");
        $("#myTable").load("/Dashboard/SearchDataInvoice", json, function (data, status, xhr) {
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