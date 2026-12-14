(function () {
  'use strict';

  var ICONS = { success: '✓', error: '!', warning: '!', info: 'i' };
  var TOAST_MS = 4000;

  function toastContainer() {
    var box = document.querySelector('.w-toasts');
    if (!box) {
      box = document.createElement('div');
      box.className = 'w-toasts';
      box.setAttribute('role', 'status');
      box.setAttribute('aria-live', 'polite');
      document.body.appendChild(box);
    }
    return box;
  }

  function wireToast(toast) {
    if (toast.dataset.wired) return;
    toast.dataset.wired = '1';
    var timer;
    function remove() {
      if (toast.dataset.closing) return;
      toast.dataset.closing = '1';
      toast.classList.add('w-toast--out');
      setTimeout(function () { toast.remove(); }, 230);
    }
    function start(ms) { clearTimeout(timer); timer = setTimeout(remove, ms); }
    var close = toast.querySelector('.w-toast-close');
    if (close) close.addEventListener('click', remove);
    toast.addEventListener('mouseenter', function () { clearTimeout(timer); });
    toast.addEventListener('mouseleave', function () { start(2000); });
    toast.addEventListener('focusin', function () { clearTimeout(timer); });
    start(TOAST_MS);
  }

  function showToast(type, message) {
    if (!message) return;
    type = ICONS[type] ? type : 'info';
    var toast = document.createElement('div');
    toast.className = 'w-toast w-toast--' + type;
    var icon = document.createElement('span');
    icon.className = 'w-toast-icon';
    icon.setAttribute('aria-hidden', 'true');
    icon.textContent = ICONS[type];
    var text = document.createElement('p');
    text.className = 'w-toast-text';
    text.textContent = message;
    var close = document.createElement('button');
    close.type = 'button';
    close.className = 'w-toast-close';
    close.setAttribute('aria-label', 'إغلاق الرسالة');
    close.textContent = '×';
    toast.appendChild(icon);
    toast.appendChild(text);
    toast.appendChild(close);
    toastContainer().appendChild(toast);
    wireToast(toast);
  }

  var dialog;
  function buildDialog() {
    if (dialog) return dialog;
    dialog = document.createElement('dialog');
    dialog.className = 'w-modal w-confirm';
    dialog.setAttribute('aria-labelledby', 'w-confirm-title');
    dialog.innerHTML =
      '<div class="w-modal-header"><h2 id="w-confirm-title"></h2></div>' +
      '<div class="w-modal-body">' +
      '<p id="w-confirm-message"></p>' +
      '<label class="w-confirm-reason" hidden><span id="w-confirm-reason-label"></span><textarea maxlength="500"></textarea><span class="w-confirm-error" role="alert"></span></label>' +
      '<div class="w-modal-actions">' +
      '<button type="button" class="w-button w-button--secondary" data-confirm-cancel>إلغاء</button>' +
      '<button type="button" class="w-button w-button--primary" data-confirm-ok>تأكيد</button>' +
      '</div></div>';
    document.body.appendChild(dialog);
    return dialog;
  }

  function showConfirm(options) {
    options = options || {};
    var d = buildDialog();
    var ok = d.querySelector('[data-confirm-ok]');
    var cancel = d.querySelector('[data-confirm-cancel]');
    var reasonBox = d.querySelector('.w-confirm-reason');
    var reasonInput = reasonBox.querySelector('textarea');
    var reasonError = reasonBox.querySelector('.w-confirm-error');

    d.querySelector('#w-confirm-title').textContent = options.title || 'تأكيد';
    d.querySelector('#w-confirm-message').textContent = options.message || 'متأكد؟';
    ok.textContent = options.okText || 'تأكيد';
    ok.className = 'w-button ' + (options.danger ? 'w-button--danger' : 'w-button--primary');
    reasonBox.hidden = !options.reason;
    reasonInput.value = options.reasonDefault || '';
    reasonError.textContent = '';
    d.querySelector('#w-confirm-reason-label').textContent = options.reasonLabel || 'السبب';

    return new Promise(function (resolve) {
      function finish(result) {
        ok.removeEventListener('click', onOk);
        cancel.removeEventListener('click', onCancel);
        d.removeEventListener('cancel', onEsc);
        if (d.open) d.close();
        resolve(result);
      }
      function onOk() {
        if (options.reason) {
          var value = reasonInput.value.trim();
          if (options.reasonRequired && !value) {
            reasonError.textContent = 'اكتب السبب الأول.';
            reasonInput.focus();
            return;
          }
          finish({ confirmed: true, reason: value });
          return;
        }
        finish({ confirmed: true, reason: '' });
      }
      function onCancel() { finish({ confirmed: false }); }
      function onEsc(e) { e.preventDefault(); finish({ confirmed: false }); }
      ok.addEventListener('click', onOk);
      cancel.addEventListener('click', onCancel);
      d.addEventListener('cancel', onEsc);
      if (typeof d.showModal === 'function') d.showModal(); else d.setAttribute('open', '');
      (options.reason ? reasonInput : cancel).focus();
    });
  }

  function initConfirmForms() {
    document.addEventListener('submit', function (event) {
      var form = event.target;
      if (!form || !form.getAttribute) return;
      var message = form.getAttribute('data-confirm');
      if (!message) return;
      if (form.dataset.confirmed === '1') {
        form.dataset.confirmed = '';
        return;
      }
      event.preventDefault();
      var submitter = event.submitter || null;
      var reasonField = form.getAttribute('data-confirm-reason');
      showConfirm({
        title: form.getAttribute('data-confirm-title') || 'تأكيد العملية',
        message: message,
        okText: form.getAttribute('data-confirm-ok') || 'تأكيد',
        danger: form.hasAttribute('data-confirm-danger'),
        reason: !!reasonField,
        reasonRequired: form.hasAttribute('data-reason-required'),
        reasonLabel: form.getAttribute('data-reason-label') || 'السبب',
        reasonDefault: form.getAttribute('data-reason-default') || ''
      }).then(function (result) {
        if (!result.confirmed) return;
        if (reasonField) {
          var input = form.querySelector('[name="' + reasonField + '"]');
          if (!input) {
            input = document.createElement('input');
            input.type = 'hidden';
            input.name = reasonField;
            form.appendChild(input);
          }
          input.value = result.reason;
        }
        form.dataset.confirmed = '1';
        if (typeof form.requestSubmit === 'function') {
          if (submitter && submitter.form === form) form.requestSubmit(submitter); else form.requestSubmit();
        } else {
          form.submit();
        }
      });
    });
  }

  window.showToast = showToast;
  window.showConfirm = showConfirm;

  function init() {
    document.querySelectorAll('.w-toast').forEach(wireToast);
    initConfirmForms();
  }

  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init); else init();
})();
