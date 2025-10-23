var app = angular.module("Lms", []);
var controller = app.controller("Ctrl", function ($scope, $http) {


    $scope.SendMailToShipper = function (shipperId){
        debugger;
        var currRow = event.target.closest("tr");
        $("#btnSend_" + shipperId + "").html('Sending...');
       
     
            $.ajax({
                url: "/CustomerUpdate/SendMailStatus",
                data: { shipperId: shipperId},
                type: "Post",
                success: function (data) {
                    debugger;
                    if (data.result == 1) {
                        toastr['success']("Send successfully.");
                        $("#btnSend_" + shipperId + "").html('Send');
                        $(currRow).find(".lastsent").html(data.lastsent);
                    }
                    else if (data.result == -1)
                    {
                        toastr['error']("There is no data to send for this shipper.");
                        $("#btnSend_" + shipperId + "").html('Send');
                       
                    }
                    else {
                        toastr['error']("Something went wrong,Mail not send.");
                        $("#btnSend_" + shipperId + "").html('Send');
                    }

                }
            });
      

       
       
    }


});