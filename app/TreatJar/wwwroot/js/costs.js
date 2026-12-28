// Keeps the sum up to date while the rescuer types. The adding up itself is done in one place, on the server.
(function () {
  var form = document.getElementById('costs'), sum = document.getElementById('sum'), wait, asked = 0;
  form.addEventListener('input', function () {
    clearTimeout(wait);
    wait = setTimeout(function () {
      var mine = ++asked;
      fetch(location.pathname + '?handler=Sum', { method: 'POST', body: new FormData(form) })
        .then(function (r) { if (!r.ok) throw 0; return r.text(); })
        .then(function (html) { if (mine === asked) sum.innerHTML = html; })
        .catch(function () { /* the Save button still works */ });
    }, 350);
  });
})();
