(function () {
  'use strict';
  var gallery = document.getElementById('ad-gallery');
  var dialog = document.getElementById('ad-lightbox');
  if (!gallery || !dialog || typeof dialog.showModal !== 'function') return;

  var items = Array.prototype.slice.call(gallery.querySelectorAll('.ad-gallery-item'));
  var img = dialog.querySelector('img');
  var current = 0;

  function show(index) {
    if (!items.length) return;
    current = (index + items.length) % items.length;
    var link = items[current];
    img.src = link.getAttribute('href');
    img.alt = link.querySelector('img') ? link.querySelector('img').alt : '';
  }

  items.forEach(function (link, index) {
    link.addEventListener('click', function (event) {
      event.preventDefault();
      show(index);
      if (!dialog.open) dialog.showModal();
    });
  });

  dialog.addEventListener('click', function (event) {
    var target = event.target;
    if (target === dialog || target.hasAttribute('data-close')) { dialog.close(); return; }
    var step = target.getAttribute('data-step');
    if (step) show(current + parseInt(step, 10));
  });

  dialog.addEventListener('keydown', function (event) {
    if (event.key === 'ArrowLeft') show(current + 1);
    else if (event.key === 'ArrowRight') show(current - 1);
  });
})();
