// The page editor: story starters, shrinking the photo before it's sent, and a live preview drawn by the server.
(function () {
  var $ = function (id) { return document.getElementById(id); };
  var form = $('edit'), story = $('Input_Story'), sheet = $('sheet'), wait, asked = 0, picked = null, ready = null, busy = 0, picks = 0, pressed = null;
  $('file').hidden = $('starters').hidden = false;

  function preview() {
    var mine = ++asked, data = new FormData(form);
    data.delete('Upload');
    fetch(location.pathname + '?handler=Preview', { method: 'POST', body: data })
      .then(function (r) { if (!r.ok) throw 0; return r.text(); })
      .then(function (html) { if (mine === asked) { sheet.innerHTML = html; TreatJar.draw(sheet); showPicked(); } })
      .catch(function () { /* saving still works */ });
  }
  function soon() { clearTimeout(wait); wait = setTimeout(preview, 350); }

  var last = '';
  function cheer() {
    var words = story.value.trim() ? story.value.trim().split(/\s+/).length : 0;
    var say = words < 8 ? '' : words < 25 ? 'Lovely start.' : words <= 90 ? 'That’s just right.' : 'So much to love! The first few sentences matter most.';
    if (say !== last) $('cheer').textContent = last = say;
  }
  story.addEventListener('input', cheer);
  form.addEventListener('input', function (e) { if (e.target.type !== 'file') soon(); });

  $('starters').addEventListener('click', function (e) {
    var b = e.target.closest('[data-start]'); if (!b) return;
    var old = story.value.replace(/\s+$/, '');
    story.value = (old ? old + (/[.!?…]$/.test(old) ? ' ' : '. ') : '') + b.dataset.start;
    story.focus(); story.setSelectionRange(story.value.length, story.value.length);
    cheer(); soon();
  });

  function showPicked() {
    if (!picked) return;
    [$('thumb'), sheet.querySelector('.big')].forEach(function (box) {
      var img = document.createElement('img'); img.className = 'face'; img.src = picked; img.alt = 'The photo you chose';
      box.replaceChildren(img);
    });
  }
  function keep(input) {
    if (!ready) { input.value = ''; return; }
    var files = new DataTransfer(); files.items.add(ready); input.files = files.files;
  }
  // Saving while a photo is still being made smaller waits for it
  function done() { busy = 0; if (pressed) { var button = pressed; pressed = null; button.click(); } }
  form.addEventListener('submit', function (e) {
    if (!busy) return;
    e.preventDefault(); pressed = e.submitter; $('photoSaid').textContent = 'One moment, getting your photo ready…';
  });
  // Drawing the photo again at a smaller size keeps it quick to load, and leaves out where it was taken
  $('photo').addEventListener('change', function () {
    var input = this, file = input.files[0], said = $('photoSaid');
    said.textContent = '';
    keep(input);                            // until the small copy is made, the box holds the last good one, never the original
    if (!file) return;                      // the file window was closed without choosing
    var mine = busy = ++picks;
    var sorry = function () { if (mine !== busy) return; pressed = null; done(); said.textContent = 'We couldn’t open that photo. Could you try another one?'; };
    var url = URL.createObjectURL(file), img = new Image();
    img.onerror = function () { URL.revokeObjectURL(url); sorry(); };
    img.onload = function () {
      var size = Math.min(1, 1000 / Math.max(img.naturalWidth, img.naturalHeight)), c = document.createElement('canvas');
      c.width = Math.max(1, Math.round(img.naturalWidth * size)); c.height = Math.max(1, Math.round(img.naturalHeight * size));
      var g = c.getContext('2d'); g.fillStyle = '#fff'; g.fillRect(0, 0, c.width, c.height); g.drawImage(img, 0, 0, c.width, c.height);
      URL.revokeObjectURL(url);
      (function save(quality) {
        c.toBlob(function (small) {
          if (mine !== busy) return;        // another photo was chosen meanwhile
          if (!small) return sorry();
          if (small.size > 550000 && quality > .4) return save(quality - .15);
          ready = new File([small], 'photo.jpg', { type: 'image/jpeg' }); keep(input);
          if (picked) URL.revokeObjectURL(picked);
          picked = URL.createObjectURL(small); showPicked(); done();
        }, 'image/jpeg', quality);
      })(.85);
    };
    img.src = url;
  });
  cheer();
})();
