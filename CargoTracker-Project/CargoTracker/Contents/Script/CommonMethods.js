//for e.g : fn_addAttributesToElements(registerForm, ["input", "textArea", "button"], [["maxLength", "20"], ["minLength", "3"], ["myAttr", "Thinkinno"]]);
function fn_addAttributesToElements(parentElement, childElementTagNames, attributeValuePairs)
{
    if(parentElement != undefined && childElementTagNames.length > 0 && attributeValuePairs.length > 0)
    {
        childElementTagNames.forEach(function (tagName) {
            var childElements = parentElement.getElementsByTagName(tagName);
            for (var i = 0; i < childElements.length; i++)
                fn_addAttributesToElement(childElements[i], attributeValuePairs);
        });
    }
}
function fn_addAttributesToElement(element, attributeNameValuePairs)
{
    if (element != undefined && attributeNameValuePairs != undefined && attributeNameValuePairs.length > 0)
    {
        for (var i = 0; i < attributeNameValuePairs.length; i++)
        {
            var attributeNameAndValue = attributeNameValuePairs[i];
            element.setAttribute(attributeNameAndValue[0], attributeNameAndValue[1]);
        }
    }
}
function regularExpressionValidation(element, regEx)
{
    var value = element.value;
    return regEx.test(regEx);
}


function _arrayBufferToBase64(buffer) {
    var binary = '';
    var bytes = new Uint8Array(buffer);
    var len = bytes.byteLength;
    for (var i = 0; i < len; i++) {
        binary += String.fromCharCode(bytes[i]);
    }
    return window.btoa(binary);
}

function serialize(parentSelector) {
    var queryString = $(parentSelector).find("input[name],select[name],textarea[name]").toArray().filter(i => i.getAttribute("name").trim() != "").map(i => i.getAttribute("name") + "=" + encodeURIComponent(i.value)).join("&");
    return queryString;
}

function serializeSelectedElements(arrElements) {
    var queryString = arrElements.filter(i => i.getAttribute("name").trim() != "").map(i => i.getAttribute("name") + "=" + encodeURIComponent(i.value)).join("&");
    return queryString;
}

