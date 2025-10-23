// JavaScript Document
$('.dropdown-menu a.dropdown-toggle').on('click', function(e) {
  if (!$(this).next().hasClass('show')) {
    $(this).parents('.dropdown-menu').first().find('.show').removeClass("show");
  }
  var $subMenu = $(this).next(".dropdown-menu");
  $subMenu.toggleClass('show');


  $(this).parents('li.nav-item.dropdown.show').on('hidden.bs.dropdown', function(e) {
    $('.dropdown-submenu .show').removeClass("show");
  });


  return false;
});

function getStyleValue(element, styleName) {
    return document.defaultView.getComputedStyle(element).getPropertyValue(styleName);
}


//pass the clipboard data and startId
function applyClipboardDataToTable(clipboardData, startTd, callback, finalCallback) {
    var arrTd = [];
    if (clipboardData && startTd) {
        var tableEle = startTd.closest("table");
        if (tableEle) {
            var position = findPositionOfTd(tableEle, startTd), row = position.Row;
            var arrClipboardData = convertClipboardDataToArray(clipboardData);
            for (var i = 0; i < arrClipboardData.length; i++) {
                col = position.Col;
                for (var j = 0; j < arrClipboardData[i].length; j++) {
                    var tdEle = findTdOfPosition(tableEle, row, col);
                    if (tdEle) {
                        arrTd.push(tdEle);
                        if (typeof callback == "function") callback(tdEle, arrClipboardData[i][j]);
                    }
                    col++;
                }
                row++;
            }
        }
    }
    if (typeof finalCallback == "function") finalCallback(arrTd);
}
function findPositionOfTd(tableEle, tdEle) {
    var position = { Row: -1, Col: -1 };
    if (tableEle && tdEle) {
        var arrTr = $(tableEle).find("tr");
        for (var i = 0; i < arrTr.length; i++) {
            var arrTd = $(arrTr[i]).find("td").toArray();
            if (arrTd.length == 0) arrTd = $(arrTr[i]).find("th").toArray();
            var j = arrTd.indexOf(tdEle);
            if (j != -1) {
                position.Row = i;
                position.Col = j;
                break;
            }
        }
    }
    return position;
}
function findTdOfPosition(tableEle, rowIndex, colIndex) {
    var tdEle = null;
    if (tableEle) {
        var trEle = tableEle.querySelectorAll("tr")[rowIndex];
        if (trEle) {
            var arrTd = trEle.querySelectorAll("td");
            if (arrTd.length == 0)
                arrTd = trEle.querySelectorAll("th");
            tdEle = arrTd[colIndex];
        }
    }
    return tdEle;
}
function convertClipboardDataToArray(data) {
    var arr = [];
    if (typeof data == "string" && data.trim()) {
        var newLineCode = 10, tabCode = 9;
        var arrRows = data.split(String.fromCharCode(newLineCode));
        arrRows.forEach(row => {
            var arrCols = row.split(String.fromCharCode(tabCode));
            arr.push(arrCols);
        });
    }
    return arr;
}

//<input intLen="5" decLen="3" allowNeg="false" >
function restrictNonNumber(e) {
    e = e ? e : event;
    var value = e.target.value.toString().trim();
    value = value.substring(0, e.target.selectionStart) + e.key + value.substring(e.target.selectionEnd);
    var intLen = e.target.getAttribute("intLen"), decLen = e.target.getAttribute("decLen"), dotIndex = value.indexOf("."), int, dec;
    var allowNeg = e.target.getAttribute("allowNeg");
    if (dotIndex < 0) {
        int = value;
        dec = "";
    }
    else {
        int = value.substring(0, dotIndex);
        dec = value.substring(dotIndex + 1);
    }
    if (int.charAt(0) == "-")
        int = int.slice(1);
    var result = isNumber(int) && isNumber(dec) && (intLen == undefined || int.length <= intLen) && (decLen == undefined || dec.length <= decLen) && !(decLen <= 0 && value.includes(".")) && ((value.startsWith("-") && allowNeg == "true") || !value.startsWith("-"));//(denyDec == undefined || (denyDec && !value.includes(".")));
    if (!result) {
        e.preventDefault();
        e.stopPropagation();
    }
    else {
        if (fn_hideErrorLabel)
            fn_hideErrorLabel(e.target);
    }
    return result;
}

function isNumber(str) {
    str = typeof str != "string" ? str.toString() : str;
    var result = true;
    for (var i = 0; i < str.length; i++) {
        var code = str.charCodeAt(i);
        if (code < 48 || code > 57) {
            result = false;
            break;
        }
    }
    return result;
}