/// <reference path="SessionManger.js" />
if (+localStorage.tabCount < 1 || localStorage.tabCount === "NaN")
    localStorage.tabCount = 0;

localStorage.tabCount = +localStorage.tabCount + 1;



var _wasPageCleanedUp = false;
function pageCleanup() {
    localStorage.tabCount = +localStorage.tabCount - 1;

    if (+localStorage.tabCount <= 0 && !_wasPageCleanedUp) {
        $.ajax({
            url: '/Home/LogOut',
            type: 'GET',
            success: function () {
                _wasPageCleanedUp = true;
            }
        });
    }
}


window.onunload = function () {
//  pageCleanup();
};

