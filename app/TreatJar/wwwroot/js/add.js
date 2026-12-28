// Shows the breed list for the chosen kind, or a text box for pets the model doesn't know. Without this script both show.
(function () {
  var kind = document.getElementById('Input_Kind'), breed = document.getElementById('Input_BreedId');
  var groups = [].slice.call(breed.querySelectorAll('optgroup')), usual = { 0: '307', 1: '266' };
  function sort(first) {
    var known = kind.value === '0' || kind.value === '1', had = breed.value;
    document.getElementById('breedBox').hidden = !known;
    document.getElementById('otherBox').hidden = known;
    groups.forEach(function (g) { g.remove(); if (g.dataset.kind === kind.value) breed.appendChild(g); });
    if (known) breed.value = first ? had : usual[kind.value];
  }
  kind.addEventListener('change', function () { sort(false); });
  sort(true);

  // The server's "today" is already tomorrow on a US evening, so use the date where the rescuer is
  var since = document.getElementById('Input_Arrived'), now = new Date();
  var today = now.getFullYear() + '-' + ('0' + (now.getMonth() + 1)).slice(-2) + '-' + ('0' + now.getDate()).slice(-2);
  if (since.value === since.max) since.value = today;
  since.max = today;

  // A double-click shouldn't add the pet twice
  var sent = 0;
  kind.form.addEventListener('submit', function (e) { if (Date.now() - sent < 3000) e.preventDefault(); else sent = Date.now(); });
})();
