(function () {
  'use strict';
  var box = document.getElementById('chat-messages');
  var form = document.getElementById('chat-form');
  var input = document.getElementById('chat-body');
  var send = document.getElementById('chat-send');
  if (!box || !form || !input) return;

  var POLL_MS = 5000;
  var pollUrl = box.getAttribute('data-poll-url');
  var lastId = parseInt(box.getAttribute('data-last-id') || '0', 10) || 0;
  var otherLabel = form.getAttribute('data-other') || '';
  var ajax = form.getAttribute('data-ajax') === 'true';
  var tokenInput = form.querySelector('input[name="__RequestVerificationToken"]');
  var busy = false;

  function toast(type, message) {
    if (typeof window.showToast === 'function') window.showToast(type, message);
  }

  function scrollToEnd() { box.scrollTop = box.scrollHeight; }

  function addMessage(m) {
    if (!m || box.querySelector('[data-id="' + m.id + '"]')) return;
    var empty = document.getElementById('chat-empty');
    if (empty) empty.remove();
    var bubble = document.createElement('div');
    bubble.className = 'c-bubble ' + (m.mine ? 'c-mine' : 'c-theirs');
    bubble.setAttribute('data-id', m.id);
    var who = document.createElement('span');
    who.className = 'c-who';
    who.textContent = m.who || (m.mine ? 'أنت' : otherLabel);
    var text = document.createElement('p');
    text.textContent = m.body;
    var time = document.createElement('time');
    time.textContent = m.time;
    bubble.appendChild(who);
    bubble.appendChild(text);
    bubble.appendChild(time);
    box.appendChild(bubble);
    if (m.id > lastId) lastId = m.id;
  }

  function closeChat() {
    form.hidden = true;
    var closed = document.getElementById('chat-closed');
    if (closed) closed.hidden = false;
  }

  function poll() {
    if (!pollUrl || document.hidden) return;
    fetch(pollUrl + '?after=' + lastId, { headers: { 'Accept': 'application/json' }, credentials: 'same-origin' })
      .then(function (res) { return res.ok ? res.json() : null; })
      .then(function (data) {
        if (!data) return;
        if (data.closed) closeChat();
        if (!data.messages || !data.messages.length) return;
        var nearBottom = box.scrollHeight - box.scrollTop - box.clientHeight < 120;
        data.messages.forEach(addMessage);
        if (nearBottom) scrollToEnd();
      })
      .catch(function () { });
  }

  if (ajax) {
    form.addEventListener('submit', function (event) {
      event.preventDefault();
      if (busy) return;
      var body = input.value.trim();
      if (!body) { toast('warning', 'اكتب رسالتك الأول.'); input.focus(); return; }
      busy = true;
      send.disabled = true;
      var data = new FormData();
      data.append('Body', body);
      fetch(form.action, {
        method: 'POST',
        body: data,
        credentials: 'same-origin',
        headers: { 'Accept': 'application/json', 'RequestVerificationToken': tokenInput ? tokenInput.value : '' }
      })
        .then(function (res) { return res.json().catch(function () { return { ok: false }; }); })
        .then(function (result) {
          if (result && result.ok) {
            addMessage(result.message);
            input.value = '';
            scrollToEnd();
            toast('success', 'اتبعتت رسالتك.');
          } else {
            toast('error', (result && result.error) || 'تعذر إرسال الرسالة. حاول تاني.');
          }
        })
        .catch(function () { toast('error', 'تعذر الاتصال بالسيرفر. حاول تاني.'); })
        .then(function () { busy = false; send.disabled = false; input.focus(); });
    });
  }

  input.addEventListener('keydown', function (event) {
    if (event.key === 'Enter' && !event.shiftKey && !event.isComposing) {
      event.preventDefault();
      if (typeof form.requestSubmit === 'function') form.requestSubmit(); else form.submit();
    }
  });

  scrollToEnd();
  if (pollUrl) setInterval(poll, POLL_MS);
  document.addEventListener('visibilitychange', function () { if (!document.hidden) poll(); });
})();
