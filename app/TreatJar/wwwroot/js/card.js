// The printable card: its Print button (hidden without JavaScript, when the browser's own menu does the job).
(function () {
  var print = document.getElementById('print');
  print.hidden = false;
  print.addEventListener('click', function () { window.print(); });
})();
