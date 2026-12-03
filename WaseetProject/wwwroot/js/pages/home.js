// بحث الرئيسية: تبديل شراء/إيجار فقط (الفورم نفسه GET عادي لصفحة التصفح)
(function () {
  'use strict';
  var form = document.getElementById('home-search');
  var hidden = document.getElementById('listing-type');
  if (!form || !hidden) return;

  form.querySelectorAll('[data-transaction]').forEach(function (button) {
    button.addEventListener('click', function () {
      hidden.value = button.dataset.transaction;
      form.querySelectorAll('[data-transaction]').forEach(function (other) {
        var active = other === button;
        other.classList.toggle('w-home-selected', active);
        other.setAttribute('aria-pressed', String(active));
      });
    });
  });
})();
