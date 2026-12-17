(function () {
  'use strict';

  var MM = window.MM, $ = MM.$, el = MM.el, C = MM.colors, T = MM.t;

  var GROUPS = {
    platform: { c: '#ffb347', n: { en: 'platform', tr: 'platform' } },
    guard: { c: '#5cc8ff', n: { en: 'guard', tr: 'koru' } }
  };

  var CMDS = [
    { n: 'manage-migration', g: 'platform', d: { en: 'Add an EF Core migration, generate the idempotent SQL script, and verify with check-migration-drift.', tr: 'Bir EF Core migration\'ı ekle, idempotent SQL betiğini üret ve check-migration-drift ile doğrula.' } },
    { n: 'audit-architecture', g: 'guard', d: { en: 'Check the codebase, or the changes of the branch, against the prohibitions that no test enforces.', tr: 'Kod tabanını ya da dalın değişikliklerini, hiçbir testin zorlamadığı yasaklara göre denetler.' } }
  ];

  var RULES = [
    { n: 1, t: { en: 'Platform services', tr: 'Platform servisleri' } },
    { n: 3, t: { en: 'Functional pipeline', tr: 'Fonksiyonel boru hattı' } },
    { n: 4, t: { en: 'Persistence', tr: 'Kalıcılık' } },
    { n: 5, t: { en: 'Endpoints and C#', tr: 'Uç noktalar ve C#' } },
    { n: 6, t: { en: 'Cross-module and events', tr: 'Modüller arası ve olaylar' } },
    { n: 8, t: { en: 'Testing', tr: 'Test' } },
    { n: 9, t: { en: 'Options', tr: 'Options' } },
    { n: 12, t: { en: 'Heavy work', tr: 'Ağır iş' } },
    { n: 14, t: { en: 'Architecture decisions', tr: 'Mimari kararlar' } }
  ];

  var REF = '<ProjectReference Include="..\\..\\Inventory\\Inventory.Domain\\Inventory.Domain.csproj"/>';
  var CSPROJ = 'src/Modules/Products/Products.Endpoints/Products.Endpoints.csproj';
  var HOOKS = {
    edit: {
      note: { en: 'A PostToolUse hook fires after every Edit or Write of a module project file and checks its ProjectReference lines.', tr: 'Bir PostToolUse hook\'u, bir modül proje dosyasının her Edit ya da Write işleminden sonra çalışır ve ProjectReference satırlarını denetler.' },
      lines: [
        { t: '$ edit ' + CSPROJ, c: 't-p', typed: true },
        { t: '  + ' + REF, c: 't-g' },
        { t: '' },
        { t: '⚠️  CROSS-MODULE REFERENCE in Products.Endpoints.csproj: fix before committing:', c: 't-r' },
        { t: '    ' + REF, c: 't-r' },
        { t: '' },
        { t: 'exit 2', c: 't-c' }
      ]
    },
    commit: {
      note: { en: 'A PreToolUse hook intercepts every git commit an agent runs and refuses it while any module project references another module.', tr: 'Bir PreToolUse hook\'u, bir ajanın çalıştırdığı her git commit komutunu yakalar ve herhangi bir modül projesi başka bir modüle referans veriyorsa reddeder.' },
      lines: [
        { t: '$ git commit -m "just this once"', c: 't-p', typed: true },
        { t: '⛔ COMMIT BLOCKED: cross-module references detected:', c: 't-r' },
        { t: '' },
        { t: CSPROJ + ':', c: 't-h' },
        { t: '    ' + REF, c: 't-r' },
        { t: '' },
        { t: 'Remove illegal ProjectReferences before committing.', c: 't-h' },
        { t: '' },
        { t: 'exit 2', c: 't-c' }
      ]
    }
  };

  var palQ = $('#palQ'), palList = $('#palList'), palDetail = $('#palDetail');
  var curCmd = CMDS[0].n;

  function renderPalette() {
    var q = palQ.value.trim().toLowerCase();
    palList.replaceChildren();
    var shown = CMDS.filter(function (c) { return !q || c.n.indexOf(q) >= 0 || T(c.d).toLowerCase().indexOf(q) >= 0; });
    shown.forEach(function (c) {
      var b = el('button', { class: 'pal-item', type: 'button', 'aria-pressed': String(c.n === curCmd), style: '--g:' + GROUPS[c.g].c }, el('i', { text: '●' }), c.n);
      b.addEventListener('click', function () { curCmd = c.n; renderPalette(); });
      palList.appendChild(el('li', null, b));
    });
    var cmd = CMDS.filter(function (c) { return c.n === curCmd; })[0];
    if (!shown.length) {
      palDetail.replaceChildren(el('b', { text: '/' + q }), T({ en: 'No command matches. The repository ships two.', tr: 'Eşleşen komut yok. Depo iki komut sunar.' }));
      return;
    }
    palDetail.style.setProperty('--g', GROUPS[cmd.g].c);
    palDetail.replaceChildren(el('b', { text: '/' + cmd.n }), T(cmd.d), el('small', { text: T(GROUPS[cmd.g].n) }));
  }

  palQ.addEventListener('input', renderPalette);

  var hookTerm = $('#hookTerm'), hookNote = $('#hookNote'), hookKey = 'edit', hookRun = 0;

  async function playHook() {
    var id = ++hookRun, h = HOOKS[hookKey];
    hookNote.textContent = T(h.note);
    hookTerm.replaceChildren();
    for (var i = 0; i < h.lines.length; i++) {
      if (id !== hookRun) return;
      var ln = h.lines[i], span = el('span', { class: ln.c || '' });
      hookTerm.appendChild(span);
      if (ln.typed && !MM.reduced) {
        var caret = el('span', { class: 'caret' });
        hookTerm.appendChild(caret);
        for (var k = 1; k <= ln.t.length; k++) {
          if (id !== hookRun) return;
          span.textContent = ln.t.slice(0, k);
          await new Promise(function (r) { setTimeout(r, 14); });
        }
        caret.remove();
        await MM.sleep(260);
      } else {
        span.textContent = ln.t;
        await MM.sleep(ln.t ? 170 : 40);
      }
      hookTerm.appendChild(document.createTextNode('\n'));
    }
  }

  MM.$$('#hookSeg button').forEach(function (b) {
    b.addEventListener('click', function () {
      hookKey = b.getAttribute('data-hook');
      MM.$$('#hookSeg button').forEach(function (x) { x.setAttribute('aria-checked', String(x === b)); });
      playHook();
    });
  });

  var started = false;
  MM.onVisible($('#hookTerm'), function (v) { if (v && !started) { started = true; playHook(); } }, '-10% 0px');

  function renderRules() {
    var ol = $('#ruleChips');
    ol.replaceChildren();
    RULES.forEach(function (r) {
      ol.appendChild(el('li', { class: 'rchip' }, el('b', { text: '§' + r.n }), T(r.t)));
    });
  }

  MM.onLang(function () { renderPalette(); renderRules(); hookNote.textContent = T(HOOKS[hookKey].note); });
  renderPalette();
  renderRules();
  hookNote.textContent = T(HOOKS[hookKey].note);

  var cv = $('#graphCv'), ctx = cv.getContext('2d');
  var GW = 0, GH = 0, nodes = [], edges = [], gvis = false, gmx = 0, gmy = 0, gtx = 0, gty = 0;
  var PAL = [C.IAM, C.Products, C.Inventory, C.Notifications, C.Outbox, C.BackgroundJobs, '#ece7db'];

  function rgba(hex, a) {
    var n = parseInt(hex.slice(1), 16);
    return 'rgba(' + (n >> 16) + ',' + ((n >> 8) & 255) + ',' + (n & 255) + ',' + a + ')';
  }

  function seedGraph() {
    nodes = [];
    edges = [];
    var centers = PAL.map(function (c, i) {
      return { x: GW * MM.rand(0.38, 0.94), y: GH * MM.rand(0.12, 0.88) };
    });
    var per = Math.round(MM.clamp(GW / 18, 28, 70) / PAL.length);
    PAL.forEach(function (col, ci) {
      for (var i = 0; i < per + 3; i++) {
        var a = Math.random() * 6.283, r = Math.pow(Math.random(), 0.7) * MM.rand(30, 110);
        nodes.push({ bx: centers[ci].x + Math.cos(a) * r, by: centers[ci].y + Math.sin(a) * r * 0.8, cl: ci, ph: Math.random() * 6.283, r: i === 0 ? 5 : MM.rand(1.4, 2.8), z: MM.rand(0.4, 1) });
      }
    });
    nodes.forEach(function (n, i) {
      var near = nodes.map(function (m, j) { return { j: j, d: Math.hypot(m.bx - n.bx, m.by - n.by) }; })
        .filter(function (o) { return o.j !== i; })
        .sort(function (a, b) { return a.d - b.d; })
        .slice(0, 2);
      near.forEach(function (o) { if (o.j > i) edges.push([i, o.j]); });
    });
  }

  function sizeGraph() {
    var r = cv.getBoundingClientRect(), dpr = Math.min(window.devicePixelRatio || 1, 2);
    GW = r.width;
    GH = r.height;
    cv.width = Math.round(GW * dpr);
    cv.height = Math.round(GH * dpr);
    ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
    seedGraph();
  }

  function pos(n, t) {
    return {
      x: n.bx + Math.sin(t * 0.0004 + n.ph) * 7 + gmx * 14 * n.z,
      y: n.by + Math.cos(t * 0.0005 + n.ph) * 6 + gmy * 14 * n.z
    };
  }

  function drawGraph(t) {
    ctx.clearRect(0, 0, GW, GH);
    var P = nodes.map(function (n) { return pos(n, t); });
    ctx.lineWidth = 1;
    edges.forEach(function (e) {
      ctx.strokeStyle = rgba(PAL[nodes[e[0]].cl], 0.2);
      ctx.beginPath();
      ctx.moveTo(P[e[0]].x, P[e[0]].y);
      ctx.lineTo(P[e[1]].x, P[e[1]].y);
      ctx.stroke();
    });
    nodes.forEach(function (n, i) {
      ctx.fillStyle = rgba(PAL[n.cl], 0.9);
      ctx.shadowColor = PAL[n.cl];
      ctx.shadowBlur = n.r > 4 ? 14 : 5;
      ctx.beginPath();
      ctx.arc(P[i].x, P[i].y, n.r, 0, 6.283);
      ctx.fill();
    });
    ctx.shadowBlur = 0;
  }

  function gloop(t) {
    requestAnimationFrame(gloop);
    if (!gvis || document.hidden) return;
    gmx += (gtx - gmx) * 0.05;
    gmy += (gty - gmy) * 0.05;
    drawGraph(t);
  }

  var gbox = $('.graph');
  gbox.addEventListener('pointermove', function (e) {
    var r = gbox.getBoundingClientRect();
    gtx = (e.clientX - r.left) / r.width - 0.5;
    gty = (e.clientY - r.top) / r.height - 0.5;
  });
  MM.onVisible(gbox, function (v) { gvis = v; });
  if ('ResizeObserver' in window) new ResizeObserver(function () { sizeGraph(); if (MM.reduced) drawGraph(0); }).observe(gbox);
  else { sizeGraph(); }
  if (!MM.reduced) requestAnimationFrame(gloop);
})();
