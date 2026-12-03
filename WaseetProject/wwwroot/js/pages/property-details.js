// تفاصيل العقار: معرض الصور (نافذة كبيرة + السابق/التالي) ونسخ رابط المشاركة
(function () {
  'use strict';

  var thumbs = Array.prototype.slice.call(document.querySelectorAll('[data-thumb]'));
  var openers = document.querySelectorAll('[data-gallery-open]');
  var dialog = document.getElementById('gallery-dialog');
  var large = document.getElementById('large-image');
  var counter = document.getElementById('large-count');
  var current = 0;

  // لو العقار فيه صورة واحدة مفيش مصغّرات، فبنجمع الصور من أزرار المعرض نفسها
  var sources = thumbs.length
    ? thumbs.map(function (t) { return { src: t.dataset.src, alt: t.dataset.alt }; })
    : Array.prototype.map.call(openers, function (b) { var i = b.querySelector('img'); return { src: i.src, alt: i.alt }; });

  function show(index) {
    if (!sources.length) return;
    current = (index + sources.length) % sources.length;
    large.src = sources[current].src;
    large.alt = sources[current].alt;
    counter.textContent = (current + 1) + ' / ' + sources.length;
    thumbs.forEach(function (t, i) { t.setAttribute('aria-pressed', String(i === current)); });
  }

  function open(index, opener) {
    show(index);
    if (window.WaseetLayout) window.WaseetLayout.openDialog(dialog, opener);
    else if (dialog && dialog.showModal && !dialog.open) dialog.showModal();
  }

  if (dialog && large) {
    openers.forEach(function (b) {
      b.addEventListener('click', function () { open(Number(b.dataset.galleryOpen) || 0, b); });
    });
    thumbs.forEach(function (t, i) {
      t.addEventListener('click', function () { open(i, t); });
    });
    dialog.querySelectorAll('[data-gallery-step]').forEach(function (b) {
      b.disabled = sources.length < 2;
      b.addEventListener('click', function () { show(current + Number(b.dataset.galleryStep)); });
    });
    dialog.addEventListener('keydown', function (e) {
      if (e.key === 'ArrowLeft' || e.key === 'ArrowRight') {
        e.preventDefault();
        show(current + (e.key === 'ArrowLeft' ? 1 : -1));
      }
    });
  }

  // صورة فشل تحميلها: نخبّيها
  document.querySelectorAll('.d-gallery img, .d-thumbnails img').forEach(function (img) {
    img.addEventListener('error', function () { img.hidden = true; }, { once: true });
  });

  var share = document.getElementById('share');
  if (share) {
    share.addEventListener('click', function () {
      var url = new URL(share.dataset.shareUrl, location.origin).href;
      var original = share.innerHTML;
      var done = function (text) {
        share.textContent = text;
        setTimeout(function () { share.innerHTML = original; }, 2000);
      };
      if (navigator.clipboard && navigator.clipboard.writeText) {
        navigator.clipboard.writeText(url).then(function () { done('تم نسخ الرابط'); }, function () { window.prompt('رابط العقار', url); });
      } else {
        window.prompt('رابط العقار', url);
      }
    });
  }
})();
