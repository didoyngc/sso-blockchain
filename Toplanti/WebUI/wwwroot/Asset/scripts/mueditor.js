var symbols = ["°", "Ω", "π", "₺", "€", "©", "µ", "α", "β", "∑", "≤", "≥", "±", "≠", "÷", "¢", "£", "¤", "¥", "§", "¨", "«", "®", "À", "Á", "Â", "Ã", "Ä", "Å", "Æ"];
var minRow, maxRow, minCol, maxCol, isDragging = false, selCell = false, $firstCell, selCursor, tdPreviousHtml = null, previousTd = null, pxCmProp = 0; var ie = (document.documentMode || /Edge/.test(navigator.userAgent)) ? true : false;
var menu = "<div class='_meHeaderField'> \
				<div class='_meHeader'>Dosya</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn _meCmd' title='Geri Al (Ctrl+Z)' cmd='undo'><i class='fa fa-undo'></i></div> \
					<div class='_meBtn _meCmd' title='Yinele (Ctrl+Y)' cmd='redo'><i class='fa fa-repeat'></i></div> \
				</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn' title='Belgeyi Temizle' cmd='clear'><i class='fa fa-file-o'></i><span class='_meMenuText'>Temizle</span></div> \
					<div class='_meBtn' title='Yazdır (Ctrl+P)' cmd='print'><i class='fa fa-print'></i><span class='_meMenuText'>Yazdır</span></div> \
				</div> \
			</div><div class='_meHeaderField'> \
				<div class='_meHeader'>Yazı Tipi</div> \
				<div class='_meSelect' cmd='fontName'><div class='_meSelectText' style='width:100px'></div><i class='fa fa-angle-down pull-right _meSelectArrow'></i><div class='_meOptCont'><div class='_meOpt' value='Times New Roman'>Times New Roman</div></div></div><div class='_meSelect' cmd='fontSize'><div class='_meSelectText' style='width:16px'></div><i class='fa fa-angle-down pull-right _meSelectArrow'></i><div class='_meOptCont'>";
for (var i = 8; i < 25; i++) menu += "<div class='_meOpt' value='" + i + "'>" + i + "</div>";
menu += "</div></div> \
				<div class='_meBtnContHor'> \
					<div class='_meBtn _meCmd' title='Kalın (Ctrl+K)' cmd='bold'><i class='fa fa-bold'></i></div> \
					<div class='_meBtn _meCmd' title='İtalik (Ctrl+I)' cmd='italic'><i class='fa fa-italic'></i></div> \
					<div class='_meBtn _meCmd' title='Altı Çizili (Ctrl+U)' cmd='underline'><i class='fa fa-underline'></i></div> \
					<div class='_meBtn _meCmd' title='Üstü Çizili (Ctrl+Ü)' cmd='strikethrough'><i class='fa fa-strikethrough'></i></div> \
					<div class='_meBtn _meCmd' title='Alt Simge (Ctrl+Shift+5)' cmd='subscript'><i class='fa fa-subscript'></i></div> \
					<div class='_meBtn _meCmd' title='Üst Simge (Ctrl+Shift+4)' cmd='superscript'><i class='fa fa-superscript'></i></div> \
				</div> \
			</div><div class='_meHeaderField'> \
				<div class='_meHeader'>Paragraf</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn _meCmd' title='Sola Hizala (Ctrl+L)' cmd='justifyLeft'><i class='fa fa-align-left'></i></div> \
					<div class='_meBtn _meCmd' title='Numaralandırma' cmd='insertOrderedList'><i class='fa fa-list-ol'></i></div> \
				</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn _meCmd' title='Ortala (Ctrl+R)' cmd='justifyCenter'><i class='fa fa-align-center'></i></div> \
					<div class='_meBtn _meCmd' title='Madde İşareti' cmd='insertUnorderedList'><i class='fa fa-list-ul'></i></div> \
				</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn _meCmd' title='Sağa Hizala (Ctrl+G)' cmd='justifyRight'><i class='fa fa-align-right'></i></div> \
					<div class='_meBtn _meCmd' title='Girintiyi Azalt' cmd='outdent'><i class='fa fa-outdent'></i></div> \
				</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn _meCmd' title='Yasla (Ctrl+D)' cmd='justifyFull'><i class='fa fa-align-justify'></i></div> \
					<div class='_meBtn _meCmd' title='Girintiyi Artır' cmd='indent'><i class='fa fa-indent'></i></div> \
				</div> \
			</div><div class='_meHeaderField'> \
				<div class='_meHeader'>Pano</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn _meCmd' title='Kes (Ctrl+X)' cmd='cut'><i class='fa fa-cut _meRed'></i><span class='_meMenuText'>Kes</span></div> \
					<div class='_meBtn _meCmd' title='Kopyala (Ctrl+C)' cmd='copy'><i class='fa fa-copy _meBlue'></i><span class='_meMenuText'>Kopyala</span></div> \
				</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn _meBtnBig _meCenter _meCmd' title='Yapıştır (Ctrl+V)' cmd='paste'><i class='fa fa-paste _meGreen'></i><span class='_meMenuTextBottom'>Yapıştır</span></div> \
				</div> \
			</div><div class='_meHeaderField'> \
				<div class='_meHeader'>Ekle</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn _meBtnBig _meCenter _meTableBtn' title='Tablo Ekle (Ctrl+T)' cmd='table'><i class='fa fa-table'></i><span class='_meMenuTextBottom'>Tablo</span> \
					<div class='_meTableCont'> \
						<div id='_meTableHeader' class='_meOptHeader'>Tablo Ekle</div> \
						";
for (var x = 1; x < 8; x++) {
    menu += "<div class='_meTableOptCont'>";
    for (var y = 1; y < 8; y++) menu += "<div class='_meTableOpt' x='" + x + "' y='" + y + "'></div>";
    menu += "</div>";
}

menu += "<div class='_meWindowOpener' cmd='table'>Özel Tablo Ekle</div>	\
					</div> \
					</div> \
				</div> \
				<div class='_meBtnCont'> \
					<div class='_meBtn _meBtnBig _meCenter _meTableBtn' title='Simge Ekle' cmd='symbol'><i class='fa fa-try'></i><span class='_meMenuTextBottom'>Simge</span> \
						<div class='_meTableCont'> ";
for (var i = 0; i < 5; i++) {
    menu += "<div class='_meTableOptContHigher'>";
    for (var j = 0; j < 5; j++) {
        menu += "<div class='_meSymbolOpt' >" + symbols[(i * 5 + j)] + "</div>";
    }
    menu += "</div>";
}
menu += "<div class='_meWindowOpener' cmd='table'>Tüm Simgeler</div>	\
						</div> \
					</div> \
				</div> \
			</div>";
var tableOpt = "<div class='_meHeaderField' > \
			<div class='_meHeader'>Sil</div>\
			<div class='_meBtn _tableMeBtn' tCmd='deleteTable'><i class='fa fa-trash _meRed'></i><span class='_meMenuText'>Tabloyu Sil</span></div> \
			<div class='_meBtn _tableMeBtn' tCmd='deleteRow'><i class='fa fa-trash _meRed'></i><span class='_meMenuText'>Satırı Sil</span></div> \
			<div class='_meBtn _tableMeBtn' tCmd='deleteCol'><i class='fa fa-trash _meRed'></i><span class='_meMenuText'>Sütunu Sil</span></div> \
		</div>	\
        <div class='_meHeaderField' > \
			<div class='_meHeader'>Satır/Sütun Ekle</div>\
            <div class='_meBtnCont'> \
                <div class='_meBtn _tableMeBtn _meBtnBig _meCenter' title='Seçili Hücrenin Üstüne Satır Ekle' tCmd='addRowtoTop'><i class='fa fa-table'></i><span class='_meMenuTextBottom'>Üstüne<br>Ekle</span></div> \
            </div>\
            <div class='_meBtnCont'> \
                <div class='_meBtn _tableMeBtn _meBtnBig _meCenter' title='Seçili Hücrenin Altına Satır Ekle' tCmd='addRowtoBottom'><i class='fa fa-table'></i><span class='_meMenuTextBottom'>Altına<br>Ekle</span></div> \
            </div>\
            <div class='_meBtnCont'> \
                <div class='_meBtn _tableMeBtn _meBtnBig _meCenter' title='Seçili Hücrenin Soluna Sütun Ekle' tCmd='addColtoLeft'><i class='fa fa-table'></i><span class='_meMenuTextBottom'>Soluna<br>Ekle</span></div> \
            </div>\
            <div class='_meBtnCont'> \
                <div class='_meBtn _tableMeBtn _meBtnBig _meCenter' title='Seçili Hücrenin Sağına Sütun Ekle' tCmd='addColtoRight'><i class='fa fa-table'></i><span class='_meMenuTextBottom'>Sağına<br>Ekle</span></div> \
            </div>\
		</div>	\
		<div class='_meHeaderField' > \
			<div class='_meHeader'>Hücre Özellikleri</div>\
            <div class='_meBtnCont'> \
                <div class='_meBtn _tableMeBtn _meBtnBig _meCenter' title='Hücreleri Birleştir' tCmd='mergeCells'><i class='fa fa-table'></i><span class='_meMenuTextBottom'>Hücre<br>Birleştir</span></div> \
			</div>\
            <div class='_meBtnCont'> \
                <div class='_meBtn _tableMeBtn _meBtnBig _meCenter' title='Hücreleri Ayır' tCmd='splitCells'><i class='fa fa-table'></i><span class='_meMenuTextBottom'>Hücre<br>Ayır</span></div> \
            </div>\
            <div class='_meBtnCont'> \
                <div class='_meBtn _tableMeBtn _meBtnBig _meCenter' title='Hücre Kenar Boşuklarını Ayarla' tCmd='tablePadding'><i class='fa fa-table'></i><span class='_meMenuTextBottom'>Kenar<br>Boşlukları</span></div> \
            </div>\
		</div>	\
		<div class='_meHeaderField' > \
			<div class='_meHeader'>Hücre Hizalama</div>\
				<div>\
					<div class='_meBtnCont _meBtn _tableMeBtn _meTableCellAlignment' tcmd='cellJustifyTopLeft'> \
						<i class='fa fa-align-left _meMenuTextBottom'></i>\
					</div> \
					<div class='_meBtnCont _meBtn _tableMeBtn _meTableCellAlignment' style='text-align:center' tcmd='cellJustifyTopCenter'> \
						<i class='fa fa-align-center _meMenuTextBottom'></i>\
					</div> \
					<div class='_meBtnCont _meBtn _tableMeBtn _meTableCellAlignment' style='text-align:right' tcmd='cellJustifyTopRight'> \
						<i class='fa fa-align-right _meMenuTextBottom'></i>\
					</div> \
				</div>\
				<div>\
					<div class='_meBtnCont _meBtn _tableMeBtn _meTableCellAlignment' style='padding-top:5px' tcmd='cellJustifyMiddleLeft'> \
						<i class='fa fa-align-left _meMenuTextBottom'></i>\
					</div> \
					<div class='_meBtnCont _meBtn _tableMeBtn _meTableCellAlignment' style='text-align:center; padding-top:5px' tcmd='cellJustifyMiddleCenter'> \
						<i class='fa fa-align-center _meMenuTextBottom'></i>\
					</div> \
					<div class='_meBtnCont _meBtn _tableMeBtn _meTableCellAlignment' style='text-align:right; padding-top:5px' tcmd='cellJustifyMiddleRight'> \
						<i class='fa fa-align-right _meMenuTextBottom'></i>\
					</div> \
				</div>\
				<div>\
					<div class='_meBtnCont _meBtn _tableMeBtn _meTableCellAlignment' style='padding-top:9px' tcmd='cellJustifyBottomLeft'> \
						<i class='fa fa-align-left _meMenuTextBottom'></i>\
					</div> \
					<div class='_meBtnCont _meBtn _tableMeBtn _meTableCellAlignment' style='text-align:center; padding-top:9px' tcmd='cellJustifyBottomCenter'> \
						<i class='fa fa-align-center _meMenuTextBottom'></i>\
					</div> \
					<div class='_meBtnCont _meBtn _tableMeBtn _meTableCellAlignment' style='text-align:right; padding-top:9px' tcmd='cellJustifyBottomRight'> \
						<i class='fa fa-align-right _meMenuTextBottom'></i>\
					</div> \
				</div>\
		</div>	\
		<div class='_meHeaderField' > \
			<div class='_meHeader'>Tablo Hizalama</div>\
                <div class='_meBtn _tableMeBtn' tCmd='tableJustifyLeft'><i class='fa fa-table'></i><span class='_meMenuText'>Sola Yasla</span></div> \
				<div class='_meBtn _tableMeBtn' tCmd='tableJustifyCenter'><i class='fa fa-table'></i><span class='_meMenuText'>Ortala</span></div> \
				<div class='_meBtn _tableMeBtn' tCmd='tableJustifyRight'><i class='fa fa-table'></i><span class='_meMenuText'>Sağa Yasla</span></div> \
		</div>"+
        ((ie) ? "<div class='tableOptBlocker'>Tabloyu özelleştirme fonksiyonları İnternet Explorer'da verimli çalışmamaktadır. Lütfen başka tarayıcı kullanınız.</div>" : "");

var paddingHtml = "<div><div class='modalTabMenu'><i class='fa fa-th-large'></i>Kenar Boşlukları</div>" +
       '<button type="button" class="close closeBtn cancelProcessWindow" data-dismiss="modal" aria-hidden="true">&times;</button>' +
       "</div>" +
       "<div class='tabContentContainer' style='padding:10px; height:100px'>" +
           "<div class='modalTabContent' style='height: initial;'><div><div class='_meIB' style='width:40px'>Üst</div><div class='_meIB'>: <input class='_mePInput' type='number' min='0' step='0.05' id='_meCellTop'> cm</div>" +
           "<div class='_meIB' style='width:40px; margin-left:50px'>Sol</div><div class='_meIB'>: <input class='_mePInput' type='number' min='0' step='0.05' id='_meCellLeft'> cm</div></div>" +
           "<div style='margin-top:10px'><div class='_meIB' style='width:40px'>Alt</div><div class='_meIB'>: <input class='_mePInput' type='number' min='0' step='0.05' id='_meCellBottom'> cm</div>" +
           "<div class='_meIB' style='width:40px; margin-left:50px'>Sağ</div><div class='_meIB'>: <input class='_mePInput' type='number' min='0' step='0.05' id='_meCellRight'> cm</div></div></div>" +
       "</div>";
var modal = '<div class="modal fade col-xs-12 jsmodal" id="_meTablePadding" tabindex="-1" role="dialog" aria-hidden="true">' +
                    '<div class="modal-dialog animated bounceInDown" style="width:400px;">' +
                        '<div class="modal-content">' +
                            '<div class="modal-xs-body">' + paddingHtml + '</div>' +
                            '<div class="modal-footer modal-xs-footer">' +
                                '<button class="_tableMeBtn" tCmd="paddingApply" type="button" style="padding: 1px 6px; margin-right:7px">Tamam</button>' +
                                '<button data-dismiss="modal" type="button">İptal</button>' +
                            '</div>' +
                        '</div>' +
                     '</div>' +
                '</div>';
var cmds = ["undo", "redo", "fontName", "fontSize", "bold", "italic", "underline", "strikethrough", "subscript", "superscript", "justifyLeft", , "justifyCenter", "justifyRight", "justifyFull", "insertOrderedList", "insertUnorderedList", "outdent", "indent", "cut", "copy", "paste"];

var tObj;

function getCEProps() {
    $("._meCmd").each(function (i, e) {
        key = $(e).attr("cmd");
        if (inArray(key, cmds) != -1) {
            if (!$(e).hasClass("_meUnsupportedCommand")) {
                if (document.queryCommandState(key) == true) $(e).addClass("_meSelectedCommand").attr("cv", document.queryCommandState(key));
                else $(e).removeClass("_meSelectedCommand").attr("cv", document.queryCommandState(key));
            }
        }
    });
}
var walkedNodes, checkedChildNodes, range, fontNode = null;

function selectCellRange($cell) {
    if ($cell !== undefined) {
        //burayı yazacaksın
        var _iterator = document.createNodeIterator($cell[0], NodeFilter.SHOW_TEXT, // pre-filter
        {
            // custom filter
            acceptNode: function (node) {
                return NodeFilter.FILTER_ACCEPT;
            }
        });

        var _nodes = [];
        while (_iterator.nextNode()) {
            _nodes.push(_iterator.referenceNode);
        }
        gRange = document.createRange();
        if (_nodes.length > 0) {
            var firstTextNode = _nodes[0], lastTextNode = _nodes[_nodes.length - 1];
        }
        else {
            //var tn = document.createTextNode("&nbsp;");
            $cell.html("&nbsp;");
            var firstTextNode = $cell[0].childNodes[0], lastTextNode = $cell[0].childNodes[0];
        }
        gRange.setStart(firstTextNode, 0);
        gRange.setEnd(lastTextNode, lastTextNode.length);
        clearTheSelection();
        window.getSelection().addRange(gRange);
    }
    //document.execCommand(cmd);
}

function getCommandsState() {
    if ($("._meCellSelected").length != 0) {
        selectCellRange($firstCell);
    }

    $("._meCmd").each(function (i, el) {
        var e = $(el), key = e.attr("cmd");
        if (inArray(key, cmds) != -1) {
            if (document.queryCommandSupported(key) && document.queryCommandEnabled(key))
                e.removeClass("_meUnsupportedCommand");
            else e.addClass("_meUnsupportedCommand").removeClass("_meSelectedCommand");
        }
    });
    $("._meSelect").each(function (i, el) { var e = $(el); if (document.queryCommandSupported(e.attr("cmd")) && document.queryCommandEnabled(e.attr("cmd"))) e.removeAttr("disabled"); else e.attr("disabled", "disabled"); });
    getCEProps();
    if ($("._meCellSelected").length != 0) clearTheSelection();
}


function getFontSpecs() {
    if ($("._meCellSelected").length != 0) {
        selectCellRange($firstCell);
    }
    walkedNodes = [], checkedChildNodes = [], fontSize = "", fontName = "", breakFS = false, breakFN = false;
    selection = window.getSelection();
    if (selection.anchorNode != null && ($(selection.anchorNode).parents("div[contenteditable='true']").length > 0 || $(selection.anchorNode).attr("contenteditable") == "true")) {
        range = selection.getRangeAt(0);
        node = range.startContainer, end = range.endContainer;
        st = node.nodeType == 3 ? node.parentNode : node;
        fontSize = $(st).css("font-size"), fontName = $(st).css("font-family");
        walkedNodes.push(node);
        while (node != null) {
            cNode = node.nodeType != 3 ? node : node.parentNode;
            if ($(cNode).html() != "") {
                lastFontSize = $(cNode).css("font-size");
                lastFontName = $(cNode).css("font-family");
                if (lastFontSize != fontSize) { fontSize = ""; breakFS = true; }
                if (lastFontName != fontName) { fontName = ""; breakFN = true; }
            }
            if (breakFS && breakFN) break;
            if (node == end) break;
            node = findNextNode(node);
        }
    }
    else { range = null; }
    $("._meSelect[cmd='fontSize']").children("._meSelectText").html(fontSize == "" ? "" : (parseFloat(fontSize) * 0.75).toFixed(0).toString());
    $("._meSelect[cmd='fontName']").children("._meSelectText").html(fontName == "" ? "" : ((fontName.substring(0, 1) == "\"") ? fontName.substring(1, fontName.length - 1) : fontName));
    if ($("._meCellSelected").length != 0) clearTheSelection();
}

function findNextNode(node) {
    if (node.hasChildNodes() && inArray(node, checkedChildNodes) == -1) { checkedChildNodes.push(node); node = node.firstChild; }
    else if (node.nextSibling != null) node = node.nextSibling;
    else if (node.parentNode != null) { node = node.parentNode; checkedChildNodes.push(node); }
    else node = null;
    if (node != null) { if (inArray(node, walkedNodes) != -1) findNextNode(node); else { walkedNodes.push(node); return node; } }
    else return node;
}

function inArray(n, wn) {
    for (i = 0; i < wn.length; i++) {
        if (wn[i] == n) return i;
    }
    return -1;
}

function clearTheSelection() {
    if (window.getSelection) {
        if (window.getSelection().empty) window.getSelection().empty();  // Chrome 
        else if (window.getSelection().removeAllRanges) window.getSelection().removeAllRanges(); // Firefox
    }
    else if (document.selection) document.selection.empty(); // IE?   
}

function selectOptions(obj) {
    if ($(obj).attr("optStatus") == "open") { $(obj).children("._meOptCont").hide(); $(obj).attr("optStatus", "closed"); }
    else if ($(obj).attr("optStatus") == "closed") { $("._meOptCont").hide(); $("._meOptCont").parent("._meSelect").attr("optStatus", "closed"); $(obj).children("._meOptCont").show(); $(obj).attr("optStatus", "open"); }
}
function focusContent() {
    if (range == null) {
        ce = $("div[contenteditable='true']").eq(0);
        tRange = document.createRange();
        //if (ce[0].lastChild != null) {
        //    tRange.setStart($("div[contenteditable='true']")[0].firstChild, 0);
        //}
        //else {
        //    $("div[contenteditable='true']").html("<p><br></p>");
        //}
        var returnNode = null;
        var lastNode = getLastTextNode(ce[0]);
        if (lastNode != null) {
            if (lastNode.localName == "br") tRange.setStartBefore(lastNode);
            else tRange.setStart(lastNode, lastNode.length);
        }
        clearTheSelection();
        window.getSelection().addRange(tRange);
    }
    else { clearTheSelection(); window.getSelection().addRange(range); }
    getCommandsState(); getFontSpecs();
}

function getLastTextNode(node) {
    if (node.childNodes.length > 0) {
        var cNode = node.lastChild;
        if (cNode.nodeType == 3) returnNode = cNode;
        else if (cNode.localName == "br") {
            returnNode = cNode;
        }
        else returnNode = getLastTextNode(cNode);
    }
    return returnNode;
}

function getFontSizeFromPt(pt) {
    if (pt < 6) s = 1;
    else if (pt < 10) s = 2;
    else if (pt < 12) s = 3;
    else if (pt < 15) s = 4;
    else if (pt < 22) s = 5;
    else if (pt < 30) s = 6;
    else s = 7;
    return s;
}

function set_heights() {
    var wh = $(window).innerHeight();
    $("#_mePageCont").height(wh - 230);
    
}

function makeTableResizable(obj) {
    $("._meResizer").remove();
    $("div[contenteditable='true']").find(obj).each(function (i, e) {
        $(e).find("tr").each(function (ind, el) {
            if (ind == 0) {
                tw = 0;
                $(el).find("td").each(function (index, elem) {
                    tw += $(elem).outerWidth();
                    p = $(elem).position();
                    $("._mePage").append("<div class='_meResizer _meColResizer' tId='" + id + "' col='" + index + "' style='top:" + p.top + "px; left:" + (p.left + $(elem).outerWidth()) + "px; height:" + $(e).outerHeight() + "px'></div>");
                });

            }
        });
    });
}

function setRowColNumbers() {
    $("div[contenteditable='true']").find("table[srcn!='true']").each(function (i, e) {
        $(e).find("td, th, col").removeAttr("row col");
        var maxRow = 0, maxCol = 0;
        var ow = $(e).outerWidth() > $(e).parents("div[contenteditable='true']").innerWidth() ? $(e).parents("div[contenteditable='true']").innerWidth() : $(e).outerWidth();
        var  trWidth = $(e).find("tr").eq(0).outerWidth();
        var prop = ow / trWidth;
        $(e).find("tr").each(function (ind, el) {
            $(el).find("td").each(function (index, elem) {
                var cs = $(elem).attr("colspan") === undefined ? 1 : parseInt($(elem).attr("colspan"));
                var rs = $(elem).attr("rowspan") === undefined ? 1 : parseInt($(elem).attr("rowspan"));
                var c = 1;
                while (true) {
                    if ($(elem).parents("table").find("td[row*='-" + (ind + 1) + "-'][col*='-" + c + "-']").length == 0) {
                        var cAttr = "", rAttr = "";
                        for (j = 0; j < cs; j++) { var cn = j + c; cAttr += "-" + cn + "-;"; }
                        for (j = 0; j < rs; j++) { var rn = j + ind + 1; rAttr += "-" + rn + "-;"; }
                        $(elem).attr({ "row": rAttr, "col": cAttr }).removeAttr("width height class").children().removeAttr("class");
                        if (rn > maxRow) maxRow = rn;
                        if (cn > maxCol) maxCol = cn;
                        break;
                    }
                    c++;
                }
            }).removeAttr("width height class");
        });
        cg = "<colgroup>";
        var cols = [];
        for (j = 1; j <= maxCol; j++) {
            if ($(e).find("td[col='-" + j + "-;']").length > 0) {
                cw = ($(e).find("td[col='-" + j + "-;']").eq(0).outerWidth() * prop);
                cg += "<col style='width:" + cw + "px' col='-" + j + "-;'>";
                cols[j]=cw;
            }
            else if ($(e).find("td[col$='-" + j + "-;']").length > 0) {
                mincs = 1000; $obj = null;
                $(e).find("td[col$='-" + j + "-;']").each(function (ind, el) {
                    cs = parseInt($(el).attr("colspan"));
                    if (cs < mincs) { mincs = cs; $obj = $(el); }
                    if (mincs == 2) return;
                });
                cattr = "";
                var cw = ($obj.outerWidth() * prop);
                for (k = j - mincs + 1; k <= j; k++) {
                    if (!(k in cols)) {
                        cattr += "-" + k + "-;";
                        cols[k] = (k == j) ? cw : 0;
                    }
                    else {
                        cw -= cols[k];
                        mincs--;
                    }
                }
                cg += "<col"+((mincs == 1) ? "" : " span='" + mincs + "'")+" style='width:" + (cw/mincs) + "px' col='" + cattr + "'>";
            }
        }
        cg += "</colgroup>";
        $(e).removeAttr("width height class").attr({ "row": maxRow, "col": maxCol, "srcn": "true" }).css({ "table-layout": "fixed", "border-collapse":"collapse" }).outerWidth(ow).find("colgroup").remove();
        $(e).prepend(cg).find("td").css({ "width": "", "height": "" });

    });
}

function setResizeable() {
    $("div[contenteditable='true']").find("td, th").unbind("mousemove").on("mousemove", function (e) {
        if (!isDragging) {
            var $td = $(this);
            p = $td.offset();
            var x = e.pageX - p.left;
            var y = e.pageY - p.top;
            if (x > $td.outerWidth() - 4) {
                tp = $td.parents("table").offset();
                $("#_meResizer").css({ "top": tp.top + "px", "left": (p.left + $td.outerWidth() - 3) + "px", "width": "2px", "height": $td.parents("table").outerHeight() + "px", "cursor": "col-resize", "border": "0px", "border-right": "2px dotted #3a72c5" }).show();

                cs = $td.attr("col").split(";");
                c = parseInt(cs[cs.length - 2].substring(1, cs[cs.length - 2].length - 1));
                ct = c;
                while (true) {
                    $pcs = $td.parents("table").find("td[col^='-" + ct + "-'], th[col^='-" + ct + "-']");
                    if ($pcs.length > 0) {
                        x1 = $pcs.eq(0).offset().left; break;
                    }
                    ct--;
                }
                if (c == parseInt($td.parents("table").attr("col"))) x2 = $td.parents("div[contenteditable='true']").offset().left + $td.parents("div[contenteditable='true']").innerWidth() + 6;
                else {
                    ct = c;
                    while (true) {
                        $ncs = $td.parents("table").find("td[col$='-" + (ct + 1) + "-;'], th[col$='-" + (ct + 1) + "-;']");
                        if ($ncs.length > 0) {
                            x2 = $ncs.eq(0).offset().left + $ncs.eq(0).outerWidth() - 4; break;
                        }
                        ct++;
                    }
                }

                cont = [x1 + 10, tp.top, x2 - 10, tp.top], sp = 0;

                if ($("#_meResizer").hasClass("ui-draggable")) $("#_meResizer").draggable("destroy");
                $("#_meResizer").on("mousedown", function () {
                    $("div[contenteditable='true']").find("td, th").unbind("mousemove");
                    $(this).show().css({ "opacity": "1" });
                    sp = $(this).offset().left;
                }).on("mouseup", function () {
                    $(this).css({ "opacity": "0" }); setResizeable();
                }).draggable({
                    axis: "x",
                    containment: cont,
                    start: function () { $("#_meResizer").css({ "opacity": "1" }); },
                    stop: function () {
                        change = $(this).offset().left - sp;
                        $col = $td.parents("table").find("col[col$='-" + c + "-;']").eq(0);
                        ow = $col.outerWidth();
                        if (c != parseInt($td.parents("table").attr("col"))) {
                            $col2 = $td.parents("table").find("col[col^='-" + (c + 1) + "-;']");
                            ow2 = $col2.outerWidth();
                        }
                        else tw = $td.parents("table").outerWidth();
                        changeDivider = $col.attr("span") === undefined ? 1 : parseInt($col.attr("span"));
                        
                        $col.css("width", (ow + (change/changeDivider)) + "px");
                        if (c != parseInt($td.parents("table").attr("col"))) {
                            changeDivider2 = $col2.attr("span") === undefined ? 1 : parseInt($col2.attr("span"));
                            $col2.outerWidth(ow2 - (change / changeDivider2));
                        }
                        else $td.parents("table").outerWidth(tw + change);
                        $("#_meResizer").hide().css({ "opacity": "0" });
                        setResizeable();
                    }
                });
            }
            else if (y > $td.outerHeight() - 4) {
                tp = $td.parents("table").offset();
                $("#_meResizer").css({ "top": (p.top + $td.outerHeight() - 3) + "px", "left": (tp.left) + "px", "width": $td.parents("table").outerWidth() + "px", "height": "2px", "cursor": "row-resize", "border": "0px", "border-bottom": "2px dotted #3a72c5" }).show();

                rs = $td.attr("row").split(";");
                r = parseInt(rs[rs.length - 2].substring(1, rs[rs.length - 2].length - 1));
                rt = r;
                while (true) {
                    $prs = $td.parents("table").find("td[row^='-" + rt + "-'], th[row^='-" + rt + "-']");
                    if ($prs.length > 0) { y1 = $prs.eq(0).offset().top; break; } rt--;
                }

                cont = [tp.left, (y1 + 5), tp.left, (p.top + 20000)], sp = 0;
                if ($("#_meResizer").hasClass("ui-draggable")) $("#_meResizer").draggable("destroy");
                $("#_meResizer").on("mousedown", function () { $("div[contenteditable='true']").find("td, th").unbind("mousemove"); $(this).show().css({ "opacity": "1" }); sp = $(this).offset().top; }).on("mouseup", function () { $(this).css({ "opacity": "0" }); setResizeable(); }).draggable({
                    axis: "y",
                    containment: cont,
                    start: function () { $("#_meResizer").css({ "opacity": "1" }); },
                    stop: function () {
                        change = $(this).offset().top - sp; rs = parseInt($td.attr("rowspan"));
                        $td.parents("tr").outerHeight($td.parents("tr").outerHeight() + change);

                        $("#_meResizer").hide().css({ "opacity": "0" });
                        setResizeable();
                    }
                });
            }
            else { $("#_meResizer").hide(); }
        }

    }).unbind("mousedown").on("mousedown", function (e) {
        if (isLeftClick(e)) {
            $(this).parents("table").find("td, th").removeClass('_meCellSelected');
            document.documentElement.onselectstart = function () { return true; };
            rs = $(this).attr("row").split(";");
            minRowCell = parseInt(rs[0].substring(1, rs[0].length - 1));
            maxRowCell = parseInt(rs[rs.length - 2].substring(1, rs[rs.length - 2].length - 1));
            cs = $(this).attr("col").split(";");
            minColCell = parseInt(cs[0].substring(1, cs[0].length - 1));
            maxColCell = parseInt(cs[cs.length - 2].substring(1, cs[cs.length - 2].length - 1));
            isDragging = true, $firstCell = $(this);
            //selCursor = window.getSelection().getRangeAt(0);
        }
    }).unbind("mouseover").on("mouseover", function (e) {
        if (isDragging) {
            if (!$(this).is($firstCell) && !selCell) {
                selCell = true;
                $(this).parents("table").find("td, th").addClass("_meSelectableCells");
                clearTheSelection();
                if (typeof e.preventDefault != 'undefined') { e.preventDefault(); }
                document.documentElement.onselectstart = function () { return false; };
            }
            if (selCell) {
                getTableSelection($(this));
                selectRange($(this));
            }
        }
    }).unbind("mouseup keyup").on("mouseup keyup", function (e) {
        if ($(this).is($firstCell) && !selCell) {
            var _iterator = document.createNodeIterator($(this)[0], NodeFilter.SHOW_TEXT);

            var _nodes = [];
            while (_iterator.nextNode()) {
                _nodes.push(_iterator.referenceNode);
            }

            if (_nodes.length == 1) {
                var nv = _nodes[0].textContent;
                if (nv == String.fromCharCode(160)) {
                    //tdPreviousHtml = $(this).html(), $previousTd = $(this);
                    //_nodes[0].nodeValue = "";
                    gRange = document.createRange();
                    gRange.setStart(_nodes[0].parentNode, 0);
                    clearTheSelection();
                    window.getSelection().addRange(gRange);
                }
            }
        }
    });
}

function getTableSelection($obj) {
    rs = $obj.attr("row").split(";");
    minRow = Math.min(minRowCell, parseInt(rs[0].substring(1, rs[0].length - 1)));
    maxRow = Math.max(maxRowCell, parseInt(rs[rs.length - 2].substring(1, rs[rs.length - 2].length - 1)));
    cs = $obj.attr("col").split(";");
    minCol = Math.min(minColCell, parseInt(cs[0].substring(1, cs[0].length - 1)));
    maxCol = Math.max(maxColCell, parseInt(cs[cs.length - 2].substring(1, cs[cs.length - 2].length - 1)));
}

function selectRange($obj) {
    $obj.parents("table").find("td, th").removeClass('_meCellSelected').each(function (i, e) {
        rs = $(e).attr("row").split(";");
        tdsr = parseInt(rs[0].substring(1, rs[0].length - 1));
        tder = parseInt(rs[rs.length - 2].substring(1, rs[rs.length - 2].length - 1));
        cs = $(e).attr("col").split(";");
        tdsc = parseInt(cs[0].substring(1, cs[0].length - 1));
        tdec = parseInt(cs[cs.length - 2].substring(1, cs[cs.length - 2].length - 1));
        if (((tdsr >= minRow && tdsr <= maxRow) || (tder >= minRow && tder <= maxRow)) && ((tdsc >= minCol && tdsc <= maxCol) || (tdec >= minCol && tdec <= maxCol))) $(e).addClass('_meCellSelected');
    });
    calcAgain = false;
    $obj.parents("table").find("._meCellSelected").each(function (i, e) {
        rs = $(e).attr("row").split(";");
        tdsr = parseInt(rs[0].substring(1, rs[0].length - 1));
        tder = parseInt(rs[rs.length - 2].substring(1, rs[rs.length - 2].length - 1));
        cs = $(e).attr("col").split(";");
        tdsc = parseInt(cs[0].substring(1, cs[0].length - 1));
        tdec = parseInt(cs[cs.length - 2].substring(1, cs[cs.length - 2].length - 1));
        if (tdsr < minRow) { minRow = tdsr; calcAgain = true; }
        if (tder > maxRow) { maxRow = tder; calcAgain = true; }
        if (tdsc < minCol) { minCol = tdsc; calcAgain = true; }
        if (tdec > maxCol) { maxCol = tdec; calcAgain = true; }
    });
    if (calcAgain) selectRange($obj);
}

function isLeftClick(e) {
    if (e.which) return (e.which == 1);
    else if (e.button) return (e.button == 0);
    return false;
}

function updateTableResizable() {
    var $tbl = $("._selectedTd").parents("table");
    $tbl.attr("srcn", false);
    setRowColNumbers();
    setResizeable();
}

function showTableOptions() {
    getCommandsState(); getFontSpecs(); $("._meOptCont").hide(); $("._meSelect").attr("optStatus", "closed");
    $("._tableMeBtn").removeClass("disabledTableBtn");
    if (range != null) {
        var cn = range.commonAncestorContainer, isTable = false;
        while (cn !== $("div[contenteditable=true]")[0]) {
            if (cn.nodeType != 3) { if (cn.localName == "table") { isTable = true; break; } }
            cn = cn.parentNode;
        }
        if (isTable) {
            $("._meBtn[cmd='table']").addClass("_meUnsupportedCommand");
            $cells = ($("._meCellSelected").length > 0) ? $("._meCellSelected") : $("._selectedTd");
            if ($cells.length == 1) $("._tableMeBtn[tCmd='mergeCells']").addClass("disabledTableBtn");
            else $("._tableMeBtn[tCmd='splitCells']").addClass("disabledTableBtn");
            $("._tableOptMenu").show();
        }
        else { $("._meBtn[cmd='table']").removeClass("_meUnsupportedCommand"); $("._tableOptMenu").hide(); }
    }
    else {
        if ($("._meCellSelected").length > 0) {
            $("._meBtn[cmd='table']").addClass("_meUnsupportedCommand");
            if ($("._meCellSelected").length == 1) $("._tableMeBtn[tCmd='mergeCells']").addClass("disabledTableBtn");
            else $("._tableMeBtn[tCmd='splitCells']").addClass("disabledTableBtn");
            $("._tableOptMenu").show();
        }
        else { $("._meBtn[cmd='table']").removeClass("_meUnsupportedCommand"); $("._tableOptMenu").hide(); }
    }
}

function addRowToTop($cells) {
    $cell = $cells.eq(0);
    var row = $cell.attr("row").split(";")[0];
    var tr = $cell[0].parentNode.cloneNode(false);
    for (var node = $cell[0].parentNode.firstChild; node !== null; node = node.nextSibling) {
        tr.append($(node.cloneNode(false)).removeAttr("rowspan")[0]);
    }
    $cell[0].parentNode.parentNode.insertBefore(tr, $cell[0].parentNode);
    $cell.parents("table").find("td[row*='" + row + ";']:not([row^='" + row + ";'])").each(function () {
        var rs = parseInt($(this).attr("rowspan"));
        $(this).attr("rowspan", rs + 1);
    });
    updateTableResizable();
}

function addColToLeft($cells) {
    var rowSize = parseInt($cells.parents("table").attr("row"));
    var col = $cells.eq(0).attr("col").split(";")[0];
    col = col.substring(1, col.length - 1);
    var pass = [];
    for (var i = 1; i <= rowSize; i++) {
        var found = false;
        if (pass.indexOf("-" + i + "-") == -1) {
            for (var j = col - 1; j > 0; j--) {
                var $td = $cells.parents("table").find("td[row^='-" + i + "-;'][col$='-" + j + "-;'], th[row^='-" + i + "-;'][col$='-" + j + "-;']");
                if ($td.length == 1) {
                    $td.after("<td style='border:1px solid #444;'><br></td>");
                    found = true; break;
                }
                else {
                    $td = $cells.parents("table").find("td[row^='-" + i + "-;'][col*='-" + j + "-;'], th[row^='-" + i + "-;'][col*='-" + j + "-;']");
                    if ($td.length == 1) {
                        var cs = parseInt($td.attr("colspan"));
                        $td.attr("colspan", cs + 1);
                        var rs = $td.attr("row").split(";");
                        for (var k = 0; k < rs.length - 1; k++) pass.push(rs[k]);
                        found = true; break;
                    }
                }
            }
            if (!found) $cells.parents("table").find("tr").eq(i - 1).prepend("<td style='border:1px solid #444;'><br></td>");
        }
    }
    found = false;
    for (var j = col - 1; j > 0; j--) {
        var $col = $cells.parents("table").find("col[col$='-" + j + "-;']");
        if ($col.length == 1) {
            $col.after("<col style='width:100px;'>");
            found = true; break;
        }
    }
    if (!found) $cells.parents("table").find("colgroup").prepend("<col style='width:100px;'>");
    $cells.parents("table").css("width", "+=100");
    updateTableResizable();

}

function pasteHtmlAtCaret(html) {
    var sel, range2;
    if (window.getSelection) {
        // IE9 and non-IE
        sel = window.getSelection();
        if (sel.getRangeAt && sel.rangeCount) {
            range2 = sel.getRangeAt(0);
            range2.deleteContents();

            // Range.createContextualFragment() would be useful here but is
            // only relatively recently standardized and is not supported in
            // some browsers (IE9, for one)
            var el = document.createElement("div");
            el.innerHTML = html;
            var frag = document.createDocumentFragment(), node, lastNode;
            while ((node = el.firstChild)) {
                lastNode = frag.appendChild(node);
            }
            range2.insertNode(frag);

            // Preserve the selection
            if (lastNode) {
                range2 = range2.cloneRange();
                range2.setStartAfter(lastNode);
                range2.collapse(true);
                sel.removeAllRanges();
                sel.addRange(range2);
            }
        }
    } else if (document.selection && document.selection.type != "Control") {
        // IE < 9
        document.selection.createRange().pasteHTML(html);
    }
}

$(function () {
    
    $("body").append(modal + "<div id='_meResizer'></div>");
    $("#_meTablePadding").modal({ backdrop: 'static', keyboard: false, show: false });
    $(window).resize(function () { set_heights(); });
    relFontCmds = ["undo", "redo"];
    $("#_meHeaderCont").html(menu);
    $("._tableOptMenu").html(tableOpt);
    $("div[contenteditable='true']").blur(function () { if ($(this).html() == "<p><br></p>" || $(this).html() == "<div><br></div>" || $(this).text().trim() == "") $(this).html("<p data-placeholder='1' style='color:#999'>Evrak metnini buraya yazınız</p>"); });
    $("div[contenteditable='true']").on("focus", function (e) {
        if ($(this).children("p").eq(0).data("placeholder") == '1') { $(this).html("<p><br></p>"); focusContent(); }
        //focusContent();
        //e.preventDefault;
    });
    
    setRowColNumbers();
    setResizeable();
    pxCmProp = 16 / $("div[contenteditable='true']").innerWidth();
    set_heights();
    //$("div[contenteditable='true']").eq(0).focus();
    //focusContent();
    $("._tableOptMenu").hide();
    //getCommandsState();
    $("._meOptCont").hide(); $("._meTableCont").hide(); $("._meSelect").attr("optStatus", "closed");

    $("._meTableBtn").hover(function () {
        if (!($(this).hasClass("_meUnsupportedCommand"))) $(this).children("._meTableCont").show();
    }, function () { $(this).children("._meTableCont").hide(); });

    $("._meTableOpt").hover(function () {
        x = $(this).attr("x"), y = $(this).attr("y");
        $("._meTableOpt").each(function () {
            if ($(this).attr("x") <= x && $(this).attr("y") <= y) $(this).addClass("_meTableOptHover");
            $("#_meTableHeader").html(y + "x" + x + " Tablo Ekle");
        });
    }, function () {
        $("._meTableOpt").removeClass("_meTableOptHover");
        $("#_meTableHeader").html("Tablo Ekle");
    });
    
    $("._meSymbolOpt").hover(function () {
        $(this).addClass("_meSymbolOptHover");
    }, function () { $(this).removeClass("_meSymbolOptHover"); });

    $("._mePage").css({ "font-family": "Times New Roman", "font-size": "12pt" });
    $("._meCmd").on("mouseup keyup", function () {
        var cmd = $(this).attr("cmd");
        if (cmd == "undo" || cmd == "redo") {
            document.execCommand(cmd);
            getCommandsState();
        }
        else {
            if ($("._meCellSelected").length == 0) {
                if (document.queryCommandEnabled(cmd)) {
                    document.execCommand(cmd); getCommandsState(); if (inArray(cmd, relFontCmds) != -1) getFontSpecs();
                }
            }
            else {
                $("._meCellSelected").each(function (i, e) {
                    selectCellRange($(e));
                    document.execCommand(cmd);
                }).removeClass("_meCellSelected");
            }
        }
    });
    $("._meBtn[cmd='clear']").on("mouseup", function () {
        tRange = document.createRange();
        if ($("div[contenteditable='true']")[0].firstChild != null) {
            tRange.setStart($("div[contenteditable='true']")[0].firstChild,0);
            tRange.setEnd($("div[contenteditable='true']")[0].lastChild,$("div[contenteditable='true']")[0].lastChild.childNodes.length);
            clearTheSelection();
            window.getSelection().addRange(tRange);
            document.execCommand("delete");
            $("._tableOptMenu").hide(); $("._meBtn[cmd='table']").removeClass("_meUnsupportedCommand");
            //$("div[contenteditable='true']").eq(0).focus();  //focusContent();
        }
    });
    $("._meBtn[cmd='print']").on("mouseup", function () {
        $("#lb_Print").click();
    });
    $("div[contenteditable='true']").on("keyup", function (e) {
        $("font[size]").removeAttr("size").css("font-size", $("._meSelect[cmd='fontSize']").children("._meSelectText").html() + "pt");
        if ($(this).html() == "" || $(this).html() == "<br>") $(this).html("<div><br></div>");
    }).on("mousedown", function (e) { $("._meCellSelected").removeClass("_meCellSelected"); clearTheSelection(); e.stopPropagation(); }).on("paste", function (e) {
        var pastedText = "deneme";
        if (window.clipboardData && window.clipboardData.getData) { // IE
            pastedText = window.clipboardData.getData('Text');
        } else if (e.clipboardData && e.clipboardData.getData) {
            pastedText = e.clipboardData.getData('text/plain');
        }
        else if (e.originalEvent.clipboardData && e.originalEvent.clipboardData.getData) pastedText = e.originalEvent.clipboardData.getData('Text');
        setTimeout(setRowColNumbers, 300);
        setTimeout(setResizeable, 350);
        pasteHtmlAtCaret(pastedText);
        //document.execCommand("insertText", false, pastedText);
        return false;
    });
    $("._meOpt").on("mouseup keyup", function (e) {
        obj = $(this).parents("._meSelect"); $(obj).children("._meSelectText").html($(this).attr("value"));

        val = (obj.attr("cmd") == "fontSize") ? getFontSizeFromPt($(this).attr("value")) : $(this).attr("value");

        if ($("._meCellSelected").length == 0) {
            document.execCommand(obj.attr("cmd"), false, val);
        }
        else {
            $("._meCellSelected").each(function (i, e) {
                selectCellRange($(e));
                document.execCommand(obj.attr("cmd"), false, val);
            }).removeClass("_meCellSelected");
        }


        //document.execCommand(obj.attr("cmd"), false, val);
        if (obj.attr("cmd") == "fontSize") {
            $("font[size]").removeAttr("size").css("font-size", $(this).attr("value") + "pt");
        }
    });

    $("._meSymbolOpt").on("mouseup", function (e) {
        symbol = $(this).html();
        pasteHtmlAtCaret(symbol);
        //document.execCommand("insertText", false, symbol);
    });

    $("._meTableOpt").on("mouseup", function (e) {
        r = $(this).attr("x"), c = $(this).attr("y");
        t = "<table style='border-collapse:collapse; table-layout:fixed; width:16cm' border='0' cellpading='1' cellspacing='0'><colgroup>";
        tw = parseInt($("div[contenteditable='true']").innerWidth() / c) - 3;
        for (j = 0; j < c; j++) {
            t += "<col style='width:" + tw + "px;'>";
        }
        t += "</colgroup>";
        for (i = 0; i < r; i++) {
            t += "<tr>";
            for (j = 0; j < c; j++) {
                t += "<td style='border:1px solid #444;'><br></td>";
            }
            t += "</tr>";
        }
        t += "</table>";
        pasteHtmlAtCaret(t);
        //document.execCommand("insertHtml", false, t);
        var $den = $("div[contenteditable=true] table[srcn!='true']").find("td, th");
        $("._selectedTd").removeClass("_selectedTd");
        $den.eq($den.length - 1).addClass("_selectedTd");
        showTableOptions();
        setRowColNumbers();
        $den.eq($den.length - 1).addClass("_selectedTd");
        setResizeable();

    });
    $(document).on("mouseup", function () {
        if (isDragging) {
            $("._meSelectableCells").removeClass("_meSelectableCells");
            selCell = false;
            isDragging = false;
            document.documentElement.onselectstart = function () { return true; };
        }
    });

    $("div[contenteditable='true'] td, div[contenteditable='true'] th").unbind("mouseup").on("mouseup", function () {
        $("._selectedTd").removeClass("_selectedTd");
        $(this).addClass("_selectedTd");
    });
    $(document).on("mouseup keyup", function () {
        $("div[contenteditable='true'] td, div[contenteditable='true'] th").unbind("mouseup").on("mouseup", function () {
            $("._selectedTd").removeClass("_selectedTd");
            $(this).addClass("_selectedTd");
        });
        showTableOptions();
    });



    $("._tableMeBtn").unbind("mouseup").on("mouseup", function () {
        if (!($(this).hasClass("disabledTableBtn"))) {
            var row = $("._selectedTd").attr("row");
            var col = $("._selectedTd").attr("col");

            var tCmd;
            tCmd = $(this).attr("tCmd");
            var $cells;
            if ($("._meCellSelected").length > 0) {
                $cells = $("._meCellSelected");
            } else {
                $cells = $("._selectedTd");
            }
            if ($cells.length > 0) {
                switch (tCmd) {
                    // silme işlemleri
                    case "deleteTable":
                        $("._selectedTd").parents("table").remove();
                        break;
                    case "deleteRow":
                        var $table = $cells.parents("table");
                        var deletingRows = [];
                        $cells.each(function () {
                            var rows = $(this).attr("row").split(";");
                            for (var i = 0; i < rows.length - 1; i++)
                                if (deletingRows.indexOf(rows[i].substring(1, rows[i].length - 1)) == -1) deletingRows.push(rows[i].substring(1, rows[i].length - 1));
                        });
                        for (var i = 0; i < deletingRows.length; i++) {
                            $table.find("td[row*='-" + deletingRows[i] + "-;'], th[row*='-" + deletingRows[i] + "-;']").each(function () {
                                var rl = $(this).attr("row").split(";");
                                if (rl.length > 2) {
                                    var rs = parseInt($(this).attr("rowspan"));
                                    if (rl[0] == "-" + deletingRows[i] + "-") {
                                        var nRow = "";
                                        for (var j = 1; j < rl.length - 1; j++) nRow += rl[j] + ";";
                                        $(this).attr("row", nRow);
                                        var col = $(this).attr("col").split(";")[0];
                                        col = parseInt(col.substring(1, col.length - 1));
                                        var found = false;
                                        for (var j = col - 1; j > 0; j--) {
                                            var dr = parseInt(deletingRows[i]) + 1;
                                            var $cellAfter = $table.find("td[row^='-" + dr + "-;'][col$='-" + j + "-;'], th[row^='-" + dr + "-;'][col$='-" + j + "-;']");
                                            if ($cellAfter.length == 1) {
                                                found = true;
                                                break;
                                            }
                                        }
                                        if (found) {
                                            $cellAfter[0].after(this);
                                        }
                                        else {
                                            var tr = this.parentNode.nextSibling;
                                            if (tr.hasChildNodes()) tr.insertBefore(this, tr.firstChild);
                                            else tr.appendChild(this);
                                        }
                                    }
                                    if (rs > 2) $(this).attr("rowspan", rs - 1);
                                    else $(this).removeAttr("rowspan");
                                }

                            });
                            $table.find("tr").eq(deletingRows[0] - 1).remove();
                        }
                        $table.find("td, th").eq(0).addClass("_selectedTd");
                        updateTableResizable();
                        break;
                    case "deleteCol":
                        var $table = $cells.parents("table");
                        var deletingCols = [];
                        $cells.each(function () {
                            var cols = $(this).attr("col").split(";");
                            for (var i = 0; i < cols.length - 1; i++)
                                if (deletingCols.indexOf(cols[i].substring(1, cols[i].length - 1)) == -1) deletingCols.push(cols[i].substring(1, cols[i].length - 1));
                        });
                        for (var i = 0; i < deletingCols.length; i++) {
                            var $dc = $table.find("td[col*='-" + deletingCols[i] + "-;'], th[col*='-" + deletingCols[i] + "-;']")
                            $dc.each(function () {
                                var cs = $(this).attr("colspan") === undefined ? 1 : parseInt($(this).attr("colspan"));
                                if (cs > 2) $(this).attr("colspan", cs - 1);
                                else if (cs > 1) $(this).removeAttr("colspan");
                                else $(this).remove();
                            });
                            var $col = $table.find("col[col*='-" + deletingCols[i] + "-;']");
                            cs = $col.attr("span") === undefined ? 1 : parseInt($col.attr("span"));
                            if (cs > 2) $col.attr("span", cs - 1);
                            else if (cs > 1) $col.removeAttr("span");
                            else $col.remove();
                        }
                        $table.find("td, th").eq(0).addClass("_selectedTd");
                        updateTableResizable();
                        break;
                        // satır/sütun ekleme
                    case "addRowtoTop":
                        addRowToTop($cells);
                        break;
                    case "addRowtoBottom":
                        var $lr = $cells.eq($cells.length - 1);
                        var rl = $lr.attr("row").split(";");
                        var lastRow = parseInt(rl[rl.length - 2].substring(1, rl[rl.length - 2].length - 1));
                        $cells2 = $cells.parents("table").find("td[row^='-" + (lastRow + 1) + "-;'], th[row^='-" + (lastRow + 1) + "-;']");
                        if ($cells2.length > 0) addRowToTop($cells2);
                        else {
                            var colSize = parseInt($lr.parents("table").attr("col"));
                            var nTr = $lr[0].parentNode.cloneNode(false);
                            var $trs = $lr.parents("table").find("tr");
                            var tds = "";
                            for (var i = 0; i < colSize; i++) {
                                tds += "<td style='border:1px solid #444;'><br></td>";
                            }
                            $(nTr).html(tds);
                            $trs.eq($trs.length - 1).after($(nTr))
                            updateTableResizable();
                        }
                        break;
                    case "addColtoLeft":
                        addColToLeft($cells);
                        break;
                    case "addColtoRight":
                        var lastCol = 0
                        $cells.each(function () {
                            var cl = $(this).attr("col").split(";");
                            var lastCol2 = parseInt(cl[cl.length - 2].substring(1, cl[cl.length - 2].length - 1));
                            if (lastCol2 > lastCol) { lastCol = lastCol2; $lc = $(this); }
                        });

                        $cells2 = $cells.parents("table").find("td[col^='-" + (lastCol + 1) + "-;'], th[col^='-" + (lastCol + 1) + "-;']");
                        if ($cells2.length > 0) addColToLeft($cells2);
                        else {
                            $cells.parents("table").find("tr").append("<td style='border:1px solid #444;'><br></td>");
                            $cells.parents("table").find("colgroup").append("<col style='width:100px;'>");
                            $cells.parents("table").css("width", "+=100");
                            updateTableResizable();
                        }
                        break;
                        //hücre özelikleri
                    case "mergeCells":
                        if ($cells.length > 1) {
                            var $first = $cells.eq(0), $last = $cells.eq($cells.length - 1);
                            rs = $first.attr("row").split(";");
                            firstRow = parseInt(rs[0].substring(1, rs[0].length - 1));
                            rs = $last.attr("row").split(";");
                            lastRow = parseInt(rs[rs.length - 2].substring(1, rs[rs.length - 2].length - 1));
                            cs = $first.attr("col").split(";");
                            firstCol = parseInt(cs[0].substring(1, cs[0].length - 1));
                            cs = $last.attr("col").split(";");
                            lastCol = parseInt(cs[cs.length - 2].substring(1, cs[cs.length - 2].length - 1));
                            rowSpan = lastRow - firstRow + 1;
                            colSpan = lastCol - firstCol + 1;
                            for (var i = 1; i < $cells.length; i++) {
                                var chtml = $cells.eq(i).html();
                                if (chtml != "" && chtml != " " && chtml != "<br>" && chtml != "&nbsp;") $first.append(" " + chtml);
                            }
                            if (rowSpan > 1) $first.attr("rowspan", rowSpan); else $first.removeAttr("rowspan");
                            if (colSpan > 1) $first.attr("colspan", colSpan); else $first.removeAttr("colspan");
                            $cells.not($first).remove();
                            $("._selectedTd").removeClass("_selectedTd");
                            $cells.eq(0).addClass("_selectedTd");
                            updateTableResizable();
                        }
                        else alert("Hücre birleştirmek için en az iki hücrenin seçilmesi gerekir.");
                        break;
                    case "splitCells":
                        if ($cells.length == 1) {
                            var cs = $cells.attr("colspan") === undefined ? 1 : parseInt($cells.attr("colspan"));
                            var rs = $cells.attr("rowspan") === undefined ? 1 : parseInt($cells.attr("rowspan"));
                            $cells.removeAttr("colspan rowspan");
                            var clon = $cells[0].cloneNode(false); $(clon).html("<br>").removeAttr("row col").removeClass("_selectedTd");
                            var oneTd = clon.outerHTML;
                            if (cs > 1 || rs > 1) {
                                var rn = $cells.attr("row").split(";");
                                var cn = $cells.attr("col").split(";");
                                $cells.attr({ "row": rn[i] + ";", "col": cn[0] + ";" });
                                var addTd = "";
                                for (var j = 1; j < cs; j++) {
                                    addTd += oneTd;
                                }
                                for (var i = 0; i < rs; i++) {
                                    if (i == 0) {
                                        $cells.after(addTd);
                                        addTd += oneTd;
                                    }
                                    else {
                                        var $bc = null;
                                        for (var j = parseInt(cn[0].substring(1, cn[0].length - 1)) - 1; j > 0; j++) {
                                            var $find = $cells.parents("table").find("td[row^='" + rn[i] + "'][col$='-" + j + "-;'], th[row^='" + rn[i] + "'][col$='-" + j + "-;']");
                                            if ($find.length == 1) {
                                                $bc = $find; break;
                                            }
                                        }
                                        if ($bc == null) $cells.parents("table").find("tr").eq(parseInt(rn[i].substring(1, rn[i].length - 1)) - 1).prepend(addTd);
                                        else $bc.after(addTd);
                                    }
                                }
                            }
                            else {
                                var rowAttr = $cells.attr("row");
                                var colAttr = $cells.attr("col");
                                var rn = parseInt(rowAttr.substring(1, rowAttr.length - 2));
                                var cn = parseInt(colAttr.substring(1, colAttr.length - 2));
                                //col ekle
                                $cells.parents("table").find("td[col*='" + colAttr + "']").each(function () {
                                    if (this === $cells[0]) {
                                        $(this).after(oneTd);
                                        var $col = $cells.parents("table").find("col[col='" + colAttr + "']");
                                        var cw = $col.width(); $col.width(cw / 2);
                                        var colClon = $col[0].cloneNode();
                                        $col.after(colClon);
                                    }
                                    else {
                                        var cs = $(this).attr("colspan") === undefined ? 1 : parseInt($(this).attr("colspan"));
                                        $(this).attr("colspan", cs + 1);
                                    }
                                });
                            }
                            updateTableResizable();

                        }
                        else alert("Hücre ayırmak için sadece bir hücrenin seçilmesi gerekir.");
                        break;
                    case "tablePadding":
                        var pLeft = "", pRight = "", pTop = ""; pBottom = "";
                        $cells.each(function (i, e) {
                            if (i == 0) {
                                pLeft = Math.round((parseInt($(e).css("padding-left")) * pxCmProp) * 100) / 100;
                                pRight = Math.round((parseInt($(e).css("padding-right")) * pxCmProp) * 100) / 100;
                                pTop = Math.round((parseInt($(e).css("padding-top")) * pxCmProp) * 100) / 100;
                                pBottom = Math.round((parseInt($(e).css("padding-bottom")) * pxCmProp) * 100) / 100;
                            }
                            else {
                                if (pLeft != "") pLeft = (pLeft == Math.round((parseInt($(e).css("padding-left")) * pxCmProp) * 100) / 100) ? pLeft : "";
                                if (pRight != "") pRight = (pRight == Math.round((parseInt($(e).css("padding-right")) * pxCmProp) * 100) / 100) ? pRight : "";
                                if (pTop != "") pTop = (pTop == Math.round((parseInt($(e).css("padding-top")) * pxCmProp) * 100) / 100) ? pTop : "";
                                if (pBottom != "") pBottom = (pBottom == Math.round((parseInt($(e).css("padding-bottom")) * pxCmProp) * 100) / 100) ? pBottom : "";
                                if (pLeft == "" && pRight == "" && pTop == "" && pBottom == "") return;
                            }
                        });
                        $("#_meCellTop").val(pTop); $("#_meCellBottom").val(pBottom); $("#_meCellLeft").val(pLeft); $("#_meCellRight").val(pRight);
                        $("#_meTablePadding").modal("show");
                        break;
                    case "paddingApply":
                        pTop = $("#_meCellTop").val() + "cm";
                        pLeft = $("#_meCellLeft").val() + "cm";
                        pRight = $("#_meCellRight").val() + "cm";
                        pBottom = $("#_meCellBottom").val() + "cm";

                        $cells.css("padding", pTop + " " + pRight + " " + pBottom + " " + pLeft);
                        $("#_meTablePadding").modal("hide");
                        break;
                        //hücre hizalama
                    case "cellJustifyTopLeft":
                        $cells.css({ "vertical-align": "top", "text-align": "left" });
                        break;

                    case "cellJustifyTopCenter":
                        $cells.css({ "vertical-align": "top", "text-align": "center" });
                        break;

                    case "cellJustifyTopRight":
                        $cells.css({ "vertical-align": "top", "text-align": "right" });
                        break;

                    case "cellJustifyMiddleLeft":
                        $cells.css({ "vertical-align": "middle", "text-align": "left" });
                        break;

                    case "cellJustifyMiddleCenter":
                        $cells.css({ "vertical-align": "middle", "text-align": "center" });
                        break;

                    case "cellJustifyMiddleRight":
                        $cells.css({ "vertical-align": "middle", "text-align": "right" });
                        break;

                    case "cellJustifyBottomLeft":
                        $cells.css({ "vertical-align": "bottom", "text-align": "left" });
                        break;

                    case "cellJustifyBottomCenter":
                        $cells.css({ "vertical-align": "bottom", "text-align": "center" });
                        break;

                    case "cellJustifyBottomRight":
                        $cells.css({ "vertical-align": "bottom", "text-align": "right" });
                        break;
                        //tablo hizalama
                    case "tableJustifyLeft":
                        $cells.parents("table").attr("align", "left");
                        break;

                    case "tableJustifyCenter":
                        $cells.parents("table").attr("align", "center");
                        break;

                    case "tableJustifyRight":
                        $cells.parents("table").attr("align", "right");
                        break;
                    default:
                        alert("tCmd Yok");
                        break;
                }
            }
        }
    });

    $("div[contenteditable='true']").on('keydown', function (e) {
        var selectedLenght = $("._meCellSelected").length;
        if (selectedLenght > 0) {
            if (e.keyCode == 8) {
                $("._meCellSelected").each(function () {
                    var node = this; 
                    while (node.childNodes.length == 1) {
                        if (node.firstChild.nodeType == 3) {
                            break;
                        }
                        node = node.firstChild;
                    }
                    $(node).html("");
                });
            } else if (e.keyCode == 46) {
                console.log("delete e basıldı");
            }
        }
    });

    $("#_meHeaderCont").on({
        "mouseup keyup": function (e) { $("._meOptCont").hide(); $("._meSelect").attr("optStatus", "closed"); e.stopPropagation(); },
        "mousedown keydown": function (e) { e.preventDefault(); e.stopPropagation(); }
    });
    $("._mePage").on("mousedown", function (e) {
        //$("div[contenteditable='true']").eq(0).focus(); //focusContent($(this)); 
        e.preventDefault();
    });
    $("._meSelect").on("mouseup keyup", function (e) { if ($(this).attr("disabled") != "disabled") selectOptions(this); e.stopPropagation(); });

    $("#save").click(function () { alert($("div[contenteditable='true']").html()); });
});