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
})();
