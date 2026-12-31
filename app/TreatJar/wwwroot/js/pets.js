// Draws each pet's portrait (standing in for a photo), and the sparkles when there's good news.
(function () {
  // Simple portraits on a colored tile, standing in for photos
  var TILE = { dog: '#cdeaf5', cat: '#ffe0d2', rabbit: '#dcefc6', bird: '#fff0bd', guineapig: '#f3dcef', other: '#f3dcef' };
  function face(p) {
    var a = p.look[0], b = p.look[1], c = p.look[2], eyes = '<g fill="#2f211a"><circle cx="38" cy="50" r="4.6"/><circle cx="62" cy="50" r="4.6"/></g><g fill="#fff"><circle cx="39.6" cy="48.4" r="1.6"/><circle cx="63.6" cy="48.4" r="1.6"/></g>';
    var mouth = '<path d="M50 63v4M42 66q4 5 8 1q4 4 8-1" fill="none" stroke="#2f211a" stroke-width="2.2" stroke-linecap="round"/>', art;
    if (p.kind === 'dog') art = '<ellipse cx="50" cy="54" rx="31" ry="30" fill="' + a + '"/><path d="M50 25q5 12 6 24q10 6 8 16q-4 17-14 17t-14-17q-2-10 8-16q1-12 6-24Z" fill="' + c + '"/><path d="M30 27Q13 24 11 46Q11 68 20 68Q28 66 29 48Q30 36 36 30Z" fill="' + b + '"/><path d="M70 27Q87 24 89 46Q89 68 80 68Q72 66 71 48Q70 36 64 30Z" fill="' + b + '"/>' + eyes + '<path d="M43 58q7-4 14 0q0 6-7 6.500t-7-6.500Z" fill="#2f211a"/>' + mouth;
    else if (p.kind === 'cat') art = '<path d="M21 46L22 16L42 28ZM79 46L78 16L58 28Z" fill="' + b + '"/><path d="M26 34L27 23L36 29ZM74 34L73 23L64 29Z" fill="#f2a79b"/><ellipse cx="50" cy="54" rx="32" ry="28" fill="' + a + '"/><ellipse cx="50" cy="66" rx="15" ry="12" fill="' + c + '"/><path d="M50 27v9M42 28l2 8M58 28l-2 8" stroke="' + b + '" stroke-width="3.500" stroke-linecap="round"/><g fill="#a9cf6a"><ellipse cx="37" cy="51" rx="6.500" ry="7"/><ellipse cx="63" cy="51" rx="6.500" ry="7"/></g><g fill="#2f211a"><ellipse cx="37" cy="51" rx="2.800" ry="5.800"/><ellipse cx="63" cy="51" rx="2.800" ry="5.800"/></g><path d="M46 60h8l-4 4Z" fill="#e58377"/>' + mouth + '<path d="M30 63l-14-2M30 67l-13 3M70 63l14-2M70 67l13 3" stroke="#fff" stroke-width="1.500" stroke-linecap="round"/>';
    else if (p.kind === 'rabbit') art = '<g fill="' + a + '"><ellipse cx="38" cy="27" rx="9.5" ry="23" transform="rotate(-9 38 27)"/><ellipse cx="62" cy="27" rx="9.5" ry="23" transform="rotate(9 62 27)"/></g><g fill="#f2b3a6"><ellipse cx="38" cy="28" rx="4.5" ry="16" transform="rotate(-9 38 28)"/><ellipse cx="62" cy="28" rx="4.5" ry="16" transform="rotate(9 62 28)"/></g><ellipse cx="50" cy="61" rx="28" ry="26" fill="' + a + '"/><ellipse cx="50" cy="71" rx="16" ry="12" fill="' + c + '"/>' +
      eyes + '<path d="M45.5 62h9l-4.5 4.5Z" fill="#e58377"/>' + mouth;
    else if (p.kind === 'bird') art = '<path d="M50 14Q80 16 80 54Q80 90 50 92Q20 90 20 54Q20 16 50 14Z" fill="' + a + '"/><path d="M50 14Q77 16 78 46Q64 58 50 50Q36 58 22 46Q23 16 50 14Z" fill="' + p.look[2] + '"/><path d="M22 60Q30 88 44 90Q24 88 20 62ZM78 60Q70 88 56 90Q76 88 80 62Z" fill="' + b + '"/><g fill="#2f211a"><circle cx="37" cy="38" r="4.200"/><circle cx="63" cy="38" r="4.200"/></g><path d="M43 41q7-6 14 0q0 10-7 15q-7-5-7-15Z" fill="#ef9a3a"/>';
    else if (p.kind === 'guineapig') art = '<path d="M50 25Q68 24 76 40Q88 54 87 68Q84 90 50 90T13 68Q12 54 24 40Q32 24 50 25Z" fill="' + a + '"/>' +
      '<path d="M46 25Q32 25 24 40Q17 49 15 60Q30 66 41 54Q46 42 46 25ZM54 25Q68 25 76 40Q83 49 85 60Q70 66 59 54Q54 42 54 25Z" fill="' + b + '"/>' +
      '<path d="M50 23Q56 38 59 52Q74 58 73 72Q69 88 50 88T27 72Q26 58 41 52Q44 38 50 23Z" fill="' + c + '"/>' +
      '<path d="M37 28Q22 20 11 30Q5 38 8 49Q21 50 30 41Q35 36 37 28ZM63 28Q78 20 89 30Q95 38 92 49Q79 50 70 41Q65 36 63 28Z" fill="' + b + '"/><path d="M31 31Q20 27 14 34Q11 39 12 45Q21 45 27 39ZM69 31Q80 27 86 34Q89 39 88 45Q79 45 73 39Z" fill="#f2b3a6"/>' +
      '<path d="M43 29Q41 20 45 15Q46 19 48 20Q48 15 52 12Q52 17 54 19Q57 17 59 18Q59 25 56 30Z" fill="' + c + '"/><g fill="#2f211a"><circle cx="31" cy="53" r="5"/><circle cx="69" cy="53" r="5"/></g><g fill="#fff"><circle cx="32.700" cy="51.300" r="1.800"/><circle cx="70.700" cy="51.300" r="1.800"/></g>' +
      '<path d="M46 63.500q4-2.500 8 0q-.500 4-4 4t-4-4Z" fill="#e58377"/><path d="M50 67.500v4M43.500 71q3 4 6.500 .500q3.500 3.500 6.500-.500" fill="none" stroke="#2f211a" stroke-width="2.200" stroke-linecap="round"/><path d="M29 71l-13-1M29 75l-12 4M71 71l13-1M71 75l12 4" stroke="#fff" stroke-width="1.500" stroke-linecap="round"/>';
    else art = '<g fill="' + b + '"><ellipse cx="50" cy="64" rx="19" ry="15"/><ellipse cx="25" cy="48" rx="8" ry="11"/><ellipse cx="41" cy="33" rx="8" ry="11"/><ellipse cx="59" cy="33" rx="8" ry="11"/><ellipse cx="75" cy="48" rx="8" ry="11"/></g>';
    return '<svg viewBox="0 0 100 100" preserveAspectRatio="xMidYMid slice" aria-hidden="true"><rect width="100" height="100" fill="' + TILE[p.kind] + '"/>' + art + '</svg>';
  }

  var STAR = 'M12 0Q13 11 24 12Q13 13 12 24Q11 13 0 12Q11 11 12 0Z', HEART = 'M12 22C-6 10 4 -2 12 6C20 -2 30 10 12 22Z', TINTS = ['#ffc94a', '#e4573d', '#ff9e7a', '#7fb65a', '#f7b500'];
  function shower(count) {
    if (matchMedia('(prefers-reduced-motion: reduce)').matches) return;
    for (var i = 0; i < count; i++) (function () {
      var s = document.createElementNS('http://www.w3.org/2000/svg', 'svg'), size = 12 + Math.random() * 22, x = Math.random() * innerWidth, dx = Math.random() * 120 - 60, dy = innerHeight * (.5 + Math.random() * .6), time = 2000 + Math.random() * 1400, wait = Math.random() * 2000;
      s.setAttribute('viewBox', '0 0 24 24'); s.setAttribute('width', size); s.setAttribute('height', size); s.setAttribute('class', 'spark'); s.setAttribute('aria-hidden', 'true');
      s.innerHTML = '<path d="' + (Math.random() < .65 ? STAR : HEART) + '" fill="' + TINTS[Math.floor(Math.random() * 5)] + '"/>';
      document.body.appendChild(s);
      s.animate([{ transform: 'translate(' + x + 'px,-40px) scale(.4)', opacity: 1 }, { transform: 'translate(' + (x + dx) + 'px,' + dy + 'px) scale(1) rotate(200deg)', opacity: 0 }], { duration: time, delay: wait, fill: 'both', easing: 'ease-out' });
      setTimeout(function () { s.remove(); }, time + wait + 50);
    })();
  }

  function draw(where) { where.querySelectorAll('span.face').forEach(function (el) {
    var look = el.dataset.look.split(' ');
    if (look.length === 3) el.innerHTML = face({ kind: el.dataset.kind, look: look });
  }); }
  draw(document);
  window.TreatJar = { draw: draw, shower: shower };
  // "Copy link" beside each live page
  document.querySelectorAll('[data-copy]').forEach(function (b) {
    if (!navigator.clipboard) return;       // only works on https and localhost; the page's address bar still does
    b.hidden = false;
    b.addEventListener('click', function () {
      navigator.clipboard.writeText(new URL(b.dataset.copy, location.href).href).then(function () { b.textContent = 'Copied!'; }, function () { b.textContent = 'Try again'; });
      setTimeout(function () { b.textContent = 'Copy link'; }, 2500);
    });
  });
  if (document.querySelector('[data-shower=True]')) shower(130);
  // "How it works" stays folded once someone has folded it
  var how = document.getElementById('how');
  if (how) {
    try { if (localStorage.getItem('howFolded')) how.open = false; } catch (e) { }
    how.addEventListener('toggle', function () { try { if (how.open) localStorage.removeItem('howFolded'); else localStorage.setItem('howFolded', '1'); } catch (e) { } });
  }
})();
