// The sponsor page: a jar that fills with treats, the pretend checkout, and copying the link.
(function () {
  var $ = function (id) { return document.getElementById(id); };
  var still = matchMedia('(prefers-reduced-motion: reduce)');
  var share = $('share');
  if (share && navigator.clipboard) {
    share.hidden = false;
    share.addEventListener('click', function () {
      navigator.clipboard.writeText(location.origin + location.pathname).then(function () { $('shared').textContent = 'Link copied. Thank you for sharing!'; },
        function () { $('shared').textContent = 'Copy the address at the top of your browser to share.'; });
    });
  }
  var jar = $('jar'), form = $('give'); if (!jar) return;
  var goal = +jar.dataset.goal, given = +jar.dataset.given;
  var seed = 7, rnd = function () { seed = (seed * 16807) % 2147483647; return seed / 2147483647; };

  // The treats, bottom row first; each gift drops more of them in
  // One shape per kind of pet; hearts suit everyone else. Each is about 40 wide, centered on 0,0.
  var FILL = {
    dog: { colors: ['#d99a52', '#c98440', '#e3ab66', '#b87433'], line: '#8f5626', art: 'M-13 -4 A7 7 0 1 0 -21 0 A7 7 0 1 0 -13 4 H13 A7 7 0 1 0 21 0 A7 7 0 1 0 13 -4Z' },
    cat: { colors: ['#f0a27c', '#e88a66', '#f5b896', '#7fb3bd'], line: '#a5583c', art: 'M-21 0 Q-8 -14 9 -2 L21 -9 Q17 0 21 9 L9 2 Q-8 14 -21 0Z', extra: '<circle cx="-12" cy="-2" r="1.9" fill="#3b2a20"/>' },
    rabbit: { colors: ['#f08a35', '#e67a26', '#f69c4e', '#ec8330'], line: '#b3561a', under: '<path d="M11 -2 Q19 -13 25 -9 Q21 -4 26 0 Q21 4 25 9 Q19 13 11 2Z" fill="#6da544" stroke="#4c7a3a" stroke-width="1.5"/>', art: 'M-22 1 Q-4 -10 11 -8 Q18 0 11 8 Q-4 9 -22 1Z', extra: '<path d="M-6 -5v4M3 7V3" stroke="#b3561a" stroke-width="1.6" stroke-linecap="round"/>' },
    any: { colors: ['#e4573d', '#f0806a', '#ffb3a0', '#f7b733'], line: '#a93420', art: 'M0 14 C-28 -4 -12 -20 0 -8 C12 -20 28 -4 0 14Z' }
  };
  var treats;
  // Each treat is dropped at its own angle and rests on whatever is below it. For the settling it counts as a few
  // circles: [distance along its length, radius].
  var LONG = [[-18, 8.5], [-6, 6], [6, 6], [18, 8.5]], ROUND = [[-5, 11], [5, 11]];
  function restingY(circles, x, placed) {
    var y = 400;
    circles.forEach(function (c) {
      var cx = x + c.x, side = Math.min(cx - 29, 211 - cx) - c.r;            // room left before the glass
      if (side < 0) { y = -1; return; }
      var corner = Math.max(0, 31 - c.r - side);                             // the jar's rounded bottom corners
      y = Math.min(y, 240 + Math.sqrt(Math.max(0, Math.pow(31 - c.r, 2) - corner * corner)) - c.y);
      placed.forEach(function (o) {
        var reach = (c.r + o.r) * .78, dx = cx - o.x;
        if (Math.abs(dx) < reach) y = Math.min(y, o.y - Math.sqrt(reach * reach - dx * dx) - c.y);
      });
    });
    return y;
  }
  function fits(circles, x, y) {                                             // under the jar's shoulders and rim
    return circles.every(function (c) {
      var cy = y + c.y, cx = x + c.x, wall = 29 + Math.max(0, 126 - cy) * .62 + c.r;
      return cy - c.r > 84 && cx > wall && cx < 240 - wall;
    });
  }
  function fillJar(kind) {
    var f = FILL[kind], html = '', placed = [], misses = 0; seed = 11;
    while (misses < 25) {
      var turn = kind === 'any' ? rnd() * 100 - 50 : (rnd() + rnd() - 1) * 85, flip = rnd() < .5 ? -1 : 1, a = turn * Math.PI / 180, best = null;
      var circles = (kind === 'any' ? ROUND : LONG).map(function (c) { return { x: c[0] * Math.cos(a), y: c[0] * Math.sin(a), r: c[1] }; });
      for (var n = 0; n < 14; n++) {                                         // of a few random spots, take the lowest
        var x = 40 + rnd() * 160, y = restingY(circles, x, placed);
        if (y > 0 && fits(circles, x, y) && (!best || y > best.y)) best = { x: x, y: y };
      }
      if (!best) { misses++; continue; }
      circles.forEach(function (c) { placed.push({ x: best.x + c.x, y: best.y + c.y, r: c.r }); });
      html += '<g transform="translate(' + best.x.toFixed(1) + ' ' + best.y.toFixed(1) + ') rotate(' + turn.toFixed(0) + ') scale(' + flip + ' 1)"><g class="treat">' + (f.under || '') +
        '<path d="' + f.art + '" fill="' + f.colors[Math.floor(rnd() * 4)] + '" stroke="' + f.line + '" stroke-width="2" stroke-linejoin="round"/>' + (f.extra || '') + '</g></g>';
    }
    $('treats').innerHTML = html;
    treats = document.querySelectorAll('.treat');
  }
  fillJar(jar.dataset.fill);

  function dollars(n) { return '$' + n.toLocaleString('en-US'); }
  function show() {
    var part = Math.min(given / goal, 1), wanted = part === 1 ? treats.length : Math.min(treats.length - 1, Math.ceil(part * treats.length)), drop = 0;
    treats.forEach(function (b, i) {
      var isIn = i < wanted;
      b.style.transitionDelay = isIn && !b.classList.contains('in') ? 250 + 70 * drop++ + 'ms' : '0ms';
      b.classList.toggle('in', isIn);
    });
    jar.setAttribute('aria-valuenow', Math.min(given, goal));
    jar.setAttribute('aria-valuetext', dollars(given) + ' of ' + dollars(goal));
    $('amount').textContent = part === 1 ? 'The jar is full!' : dollars(given) + ' of ' + dollars(goal);
    $('amountNote').textContent = part === 1 ? 'This month is covered. Anything more goes toward next month.' : 'for this month’s food and care';
  }

  var SHAPES = ['M12 0Q13 11 24 12Q13 13 12 24Q11 13 0 12Q11 11 12 0Z', 'M12 0Q13 11 24 12Q13 13 12 24Q11 13 0 12Q11 11 12 0Z',
    'M12 22C-6 10 4 -2 12 6C20 -2 30 10 12 22Z'];
  var TINTS = ['#ffc94a', '#e4573d', '#ff9e7a', '#7fb65a', '#f7b500'];
  function spark(x, y, dx, dy, time, wait) {
    var s = document.createElementNS('http://www.w3.org/2000/svg', 'svg'), size = 12 + Math.random() * 22;
    s.setAttribute('viewBox', '0 0 24 24'); s.setAttribute('width', size); s.setAttribute('height', size); s.setAttribute('class', 'spark'); s.setAttribute('aria-hidden', 'true');
    s.innerHTML = '<path d="' + SHAPES[Math.floor(Math.random() * 3)] + '" fill="' + TINTS[Math.floor(Math.random() * 5)] + '"/>';
    document.body.appendChild(s);
    var at = function (a, b, k, r) { return 'translate(' + (x + a) + 'px,' + (y + b) + 'px) scale(' + k + ') rotate(' + r + 'deg)'; };
    s.animate([{ transform: at(0, 0, 0, 0), opacity: 1 }, { transform: at(dx * .75, dy * .75, 1, 90), opacity: 1, offset: .45 }, { transform: at(dx, dy + 50, .2, 200), opacity: 0 }],
      { duration: time, delay: wait, easing: 'cubic-bezier(.15,.7,.4,1)', fill: 'both' });
    setTimeout(function () { s.remove(); }, time + wait + 50);
  }
  function burst(el, count, reach) {
    if (still.matches) return;
    var b = el.getBoundingClientRect(), x = b.left + b.width / 2, y = b.top + b.height * .35;
    for (var i = 0; i < count; i++) { var a = Math.random() * 6.283, r = reach * (.35 + Math.random() * .65); spark(x, y, Math.cos(a) * r, Math.sin(a) * r - 40, 1100 + Math.random() * 700, Math.random() * 180); }
  }

  var chosen = function (name) { return form.querySelector('input[name=' + name + ']:checked').value; };
  var box = $('checkout'), pay = $('pay');
  form.addEventListener('submit', function (e) {
    if (!box.showModal) return;             // very old browsers: the form still works on its own
    e.preventDefault();
    $('checkoutTitle').textContent = '$' + chosen('amount') + (chosen('often') === 'monthly' ? ' every month' : '') + ' for ' + form.dataset.name;
    pay.textContent = 'Pretend to pay $' + chosen('amount'); pay.disabled = false;
    box.showModal();
  });
  $('cancel').addEventListener('click', function () { box.close(); });
  pay.addEventListener('click', function () {
    pay.disabled = true;
    fetch(form.action, { method: 'POST', body: new FormData(form), headers: { Accept: 'application/json' } })
      .then(function (r) { if (r.status === 400 || r.status === 404 || r.status === 409) { location.reload(); throw 0; } if (!r.ok) throw 1; return r.json(); })
      .then(function (now) {
        var filled = given < goal && now.given >= goal;
        given = now.given; goal = now.goal;
        box.close(); jar.classList.add('open'); setTimeout(function () { jar.classList.remove('open'); }, 1700);
        show();
        $('thanks').textContent = filled ? 'You filled the jar! Thank you from ' + form.dataset.name + '.' : form.dataset.thanks;
        jar.scrollIntoView({ block: 'nearest' });
        burst(jar, filled ? 60 : 34, filled ? 260 : 180);
        if (filled) TreatJar.shower(110);
      })
      .catch(function (why) { if (why === 0) return; box.close(); $('thanks').textContent = 'That didn’t go through. Please try again.'; });
  });
  show();
})();
