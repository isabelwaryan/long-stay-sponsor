// Shared by the rescue's two mockup screens: the made-up pets, their portraits and the sparkles.
(function () {
  // Made-up pets. In the app, the reasons come from the model's points table and the date each pet arrived.
  // Never a reason: whether a pet is sterilized. Never shown: a score.
  var PETS = [
    { name: 'Duke', kind: 'dog', facts: '6 years old · mixed breed', here: '4 months', why: 'With you for 4 months', where: 'suggest', look: ['#6b5a50', '#45372f', '#d8c4ae'] },
    { name: 'Rosie', kind: 'dog', facts: '3 years old · mixed breed', here: '2 weeks', why: 'Rosie’s adoption listing has one photo so far', tip: 'A few more photos there would help people get to know her.', where: 'suggest', look: ['#e9c79a', '#b98a55', '#fff6e8'] },
    { name: 'Olive', kind: 'cat', facts: '2 years old · domestic short hair', here: '3 weeks', why: 'Olive’s adoption listing has room for more of her story', tip: 'What does she love? A sentence or two is plenty.', where: 'suggest', look: ['#8d8f94', '#6b6d73', '#eceef0'] },
    { name: 'Pepper', kind: 'cat', facts: '7 months old · domestic short hair', here: '5 days', why: 'Pepper’s adoption listing is ready for a first photo', tip: 'People love to see who they’re helping.', where: 'suggest', look: ['#3f3a3c', '#2b2729', '#5a5456'] },
    { name: 'Clover', kind: 'rabbit', facts: '1 year old · lop', here: '3 months', why: 'With you for 3 months', where: 'suggest', look: ['#cbb299', '#a98c70', '#fff6ea'] },
    { name: 'Biscuit', kind: 'dog', facts: '2 years old · mixed breed', here: '4 months', where: 'pages', given: 78, goal: 120, link: 'sponsor-page.html', look: ['#dca566', '#a9703a', '#fff3df'] },
    { name: 'Maple', kind: 'cat', facts: '5 years old · domestic long hair', here: '6 months', where: 'pages', given: 90, goal: 90, look: ['#e39a55', '#c47831', '#ffeeda'] },
    { name: 'Sunny', kind: 'dog', facts: '10 weeks old · golden retriever', here: '1 week', where: 'rest', look: ['#f0c67c', '#d9a24e', '#fff2d6'] },
    { name: 'Noodle', kind: 'cat', facts: '8 weeks old · Siamese mix', here: '2 weeks', where: 'rest', look: ['#f1e4d1', '#8b6b55', '#fffaf2'] },
    { name: 'Kiwi', kind: 'bird', facts: '1 year old · parakeet', here: '3 weeks', where: 'rest', look: ['#8fcf5b', '#5fa03a', '#f7e04d'] }
  ];

  // Simple portraits on a colored tile, standing in for photos
  var TILE = { dog: '#cdeaf5', cat: '#ffe0d2', rabbit: '#dcefc6', bird: '#fff0bd' };
  function face(p) {
    var a = p.look[0], b = p.look[1], c = p.look[2], eyes = '<g fill="#2f211a"><circle cx="38" cy="50" r="4.6"/><circle cx="62" cy="50" r="4.6"/></g><g fill="#fff"><circle cx="39.6" cy="48.4" r="1.6"/><circle cx="63.6" cy="48.4" r="1.6"/></g>';
    var mouth = '<path d="M50 63v4M42 66q4 5 8 1q4 4 8-1" fill="none" stroke="#2f211a" stroke-width="2.2" stroke-linecap="round"/>', art;
    if (p.kind === 'dog') art = '<ellipse cx="50" cy="54" rx="31" ry="30" fill="' + a + '"/><path d="M50 25q5 12 6 24q10 6 8 16q-4 17-14 17t-14-17q-2-10 8-16q1-12 6-24Z" fill="' + c + '"/><path d="M30 27Q13 24 11 46Q11 68 20 68Q28 66 29 48Q30 36 36 30Z" fill="' + b + '"/><path d="M70 27Q87 24 89 46Q89 68 80 68Q72 66 71 48Q70 36 64 30Z" fill="' + b + '"/>' + eyes + '<path d="M43 58q7-4 14 0q0 6-7 6.500t-7-6.500Z" fill="#2f211a"/>' + mouth;
    else if (p.kind === 'cat') art = '<path d="M21 46L22 16L42 28ZM79 46L78 16L58 28Z" fill="' + b + '"/><path d="M26 34L27 23L36 29ZM74 34L73 23L64 29Z" fill="#f2a79b"/><ellipse cx="50" cy="54" rx="32" ry="28" fill="' + a + '"/><ellipse cx="50" cy="66" rx="15" ry="12" fill="' + c + '"/><path d="M50 27v9M42 28l2 8M58 28l-2 8" stroke="' + b + '" stroke-width="3.500" stroke-linecap="round"/><g fill="#a9cf6a"><ellipse cx="37" cy="51" rx="6.500" ry="7"/><ellipse cx="63" cy="51" rx="6.500" ry="7"/></g><g fill="#2f211a"><ellipse cx="37" cy="51" rx="2.800" ry="5.800"/><ellipse cx="63" cy="51" rx="2.800" ry="5.800"/></g><path d="M46 60h8l-4 4Z" fill="#e58377"/>' + mouth + '<path d="M30 63l-14-2M30 67l-13 3M70 63l14-2M70 67l13 3" stroke="#fff" stroke-width="1.500" stroke-linecap="round"/>';
    else if (p.kind === 'rabbit') art = '<path d="M38 34Q20 22 14 44Q10 70 20 76Q30 74 32 52ZM62 34Q80 22 86 44Q90 70 80 76Q70 74 68 52Z" fill="' + b + '"/><ellipse cx="50" cy="55" rx="27" ry="28" fill="' + a + '"/><ellipse cx="50" cy="68" rx="15" ry="13" fill="' + c + '"/>' + eyes + '<path d="M46 60h8l-4 4Z" fill="#e58377"/>' + mouth;
    else art = '<path d="M50 14Q80 16 80 54Q80 90 50 92Q20 90 20 54Q20 16 50 14Z" fill="' + a + '"/><path d="M50 14Q77 16 78 46Q64 58 50 50Q36 58 22 46Q23 16 50 14Z" fill="' + p.look[2] + '"/><path d="M22 60Q30 88 44 90Q24 88 20 62ZM78 60Q70 88 56 90Q76 88 80 62Z" fill="' + b + '"/><g fill="#2f211a"><circle cx="37" cy="38" r="4.200"/><circle cx="63" cy="38" r="4.200"/></g><path d="M43 41q7-6 14 0q0 10-7 15q-7-5-7-15Z" fill="#ef9a3a"/>';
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

  window.Mock = { pets: PETS, face: face, shower: shower };
})();
