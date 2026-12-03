// Nextudy — small progressive enhancements. No external requests; works with JavaScript disabled.
(function () {
  'use strict';

  // Mobile navigation toggle
  var menuButton = document.querySelector('.menu-button');
  var nav = document.querySelector('.primary-nav');
  if (menuButton && nav) {
    menuButton.addEventListener('click', function () {
      var open = menuButton.getAttribute('aria-expanded') !== 'true';
      menuButton.setAttribute('aria-expanded', String(open));
      nav.classList.toggle('is-open', open);
    });
  }

  // Show / hide password
  document.querySelectorAll('.reveal[data-for]').forEach(function (btn) {
    btn.addEventListener('click', function () {
      var input = document.getElementById(btn.getAttribute('data-for'));
      if (!input) return;
      var show = input.type === 'password';
      input.type = show ? 'text' : 'password';
      btn.textContent = show ? 'Hide' : 'Show';
      btn.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
    });
  });

  // Dismissible alerts
  document.querySelectorAll('.alert .close').forEach(function (btn) {
    btn.addEventListener('click', function () { btn.closest('.alert').remove(); });
  });

  // Confirmation for destructive forms: <form data-confirm="Are you sure?">
  document.querySelectorAll('form[data-confirm]').forEach(function (form) {
    form.addEventListener('submit', function (e) {
      if (!window.confirm(form.getAttribute('data-confirm'))) e.preventDefault();
    });
  });

  // Keep "Ends" after "Starts" when the start time changes (session + event forms)
  var start = document.querySelector('[data-start-input]');
  var end = document.querySelector('[data-end-input]');
  if (start && end) {
    var previous = start.value;
    start.addEventListener('change', function () {
      if (!start.value) return;
      var s = new Date(start.value), oldS = previous ? new Date(previous) : null, e = end.value ? new Date(end.value) : null;
      var duration = (oldS && e && e > oldS) ? (e - oldS) : 2 * 60 * 60 * 1000;
      if (end.hasAttribute('data-optional') && !end.value) { previous = start.value; return; }
      var n = new Date(s.getTime() + duration);
      var pad = function (x) { return String(x).padStart(2, '0'); };
      end.value = n.getFullYear() + '-' + pad(n.getMonth() + 1) + '-' + pad(n.getDate()) + 'T' + pad(n.getHours()) + ':' + pad(n.getMinutes());
      previous = start.value;
    });
  }

  // Prevent double submission of join / create forms
  document.querySelectorAll('form[data-once]').forEach(function (form) {
    form.addEventListener('submit', function () {
      var b = form.querySelector('button[type=submit]');
      if (b) setTimeout(function () { b.disabled = true; }, 0);
    });
  });
})();
