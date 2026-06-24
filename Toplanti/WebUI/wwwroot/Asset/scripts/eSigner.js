/* eSigner v1.0 | 2017 Muğla Sıtkı Koçman Üniversitesi */

(function($){
	var pinRegex = /^[0-9]+$/, byteRegex = /^([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5])(,([0-9]|[1-9][0-9]|1[0-9]{2}|2[0-4][0-9]|25[0-5]))/,  settings = { port: 7446 };
	$.getTokensList = $.fn.getTokensList = function(cb){
		$.ajax({
					url: "http://127.0.0.1:"+settings.port,
					type: "POST",
					data: {Process:"List"},
					dataType:"json",
					success: cb,
					error: opts.processError
				});
		
	};
	$.eSigner = $.fn.eSigner = function(fileBytes,options,fileCallback){
		var mouse = {}; mouse.pageX = 0, mouse.pageY = 0;
		if(typeof fileBytes === "string" || typeof fileBytes === "function"){ 
				options = options || {};
				if(typeof options === "function"){
					fileCallback = options;
					options = {};
				}
				if(typeof fileCallback !== "function") fileCallback = function(){};
				var defaults = {
					clickPosition : mouse,
					containerIdentifier: "#_scWindowHtml",
					CardType: "AKIS",
					TcNo: "",
					SignatureType:"ESXLong",
					showCardTypeSelector: false,
					prepareSigner: prepareModal,
					processTokenData: tokenDataProcessor,
					processError: processError 
				};
				if(typeof options !== "object") options = {};
				var opts = $.extend({},defaults,options);
				$.ajax({
					url: "http://127.0.0.1:"+settings.port,
					type: "POST",
					data: {Process:"List",CardType:opts.CardType,TcNo:opts.TcNo},
					dataType:"json",
					beforeSend: opts.prepareSigner,
					success: opts.processTokenData,
					error: opts.processError 
				});
			
		}
		else alert("HATALI SYNTAX");
		
		function processError(){
			var html = "<div id='_scRefresh'></div>";
			html += "<div class='_scInfo'>İmzacı programı çalışmıyor olabilir. Programın açık olduğundan emin olunuz.<br><span style='color:#bd2228'>Eğer program çalışıyor ise lütfen teknik destek alınız.</span></div>";
			$(opts.containerIdentifier).html(html);	
			refreshClicker();
		}
		
		function tokenDataProcessor(data){ 
			removeSpinner();
			var selectedCard = null, selectedCer = null;
			var html = "<div id='_scRefresh'></div>";
			if(data.Response == "OK"){
				html += "<div id='_scCertContainer'><div id='_scCertListHeader'>Sertifika Listesi</div>";
				if(data.ResponseObject.length > 0){
					$(data.ResponseObject).each(function(ind,el){ 
						html += "<div class='_scCertificate' certIndex='"+el.CertIndex+"' ct='"+el.CardType+"' slot='"+el.SlotId+"' tc='"+el.TcNo+"' ed='"+el.ExpireDate+"' sd='"+el.StartDate+"' issuer='"+el.Issuer+"' ns='"+el.NameSurname+"'><i class='_scCertImage' style='margin-right:6px;'></i>"+el.NameSurname+"</div>";	
					});
					
				}
				else html += "<div style='padding: 6px; font-size: 13px; color: #a71010;'>Geçerli bir sertifika bulunamadı.</div>";
				html += "</div>";	
			}
			else if(data.Response.substring(0,3) == "ERR") html += "<div class='_scInfo'><div class='_scErrorCode'>"+data.Response+"</div><div class='_scErrorText'>"+data.ResponseObject+"</div>";
			else html += "<div class='_scInfo'>"+data.Response+"</div>";
			
			$(opts.containerIdentifier).html(html);
			refreshClicker();
			$("._scCertificate").click(function(){
				if(!($(this).hasClass("_scSelectedCert"))){
					selectedCer = $(this);
					//$("._scCertifacate").not(selectedCer).hide(); 
					//$("#_scCertContainer").css({"height":"auto"});
					$("._scCertificate").removeClass("_scSelectedCert");
					selectedCer.addClass("_scSelectedCert");//.append("<div id='_scBackToCerts'></div>");
					//$("#_scCertListHeader").html("Seçilen Sertifika");
					
					addPinBar($(opts.containerIdentifier),$(selectedCer));
					$("#_scBackToCerts").click(function (e) { e.stopPropagation(); $("#_scPinContainer").remove(); selectedCer = null; $("._scCertificate").removeClass("_scSelectedCert").show(); $("#_scBackToCerts").remove(); $("#_scCertListHeader").html("Sertifika Listesi"); });
					if ($("#signWithSignature").length > 0) $("#signWithSignature").remove();
					$("#_scWindowCancel").after("<div id='signWithSignature' class='_scWindowButton approveButton'>İMZALA</div>");
					$("#signWithSignature").click(function () {
						putSpinner(opts.containerIdentifier);
						if(typeof fileBytes === "string") var fb = fileBytes;
						else if(typeof fileBytes === "function") var fb = fileBytes();
						$.ajax({
							url: "http://127.0.0.1:"+settings.port,
							type: "POST",
							data: {Process:"Sign",CardType:selectedCer.attr("ct"),SlotId:selectedCer.attr("slot"),CertIndex:selectedCer.attr("certIndex"),SignatureType:opts.SignatureType,Pin:$("#_scPin").val(),BinaryContent:fb},
							dataType:"json",
							success: function (r) {
							    if (r.Response == "OK") fileCallback(r);
							    else {
							        removeSpinner();
							        var html = "<div id='_scRefresh'></div>";
							        if (r.Response.substring(0, 3) == "ERR") html += "<div class='_scInfo'><div class='_scErrorCode'>" + r.Response + "</div><div class='_scErrorText'>" + r.ResponseObject + "</div>";
							        else html += "<div class='_scInfo'>" + r.Response + "</div>";
							        $(opts.containerIdentifier).html(html);
							        refreshClicker();
							    }
							},
							error: opts.processError 
						});
					});
				}
			});	
			if($("._scCertificate").length == 1) $("._scCertificate").trigger("click");	
		}
		
		function putSpinner(e){
			var h = $(e).height();
			var mt = (h / 2) - 24;
			$(e).append("<div class='_scSpinnerBlocker'><div class='_scSpinner' style='margin-top:"+mt+"px'></div></div>")
		}
		function removeSpinner(){ $("._scSpinnerBlocker").remove(); }
			
		function addPinBar(obj,sc) {
			var pb = "<div id='_scCertDPContainer'><div id='_scCertDetailsContainer'><div class='_scCDPHeader'>Sertifika Sahibi</div><div class='_scCDPField'>"+sc.attr("ns")+"</div><div class='_scCDPHeader'>Sertifikayı Veren</div><div class='_scCDPField'>"+sc.attr("issuer")+"</div><div class='_scCDPHeader'>Kimlik Numarası</div><div class='_scCDPField'>"+sc.attr("tc")+"</div><div class='_scCDPHeader'>Başlangıç Tarihi / Bitiş Tarihi</div><div class='_scCDPField'>"+sc.attr("sd")+" / "+sc.attr("ed")+"</div></div>";
			pb += "<div id='_scPinContainer'>";
			for (var i = 1; i < 10; i++) {
				if ((i % 3) == 1) pb += "<div class='_scPbRow'>";
				pb += "<div class='_scPbNumber' n='" + i + "'>" + i + "</div>";
				if ((i % 3) == 0) pb += "</div>";
			}
			pb += "<div class='_scPbRow' style='margin-bottom:10px;'><div class='_scPbNumber' n='0'>0</div><div class='_scPbNumber _scPbNumberLong' n='d'>Sil</div></div><div><span class='_scCDPHeader'>Pin </span><input type='password' id='_scPin'></div></div></div>"; //<input id='_scSign' type='button' value='İmzala'>
			obj.append(pb); $("#_scPin").focus();
			$("._scPbNumber").click(function() {
				var pObj = $(this); var tbVal = $("#_scPin").val();
				if (pObj.attr("n") == "d") { $("#_scPin").val(tbVal.substr(0,tbVal.length - 1)); }
				else {
					tbVal += pObj.attr("n");
					$("#_scPin").val(tbVal);
				}
			});
			$("#_scPin").on("keyup change",function(){
				var v = $(this).val();
				if(!pinRegex.test(v)){ $(this).val(v.substr(0,(v.length-1))); }
			});
		}
		function closeWindow(w_id){ $("#"+w_id).parent("#_scBlocker").remove();	}
				
		function prepareModal(){
			var wh = $(window).innerHeight(), ww = $(window).innerWidth(), w = 400, h = 500, z = 100000;
			h = ((wh - 10) > h) ? h : (wh - 10);
			w = ((ww - 10) > w) ? w : (ww - 10);
			var t = (wh - h) / 2; 
			var l = (ww - w) / 2;
			if($("#_scBlocker").length > 0) $("#_scBlocker").remove();
			$("<div id='_scBlocker' style='z-index:"+z+"'><div id='_scContainerWindow' style='width:0px; height:0px; top:"+opts.clickPosition.pageY+"px; left:"+opts.clickPosition.pageX+"px; z-index:"+(z+1)+"'><div id='_scWindowHeader'>İmzalama Paneli</div><div id='_scWindowHtml' style='height:"+(h-75)+"px; overflow:auto'></div><div id='_scWindowButtonsContainer'><div id='_scWindowButtons'><div id='_scWindowCancel' class='_scWindowButton'>KAPAT</div></div></div></div>").appendTo("body"); 
			$("#_scContainerWindow").animate({"width":w+"px","height":h+"px","top":t+"px","left":l+"px"},200,function(){ 
				if($("#_scWindowHtml").html() == "") putSpinner(opts.containerIdentifier); 
						/*makeAnimate("#"+id+"_window","rubberBand");
						$("#"+id+"_window").bind('oanimationend animationend webkitAnimationEnd', function() {  
							$("#"+id+"_window").draggable({handle:".window_header",containment: ".blocker",cursor:"move"});
							$("#"+id+"_window").children(".window_html").niceScroll();
							$("#"+id+"_window").children(".window_header").children(".close_window").click(function(){ closeWindow(id+"_window"); });
							$("#"+id+"_window").children(".window_buttons_container").children(".window_buttons").children(".window_cancel").click(function(){ closeWindow(id+"_window"); });
						});*/
						//$("#_scContainerWindow").draggable({handle:"#_scWindowHeader",containment: "#_scBlocker",cursor:"move"});
						//$("#"+id+"_window").children(".window_html").niceScroll();
				$("#_scWindowCancel").click(function(){ closeWindow("_scContainerWindow"); });				
			});
		}
		
		function refreshClicker(){
		    $("#_scRefresh").click(function () {
		        $("#signWithSignature").remove();
				$(opts.containerIdentifier).html(""); putSpinner(opts.containerIdentifier);
				$.ajax({
					url: "http://127.0.0.1:"+settings.port,
					type: "POST",
					data: {Process:"List",CardType:opts.CardType,TcNo:opts.TcNo},
					dataType:"json",
					success: opts.processTokenData,
					error: opts.processError
				});
			});
		}
	};
})( jQuery );