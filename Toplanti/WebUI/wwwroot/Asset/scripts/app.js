(function ($) {
	'use strict';

	  window.app = {
      name: 'ebys',
      setting: {
        folded: false,
        container: false,
        color: 'primary',
        bg: ''
      }
    };

    var setting = 'jqStorage-'+app.name+'-Setting',
        storage = $.localStorage,
        color;
    
    if( storage.isEmpty(setting) ){
        storage.set(setting, app.setting);
    }else{
        app.setting = storage.get(setting);
    }
    var v = window.location.search.substring(1).split('&');
    for (var i = 0; i < v.length; i++)
    {
        var n = v[i].split('=');
        app.setting[n[0]] = (n[1] == "true" || n[1]== "false") ? (n[1] == "true") : n[1];
        storage.set(setting, app.setting);
    }

    setTheme();

    // init
    function setTheme(){

      $('body').removeClass($('body').attr('ui-class')).addClass(app.setting.bg).attr('ui-class', app.setting.bg);
      app.setting.folded ? $('#aside').addClass('folded') : $('#aside').removeClass('folded');
      $('#aside').length == 0 && (app.setting.container ? $('.app-header .navbar, .app-content').addClass('container') : $('.app-header .navbar, .app-content').removeClass('container'));

      $('.switcher input[value="'+app.setting.color+'"]').prop('checked', true);
      $('.switcher input[value="'+app.setting.bg+'"]').prop('checked', true);

      $('[data-target="folded"] input').prop('checked', app.setting.folded);
      $('[data-target="container"] input').prop('checked', app.setting.container);
      
      if(color != app.setting.color){
        uiLoad.remove('css/theme/'+color+'.css');
        uiLoad.load('css/theme/'+app.setting.color+'.css');
        color = app.setting.color;
      }
    }

    // click to switch
    $(document).on('click.setting', '.switcher input', function(e){
      var $this = $(this), $target;
      $target = $this.closest('[data-target]').attr('data-target');
      app.setting[$target] = $this.is(':checkbox') ? $this.prop('checked') : $(this).val();
      storage.set(setting, app.setting);
      setTheme(app.setting);
    });

 

})(jQuery);
//DOCUMNET READY 
$(function () {
    JSLER();
});

//UPDATE PANEL .UPDATE()
try {
     
var prm = Sys.WebForms.PageRequestManager.getInstance();
prm.add_endRequest(function () {
    JSLER();

});
} catch (ext) { }

function JSLER() {
   //$('.fg1 select:not(.manualInit)').select2({ selectOnClose: true, width: '100%', });
   $(".fg1").unbind("click").click(function () {
        $(this).addClass("focused");
        var inpt = jQuery(this).find("input");
        if (inpt) inpt.focus();
        var slct = jQuery(this).find("select");
        if (slct) slct.select2('open');
        //var file = jQuery(this).find("input[type='file']");
        //if (file) { console.log("Burada"); file.click(); }

    });
    $(".fg1").focusin(function () {
        $(this).addClass("focused");
    });
    $(".fg1").focusout(function () {
        $(this).removeClass("focused");
    }); 

    $('[ui-jp], [data-ui-jp]').uiJp();
    $(".txt_hata").parent(".fg1").css("border", "1px solid #d9534f");
    console.log("burada");
 
  
}


function animateHelperObj(obj, style) {
    obj.addClass(style);
    setTimeout(function () { obj.removeClass(style); }, 1000);

}