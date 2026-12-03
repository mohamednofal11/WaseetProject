// صفحة التصفح: تغيير الترتيب بيرجّع الصفحة بنفس الفلاتر (بدون Page)
(function () {
  'use strict';
  var select = document.querySelector('[data-sort-select]');
  if (!select) return;
  select.addEventListener('change', function () {
    var params = new URLSearchParams(location.search);
    params.set('SortBy', select.value);
    params.delete('Page');
    location.search = params.toString();
  });
})();
