(function () {
  'use strict';
  var body = document.getElementById('rpBody');
  var search = document.getElementById('rpSearch');
  var status = document.getElementById('rpStatus');
  var count = document.getElementById('rpCount');
  if (!body) return;
  var rows = Array.prototype.slice.call(body.querySelectorAll('tr.ad-row'));

  function applyFilters() {
    var q = search ? search.value.trim().toLowerCase() : '';
    var f = status ? status.value : 'all';
    var visible = 0;
    var old = document.getElementById('rpEmpty');
    if (old) old.remove();
    rows.forEach(function (row) {
      var text = (row.dataset.title + ' ' + row.dataset.user + ' ' + row.dataset.type).toLowerCase();
      var match = text.indexOf(q) !== -1 && (f === 'all' || row.dataset.status === f);
      row.hidden = !match;
      if (match) visible++;
    });
    if (count) count.textContent = visible + ' ' + (visible === 1 ? 'نتيجة' : 'نتائج');
    if (visible === 0 && rows.length > 0) {
      var tr = document.createElement('tr');
      tr.id = 'rpEmpty';
      var td = document.createElement('td');
      td.colSpan = 7;
      td.className = 'ad-empty';
      td.textContent = 'لا توجد إعلانات مطابقة للبحث.';
      tr.appendChild(td);
      body.appendChild(tr);
    }
  }

  rows.forEach(function (row) {
    row.addEventListener('click', function (event) {
      if (event.target.closest('a, button, form')) return;
      window.location.href = row.dataset.href;
    });
  });

  if (search) search.addEventListener('input', applyFilters);
  if (status) status.addEventListener('change', applyFilters);
})();
