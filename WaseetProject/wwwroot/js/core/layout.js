(function () {
  'use strict';

  var returnFocus = new WeakMap();

  function openDialog(dialog, opener) {
    if (!dialog || dialog.open || typeof dialog.showModal !== 'function') return;
    returnFocus.set(dialog, opener || document.activeElement);
    dialog.showModal();
    document.body.classList.add('w-scroll-locked');
    if (opener && opener.hasAttribute('data-open-dialog')) opener.setAttribute('aria-expanded', 'true');
  }
  window.WaseetLayout = { openDialog: openDialog };

  function initDialogs() {
    document.querySelectorAll('[data-open-dialog]').forEach(function (button) {
      button.addEventListener('click', function () {
        openDialog(document.getElementById(button.dataset.openDialog), button);
      });
    });

    document.querySelectorAll('dialog').forEach(function (dialog) {
      dialog.addEventListener('click', function (event) {
        if (event.target.closest('[data-close-dialog]')) dialog.close();
        if (event.target === dialog) {
          var rect = dialog.getBoundingClientRect();
          if (event.clientX < rect.left || event.clientX > rect.right || event.clientY < rect.top || event.clientY > rect.bottom) dialog.close();
        }
      });
      dialog.addEventListener('close', function () {
        if (!document.querySelector('dialog[open]')) document.body.classList.remove('w-scroll-locked');
        var opener = returnFocus.get(dialog);
        if (opener && opener.hasAttribute('data-open-dialog')) opener.setAttribute('aria-expanded', 'false');
        if (opener && opener.getClientRects().length) opener.focus();
      });
      dialog.addEventListener('keydown', function (event) {
        if (event.key !== 'Tab') return;
        var controls = Array.prototype.filter.call(
          dialog.querySelectorAll('a[href],button:not(:disabled),input,select,textarea,summary,[tabindex="0"]'),
          function (el) { return el.getClientRects().length; });
        var first = controls[0], last = controls[controls.length - 1];
        if (event.shiftKey && document.activeElement === first) { event.preventDefault(); if (last) last.focus(); }
        else if (!event.shiftKey && document.activeElement === last) { event.preventDefault(); if (first) first.focus(); }
      });
    });
  }

  function initSidebar(shell) {
    if (shell === 'public') {
      var menu = window.matchMedia('(max-width: 900px)');
      menu.addEventListener('change', function () {
        if (!menu.matches) { var d = document.getElementById('public-menu'); if (d && d.open) d.close(); }
      });
      return;
    }
    var home = document.querySelector('[data-sidebar-home]');
    var mobile = document.querySelector('[data-sidebar-mobile]');
    var sidebar = document.querySelector('.w-' + shell + '-sidebar');
    var drawer = document.getElementById(shell + '-menu');
    if (!home || !mobile || !sidebar || !drawer) return;

    var media = window.matchMedia('(max-width: ' + (shell === 'admin' ? 780 : 800) + 'px)');
    function relocate() {
      if (!media.matches && drawer.open) drawer.close();
      (media.matches ? mobile : home).append(sidebar);
    }
    media.addEventListener('change', relocate);
    relocate();
  }

  function initDropdowns() {
    document.addEventListener('click', function (event) {
      document.querySelectorAll('.w-dropdown[open]').forEach(function (menu) {
        if (!menu.contains(event.target) || event.target.closest('a')) menu.open = false;
      });
    });
    document.addEventListener('keydown', function (event) {
      if (event.key !== 'Escape') return;
      document.querySelectorAll('.w-dropdown[open]').forEach(function (menu) {
        menu.open = false;
        var summary = menu.querySelector('summary');
        if (summary) summary.focus();
      });
    });
  }

  function cardImageFallback(img) {
    img.hidden = true;
    var holder = img.parentElement && img.parentElement.querySelector('.w-property-image-fallback');
    if (holder) holder.hidden = false;
  }
  function initCardImages() {
    document.addEventListener('error', function (event) {
      var target = event.target;
      if (target && target.tagName === 'IMG' && target.hasAttribute('data-card-image')) cardImageFallback(target);
    }, true);
    document.querySelectorAll('img[data-card-image]').forEach(function (img) {
      if (img.complete && img.naturalWidth === 0) cardImageFallback(img);
    });
  }

  function initContact() {
    var dialog = document.getElementById('contact-dialog');
    if (!dialog) return;
    document.addEventListener('click', function (event) {
      var link = event.target.closest('[data-contact-open]');
      if (!link || event.ctrlKey || event.metaKey || event.shiftKey) return;
      if (!window.matchMedia('(min-width: 621px)').matches) return;
      event.preventDefault();
      openDialog(dialog, link);
      var first = dialog.querySelector('select, textarea, input:not([readonly]):not([type=hidden])');
      if (first) first.focus();
    });
  }

  var shell = document.body.dataset.shell || 'public';
  initDialogs();
  initSidebar(shell);
  initDropdowns();
  initCardImages();
  initContact();
})();
