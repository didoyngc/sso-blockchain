(function ($) {
  "use strict";
  
 $(document).on('click', '[ui-nav] a, [data-ui-nav] a', function (e) {
     var $this = $(e.target), $active, $li, $lis;

     var attr = $(this).attr('href');
     if (typeof attr !== typeof undefined && attr !== false) {
        //href attribute u olanlar etkilenmesin
     }
     else { 

    $this.is('a') || ($this = $this.closest('a'));
    
    $li = $this.parent();
    $lis = $li.parents('li');

    $active = $li.closest( "nav" ).find('.active');

    $lis.addClass('active');
    ( $this.next().is('ul') && $li.toggleClass('active') ) || $li.addClass('active');
    
    $active.not($lis).not($li).removeClass('active');
}
    /* if($this.attr('href') && $this.attr('href') !=''){
      $(document).trigger('Nav:changed');
    }*/
  });


  //PAGE LOAD OLDUÐUNDA MENU ANIMATION Ýçin
  // init the active class when page reload\
  var url = location.pathname;
  $('[ui-nav] a, [data-ui-nav] a').filter( function() {
        return url.indexOf( $(this).attr('href') ) != -1;
  }).parents('li').addClass( 'active' ).siblings().removeClass('active');
  if(url == "" || url == "/") $('[ui-nav] a, [data-ui-nav] a').eq(0).parents('li').addClass( 'active' ).siblings().removeClass('active');
})(jQuery);
