(function () {
  'use strict';
  var form = document.getElementById('checkout-form');
  if (!form) return;
  var number = document.getElementById('card-number');
  var expiry = document.getElementById('card-expiry');
  var cvv = document.getElementById('card-cvv');
  var brand = document.getElementById('card-brand');
  var error = document.getElementById('checkout-error');
  var submit = document.getElementById('checkout-submit');

  function digitsOnly(value) {
    return (value || '').replace(/[٠-٩]/g, function (d) { return String(d.charCodeAt(0) - 1632); }).replace(/\D/g, '');
  }

  function luhn(digits) {
    var sum = 0, dbl = false;
    for (var i = digits.length - 1; i >= 0; i--) {
      var d = +digits[i];
      if (dbl) { d *= 2; if (d > 9) d -= 9; }
      sum += d;
      dbl = !dbl;
    }
    return digits.length >= 12 && sum % 10 === 0;
  }

  number.addEventListener('input', function () {
    var d = digitsOnly(number.value).slice(0, 19);
    number.value = d.replace(/(.{4})/g, '$1 ').trim();
    brand.textContent = /^4/.test(d) ? 'VISA' : /^5[1-5]/.test(d) ? 'MASTERCARD' : /^5078|^9818/.test(d) ? 'MEEZA' : '';
  });

  expiry.addEventListener('input', function () {
    var d = digitsOnly(expiry.value).slice(0, 4);
    expiry.value = d.length > 2 ? d.slice(0, 2) + '/' + d.slice(2) : d;
  });

  cvv.addEventListener('input', function () { cvv.value = digitsOnly(cvv.value).slice(0, 4); });

  form.addEventListener('submit', function (event) {
    error.textContent = '';
    var d = digitsOnly(number.value);
    var exp = expiry.value.split('/');
    var month = parseInt(exp[0], 10);
    var year = parseInt(exp[1], 10);
    var message = '';
    if (!form.elements.CardName.value.trim()) message = 'اكتب الاسم كما هو على البطاقة.';
    else if (!luhn(d)) message = 'رقم البطاقة غير صحيح.';
    else if (!(month >= 1 && month <= 12) || isNaN(year)) message = 'اكتب تاريخ الانتهاء بالشكل MM/YY.';
    else {
      var now = new Date();
      var full = year < 100 ? 2000 + year : year;
      if (full < now.getFullYear() || (full === now.getFullYear() && month < now.getMonth() + 1)) message = 'البطاقة منتهية الصلاحية.';
      else if (cvv.value.length < 3) message = 'رمز CVV غير صحيح.';
    }
    if (message) {
      event.preventDefault();
      error.textContent = message;
      if (typeof window.showToast === 'function') window.showToast('error', message);
      return;
    }
    number.value = d;
    submit.disabled = true;
    submit.textContent = 'جاري الدفع...';
  });
})();
