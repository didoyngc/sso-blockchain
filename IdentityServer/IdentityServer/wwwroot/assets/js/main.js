$(function () {
    $(document).on('hidden.bs.modal', function (event) {
        if ($('.modal:visible').length) {
            $('body').addClass('modal-open');
        }
    });
    $(".upper").on('keyup', function (e) {
        $(this).val(($(this).val()).toLocaleUpperCase('tr-TR'));
    });
    $(".capital").on('keyup', function (e) {

        var str = $(this).val();
        var splitStr = str.toLocaleLowerCase('tr-TR').split(' ');
        for (var i = 0; i < splitStr.length; i++) {
            splitStr[i] = splitStr[i].charAt(0).toLocaleUpperCase('tr-TR') + splitStr[i].substring(1);
        }
        $(this).val(splitStr.join(' '));
    });
    $("select").select2();
    $("body").tooltip({ selector: '[data-toggle=tooltip]' });
});

function CallAjax(durl,datastr, loadingdiv, callBack) {
    if ($(loadingdiv)) {
        $(loadingdiv).show();
    }
    var snc = null;
    $.ajax({
        type: "Get",
        url: durl,
        data: datastr,
        //{ firstName: 'stack', lastName: 'overflow' },
        //contentType: "application/json; charset=utf-8",        
        //dataType: "json",
        success: function (response) {
            if (response == "closedSession") {
                location.reload();
            }
            else if (response == "noAccount") {
                location.href = "/OturumSecimi";
            }
            else {
                snc = response;
                callBack(response);
                if ($(loadingdiv)) {
                    $(loadingdiv).hide();
                }
            }
        },
        error: function (jqXHR, exception) {
            var msg = '';
            if (jqXHR.status === 0) {
                msg = 'Ağa bağlı değilsiniz. Bağlantınızı kontrol ediniz.';
            } else if (jqXHR.status == 404) {
                msg = 'Sayfa bulunumadı [404]';
            } else if (jqXHR.status == 500) {
                msg = 'Sunucu içi hatası [500].';
            } else if (exception === 'parsererror') {
                msg = 'Bozuk JSON verisi.';
            } else if (exception === 'timeout') {
                msg = 'İstek zaman aşımına uğradı.';
            } else if (exception === 'abort') {
                msg = 'Ajax isteği iptal edildi.';
            } else {
                msg = 'Bilinmeyen hata.<br>' + jqXHR.responseText;
            }
            if ($(loadingdiv)) {
                $(loadingdiv).hide();
            }
            alert("HATA!", "Teknik bir sorundan dolayı işleminize devam edilemiyor. Hata Nedeni : " + msg)

        },
    });
    return snc;
}

function CheckScroll($obj, callback) {
    $obj.bind('scroll', function (e) {
        var elem = $(e.currentTarget);
        if (elem[0].scrollHeight - elem.scrollTop() == elem.outerHeight()) {
            callback();
        }
    });
}

function ToStr(str) {
    return !str || 0 === str.length ? '' : str;
}

function CallTooltip() {
    $('body>.tooltip').remove(); //Açık kalanlar kapansın diye
    $('[data-toggle="tooltip"]').tooltip({ html: true });
}
function animateHelper(objselector, style) {
    $(objselector).addClass(style);
    setTimeout(function () { $(objselector).removeClass(style); }, 1000);

}
function animateHelperObj(obj, style) {
    obj.addClass(style);
    setTimeout(function () { obj.removeClass(style); }, 1000);

}
function Extensions() {
    $.fn.AddListItem = function (val, txt) {

        $(this).append($('<option>', {
            value: val,
            text: txt
        }));
        return this;
    };
}
function findGetParameter(parameterName) {
    var result = null,
        tmp = [];
    var items = location.search.substr(1).split("&");
    for (var index = 0; index < items.length; index++) {
        tmp = items[index].split("=");
        if (tmp[0] === parameterName) { result = decodeURIComponent(tmp[1]); break; }
    }
    return result;
}
String.prototype.trUpperCase = function () {
    return this.replace(/i/g,"İ").toUpperCase();
};

String.prototype.trLowerCase = function () {
    return this.replace(/I/g,"ı").replace(/İ/g,"i").toLowerCase();
};

String.prototype.YonelmeHali = function () {
    var lastChar = this.slice(-1).trLowerCase();
    var ince = ["e","i", "ö", "ü"], kalin = ["a","ı", "o", "u"];
    var res = this;
    if (ince.indexOf(lastChar) >= 0 && lastChar != "e") res = this + "ne";
    else if (kalin.indexOf(lastChar) >= 0 && lastChar != "a") res = this + "na";
    else if (lastChar == "k") {
        var prevLastChar = this.slice(-2).slice(0,1).trLowerCase();
        if (ince.indexOf(prevLastChar) >= 0) res = this.slice(0, -1) + "ğe";
        else if (kalin.indexOf(prevLastChar) >= 0) res = this.slice(0, -1) + "ğa";
    }
    return res;
};

String.prototype.SahiplikEki = function () {
    var res = this;
    var vowelChars = "aeıioöuü"; var isLastCharVowel = false;
    var lastVowelChar = "";
    for (var i = (res.length-1); i >= 0 ; i--)
    {
        if (vowelChars.indexOf(res[i].trLowerCase()) >= 0)
        {
            lastVowelChar = res[i].trLowerCase();
            if (i == (res.length - 1)) isLastCharVowel = true;
            break;
        }
    }
    if (isLastCharVowel) res += "&#39;n";
    else res += "&#39;";
    if (lastVowelChar == "a" || lastVowelChar == "ı") res += "ın";
    else if (lastVowelChar == "e" || lastVowelChar == "i") res += "in";
    else if (lastVowelChar == "o" || lastVowelChar == "u") res += "un";
    else if (lastVowelChar == "ö" || lastVowelChar == "ü") res += "ün";
    return res;
};

function putSpinner(e, sb_id) {
    var h = $(e).height();
    var mt = (h / 2) - 20;
    $(e).append("<div class='spinner-blocker' id='" + sb_id + "'><i class='fa fa-spinner spinner' style='margin-top:" + mt + "px'></i></div>")
}
function removeSpinner(sb_id) { $("#" + sb_id).remove(); }

function showReadable(text) {
    return ((text == null) ? "" : text)
}

function printDiv(divName,windowHeader) {
    var printContents = $(divName).html();
    var mywindow = window.open('', windowHeader, 'height=800,width=1200');
    mywindow.document.write('<html><head><title>'+windowHeader+'</title>');
    mywindow.document.write('<link rel="stylesheet" href="../css/styles/style.css" type="text/css" />');
    mywindow.document.write('<meta http-equiv="Cache-Control" content="no-cache, no-store, must-revalidate" />');
    mywindow.document.write('<meta http-equiv="Pragma" content="no-cache" />');
    mywindow.document.write('<meta http-equiv="Expires" content="0" />');
    mywindow.document.write('<style> @page{ size:A4 portrait; margin:0; }  </style>');
    mywindow.document.write('</head><body style="margin:0">');
    mywindow.document.write(printContents);
    mywindow.document.write('</body></html>');

    mywindow.document.close(); // necessary for IE >= 10
    mywindow.focus(); // necessary for IE >= 10

    mywindow.onload = function () { mywindow.print(); }// mywindow.close(); }

}

function Animate($obj, type, callback) {
    $obj.removeClass(type + ' animated').addClass(type + ' animated').one('webkitAnimationEnd mozAnimationEnd MSAnimationEnd oanimationend animationend', function () {
        if (typeof callback === "function") callback();
        if ($obj.attr("id") == "showInnerFile" && type == "fadeOut") $(this).remove();
        else if (type == "slideOutDown" || type == "fadeOut") $(this).hide();
        $(this).removeClass(type + ' animated');
    });
}
function checkAvail(p, m) {
    if (p < 1) return 1;
    else if (p > m) return m;
    else return p;
}
function Paging($up, $down, $page, maxPage, callback) {
    callback();
    $up.unbind("click").on("click", function () {
        var p = $page.val();
        if ($.isNumeric(p)) {
            var pn = parseInt(p) + 1;
            pn = checkAvail(pn, maxPage.Count);
            if (parseInt(p) != pn) {
                $page.val(pn);
                callback();
            }
        }
    });
    $down.unbind("click").on("click", function () {
        var p = $page.val();
        if ($.isNumeric(p)) {
            var pn = parseInt(p) - 1;
            pn = checkAvail(pn, maxPage.Count);
            if (parseInt(p) != pn) {
                $page.val(pn);
                callback();
            }
        }
    });
    $page.unbind("change").on("change", function () {
        var p = $page.val();
        if ($.isNumeric(p)) {
            var pn = parseInt(p);
            pn = checkAvail(pn, maxPage.Count);
            $page.val(pn);
            callback();
        }
    });
}

function showNotify(type, message, title, place) {
    if (typeof place === "undefined" || place === null) place = "top";
    var icon = "ion-checkmark";
    var color = "green";
    if (type == "success") { color = "success"; icon = "ion-checkmark-round"; }
    else if (type == "error") { color = "danger"; icon = "ion-close-round"; }

    $.notify({message:message,title:title,icon:icon}, { 
        type: 'minimalist',
        delay: 5000,
        icon_type: 'class',
        template:  `<div data-notify="container" class="col-xs-11 col-sm-3 bbox p-a">
            <button type="button" aria-hidden="true" class="close" data-notify="dismiss">×</button>
            <a href="#" class="list-left"><span class="w-40 circle ${color}"><i class="${icon}"></i></span></a>
            <div class="list-body"><div><a href="#" data-notify="title"><strong>${title}</strong></a></div><small data-notify="message">${message}</small></div>
            </div>`,
        placement:  {from: place }, 
        z_index: 10031
    });
}
function ShowAlert(text) {
    $("#modalAlertText").html(text);
    $("#modalAlert").modal("show");
}
function showQuestionModal(h, t, f, b) {
     b = b || ""; $("#modalQHeader").html(h); $("#modalQText").html(t);
     if (b != "") $("#modalQOk").html(b); 
     $("#modalQOk").unbind("click").on("click", f); 
     $("#modalQuestion").modal("show");
}
function showNotifyModal(t, h, m) {
    var color = "danger"; var icon = "ion-close-round";
    if (t == "success") { color = "success"; icon = "ion-checkmark-round"; }
    $("#modalNIcon").removeClass("success danger").addClass(color).html("<i class='" + icon + "'></i>");
    $("#modalNHeader").html(h); $("#modalNText").html(m); $("#modalNotify").modal("show");
}
function search_list(searchedTextBox, shElem, toBeSearched) {
    $(searchedTextBox).keyup(function (e) {
        var searchingVal = $(this).val();
        if (searchingVal) {
            $(shElem).hide();
            $(toBeSearched).filter(function () {
                return $(this).html().trLowerCase().indexOf($(searchedTextBox).val().trLowerCase()) != -1;
            }).parents(shElem).show();

        }
        else $(shElem).show();
    });
}
function disableEnter() {
    $(".dis_enter").unbind("keypress").on("keypress", function (e) {
        if (e.keyCode == "13") e.preventDefault();
    });
}


 