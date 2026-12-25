// The comic trailers: "intro" the first time, the others at the big moments of the story. The
// panels are film strips and the words are pictures, both made by Tools/Models/trailer.py. The
// game calls JimmyComic.play(name) and waits for isDone(). prepare(name) loads the pictures ahead.
(function () {
  "use strict";

  var FPS = 12, SEEN = "cousin-jimmy-intro";
  var EASE = "cubic-bezier(.16, 1, .3, 1)", BOUNCE = "cubic-bezier(.3, 1.7, .5, 1)";

  // box: left, top, width, height in percent of the page. shape: corners in percent of the box.
  // hold: how long until the next panel, in ms.
  // words: [name, x, y in percent of the panel, width of 540, tilt, delay in ms]
  var SCENES = {};

  SCENES.intro = [
    [
      { name: "i1", frames: 16, size: [760, 400], box: [2.5, 1.5, 95, 26], shape: [0, 0, 100, 0, 100, 92, 0, 100], hold: 2500, time: 900,
        from: "translateY(-115%) rotate(-3deg)",
        words: [["i_best", 27, 92, 245, -2, 500], ["i_cheers", 76, 12, 150, 3, 1100]] },
      { name: "i2", frames: 14, size: [420, 540], box: [2.5, 28, 46.5, 36.5], shape: [0, 5, 100, 0, 94, 100, 0, 96], hold: 2200, time: 750,
        from: "translateX(-120%) skewX(12deg)",
        words: [["i_recipe", 50, 92, 232, -2, 450]] },
      { name: "i3", frames: 14, size: [420, 540], box: [49, 27.2, 48.5, 37], shape: [3, 1, 100, 0, 100, 97, -2.5, 100], hold: 2100, time: 600,
        from: "translateX(120%) rotate(9deg)",
        words: [["i_tiptoe", 50, 10, 190, -5, 350], ["i_key", 60, 91, 150, 2, 1000]] },
      { name: "i4", frames: 14, size: [760, 460], box: [2.5, 65.2, 95, 33.3], shape: [0, 0, 100, 1, 100, 100, 0, 100], hold: 2300, time: 420,
        from: "scale(2.3) rotate(-14deg)",
        words: [["i_empty", 84, 12, 90, 5, 300], ["i_gone", 33, 12, 290, -5, 550]] }
    ],
    [
      { name: "i5", frames: 14, size: [760, 420], box: [2.5, 1.5, 95, 24.5], shape: [0, 0, 100, 0, 100, 100, 0, 90], hold: 2300, time: 420,
        from: "translateX(130%) skewX(-22deg)",
        words: [["i_crooks", 27, 95, 235, -2, 400]] },
      { name: "i6", frames: 12, size: [440, 560], box: [2.5, 26.6, 46, 34.5], shape: [0, 0, 100, 3.5, 92, 100, 0, 97], hold: 1700, time: 380,
        from: "scale(.2) rotate(25deg)",
        words: [["i_click", 50, 90, 205, -6, 250], ["i_nobody", 38, 7, 185, -2, 700]] },
      { name: "i7", frames: 12, size: [440, 560], box: [48, 26.5, 49.5, 34.8], shape: [2, 0, 100, 1.5, 100, 100, -5, 98], hold: 1500, time: 340,
        from: "translateX(120%) rotate(9deg)",
        words: [["i_bread", 70, 90, 155, 4, 300]] },
      { name: "i8", frames: 16, size: [760, 480], box: [2.5, 61.8, 95, 36.7], shape: [0, 0, 100, 3, 100, 100, 0, 100], hold: 1700, time: 320,
        from: "translateX(130%) skewX(28deg)",
        words: [["i_brat", 58, 10, 330, -5, 150], ["i_jump", 25, 90, 110, -4, 600]] },
      { name: "i9", frames: 14, size: [560, 700], box: [7, 9, 86, 78], shape: [0, 1, 100, 0, 99, 100, 1, 99], hold: 5000, time: 700, final: true,
        from: "translateY(-125%) rotate(-16deg)", tilt: -2,
        words: [["i_jimmy", 50, 4, 420, -3, 700], ["i_back", 50, 97, 370, 2, 1700]] }
    ]
  ];

  SCENES.sal = [[
    { name: "s1", frames: 14, size: [760, 480], box: [2.5, 1.5, 95, 33], shape: [0, 0, 100, 0, 100, 94, 0, 100], hold: 2100, time: 500,
      from: "translateX(-130%) skewX(28deg)",
      words: [["s_bang", 72, 11, 270, 5, 200], ["s_miss", 24, 92, 165, -3, 900]] },
    { name: "s2", frames: 12, size: [420, 540], box: [2.5, 35, 58, 44], shape: [0, 3, 100, 0, 95, 100, 0, 97], hold: 2100, time: 420,
      from: "scale(2.3) rotate(-14deg)",
      words: [["s_ok", 128, 14, 170, 3, 350]] },
    { name: "s3", frames: 12, size: [640, 560], box: [5, 44, 90, 51], shape: [0, 2, 100, 0, 99, 99, 1, 100], hold: 5000, time: 600, final: true,
      from: "translateY(-125%) rotate(-16deg)", tilt: 2,
      words: [["s_page", 40, 96, 300, -2, 500], ["s_seven", 77, 6, 160, 3, 1600]] }
  ]];

  SCENES.docks = [[
    { name: "d1", frames: 12, size: [760, 480], box: [2.5, 1.5, 95, 33], shape: [0, 0, 100, 0, 100, 100, 0, 94], hold: 2500, time: 900,
      from: "translateY(-115%) rotate(3deg)",
      words: [["d_sea", 57, 13, 195, 2, 600]] },
    { name: "d2", frames: 14, size: [640, 640], box: [2.5, 34, 95, 36], shape: [0, 0, 100, 5, 100, 96, 0, 100], hold: 2000, time: 420,
      from: "scale(2.3) rotate(-14deg)",
      words: [["d_splash", 70, 14, 300, -7, 450]] },
    { name: "d3", frames: 14, size: [760, 440], box: [2.5, 70, 95, 28.5], shape: [0, 4, 100, 0, 100, 100, 0, 100], hold: 4600, time: 600,
      from: "translateY(110%) rotate(-4deg)",
      words: [["d_wet", 20, 92, 160, -2, 350], ["d_thanks", 60, 5, 165, 3, 1300]] }
  ]];

  SCENES.moretti = [[
    { name: "m1", frames: 12, size: [760, 480], box: [2.5, 1.5, 95, 33], shape: [0, 0, 100, 0, 100, 94, 0, 100], hold: 2300, time: 800,
      from: "translateX(-130%) skewX(28deg)",
      words: [["m_six", 27, 9, 200, -3, 500]] },
    { name: "m2", frames: 12, size: [420, 540], box: [2.5, 35, 58, 44], shape: [0, 3, 100, 0, 95, 100, 0, 97], hold: 2500, time: 650,
      from: "translateX(-120%) skewX(12deg)",
      words: [["m_cards", 126, 14, 180, 3, 500]] },
    { name: "m3", frames: 14, size: [640, 560], box: [5, 44, 90, 51], shape: [0, 2, 100, 0, 99, 99, 1, 100], hold: 5000, time: 500, final: true,
      from: "scale(.2) rotate(25deg)", tilt: 2,
      words: [["m_louie", 50, 5, 380, -4, 400], ["m_house", 50, 97, 370, -1, 1400]] }
  ]];

  SCENES.tony = [[
    { name: "t1", frames: 12, size: [760, 480], box: [2.5, 1.5, 95, 36], shape: [0, 0, 100, 0, 100, 95, 0, 100], hold: 3400, time: 900,
      from: "translateY(-115%) rotate(-3deg)",
      words: [["t_who", 52, 12, 245, 2, 600]] },
    { name: "t2", frames: 12, size: [420, 540], box: [39, 37.5, 58.5, 42], shape: [0, 3, 100, 0, 100, 97, 5, 100], hold: 1900, time: 380,
      from: "scale(2.3) rotate(-14deg)",
      words: [["t_tony", -4, 24, 260, -8, 250]] },
    { name: "t3", frames: 14, size: [640, 560], box: [5, 45, 90, 50], shape: [0, 1, 100, 0, 99, 100, 1, 99], hold: 5000, time: 600, final: true,
      from: "translateX(130%) skewX(-22deg)", tilt: -2,
      words: [["t_sorry", 38, 8, 230, -3, 600], ["t_run", 56, 97, 320, 2, 1600]] }
  ]];

  SCENES.ending = [[
    { name: "e1", frames: 12, size: [760, 420], box: [2.5, 1.5, 95, 28], shape: [0, 0, 100, 0, 100, 92, 0, 100], hold: 2300, time: 500,
      from: "translateX(-130%) skewX(-22deg)",
      words: [["e_bar", 45, 13, 180, -2, 500]] },
    { name: "e2", frames: 12, size: [420, 540], box: [2.5, 30, 46.5, 39.5], shape: [0, 5, 100, 0, 94, 100, 0, 98], hold: 2700, time: 700,
      from: "translateY(-120%) rotate(-9deg)",
      words: [["e_secret", 52, 8, 232, -2, 500]] },
    { name: "e3", frames: 12, size: [420, 540], box: [49, 29.2, 48.5, 40.3], shape: [3, 1, 100, 0, 100, 98, -2.5, 100], hold: 2500, time: 420,
      from: "scale(.2) rotate(25deg)",
      words: [["e_water", 40, 10, 135, 4, 500]] },
    { name: "e4", frames: 16, size: [760, 500], box: [2.5, 70.2, 95, 28.3], shape: [0, 0, 100, 2, 100, 100, 0, 100], hold: 6000, time: 700,
      from: "translateY(110%) rotate(4deg)",
      words: [["e_end", 50, 4, 230, -3, 600], ["e_tony", 38, 93, 350, -1, 1900]] }
  ]];

  var stage = document.querySelector("#stage"), root = document.querySelector("#comic");
  var pictures = {}, waiting = 0, running = false, finished = false, scene = null;
  var still = window.matchMedia && matchMedia("(prefers-reduced-motion: reduce)").matches;
  var next = null, timer = 0, closing = 0;

  function load(name) {
    if (name in pictures) return;
    var image = new Image();
    ++waiting;
    image.onload = function () { --waiting; };
    image.onerror = function () { pictures[name] = null; --waiting; };
    image.src = "comic/" + name + ".webp?b=" + version;
    pictures[name] = image;
  }

  function polygon(shape) {
    var points = [];
    for (var i = 0; i < shape.length; i += 2) points.push(shape[i] + "% " + shape[i + 1] + "%");
    return "polygon(" + points.join(",") + ")";
  }

  // The picture is cut along the same shape, a few pixels smaller, so the black behind it is the border.
  function inner(shape, width, height, line) {
    var out = [];
    for (var i = 0; i < 8; i += 2) {
      var left = i === 0 || i === 6, top = i < 4;
      out.push(shape[i] + (left ? 1 : -1) * line / width * 100, shape[i + 1] + (top ? 1 : -1) * line / height * 100);
    }
    return polygon(out);
  }

  function animate(element, from, to, time, ease, delay) {
    if (!element.animate) {
      Object.keys(to).forEach(function (key) { element.style[key] = to[key]; });
      return;
    }
    element.animate([from, to], { duration: still ? 1 : time, easing: ease, delay: still ? 0 : delay || 0, fill: "both" });
  }

  function film(panel, canvas) {
    var strip = pictures[panel.name], context = canvas.getContext("2d");
    var w = panel.size[0], h = panel.size[1], start = 0, last = -1;
    if (!strip) return;

    function draw(frame) {
      // Cover the panel, whatever shape the screen gives it.
      var fit = Math.max(canvas.width / w, canvas.height / h);
      var sw = canvas.width / fit, sh = canvas.height / fit;
      context.drawImage(strip, frame % 4 * w + (w - sw) / 2, Math.floor(frame / 4) * h + (h - sh) / 2, sw, sh, 0, 0, canvas.width, canvas.height);
    }

    function tick(now) {
      if (!running) return;
      start = start || now;
      var frame = still ? panel.frames - 1 : Math.min(panel.frames - 1, Math.floor((now - start) / 1000 * FPS));
      if (frame !== last) draw(last = frame);
      if (frame < panel.frames - 1) requestAnimationFrame(tick);
    }
    draw(0);
    requestAnimationFrame(tick);
  }

  function show(panel, page) {
    var u = stage.clientWidth / 540;
    var width = stage.clientWidth * panel.box[2] / 100, height = stage.clientHeight * panel.box[3] / 100;

    if (panel.final) {
      var shade = document.createElement("div");
      shade.className = "shade";
      page.appendChild(shade);
      shade.offsetWidth;
      shade.style.opacity = 1;
    }

    var holder = document.createElement("div");
    holder.className = panel.final ? "panel final" : "panel";
    ["left", "top", "width", "height"].forEach(function (side, i) { holder.style[side] = panel.box[i] + "%"; });

    var frame = document.createElement("div"), canvas = document.createElement("canvas");
    var sharp = Math.min(window.devicePixelRatio || 1, 2);
    frame.className = "frame";
    frame.style.clipPath = polygon(panel.shape);
    canvas.width = Math.round(width * sharp);
    canvas.height = Math.round(height * sharp);
    canvas.style.clipPath = inner(panel.shape, width, height, 4.5 * u);
    frame.appendChild(canvas);
    holder.appendChild(frame);
    page.appendChild(holder);
    film(panel, canvas);

    animate(holder, { transform: panel.from, opacity: 1 }, { transform: "rotate(" + (panel.tilt || 0) + "deg)", opacity: 1 }, panel.time, EASE);

    panel.words.forEach(function (word) {
      if (!pictures[word[0]]) return;
      var spot = document.createElement("div"), image = pictures[word[0]].cloneNode();
      spot.className = "word";
      spot.style.left = word[1] + "%";
      spot.style.top = word[2] + "%";
      image.style.setProperty("--w", word[3]);
      image.alt = "";
      image.draggable = false;
      spot.appendChild(image);
      holder.appendChild(spot);
      animate(image, { transform: "scale(0) rotate(" + (word[4] - 20) + "deg)", opacity: 1 }, { transform: "scale(1) rotate(" + word[4] + "deg)", opacity: 1 }, 380, BOUNCE, word[5]);
    });
  }

  function after(ms, action) {
    clearTimeout(timer);
    next = action;
    timer = setTimeout(action, ms);
  }

  function run(pageNumber, panelNumber, page) {
    if (!running) return;

    if (panelNumber === scene[pageNumber].length) {
      if (pageNumber === scene.length - 1) return finish();

      // The next page lies under the one that is turned.
      var fresh = newPage(page);
      page.classList.add("turned");
      return after(380, function () { run(pageNumber + 1, 0, fresh); });
    }

    var panel = scene[pageNumber][panelNumber];
    show(panel, page);
    after(panel.hold, function () { run(pageNumber, panelNumber + 1, page); });
  }

  function newPage(before) {
    var page = document.createElement("div");
    page.className = "page";
    root.insertBefore(page, before || root.firstChild);
    return page;
  }

  function finish() {
    if (!running) return;
    running = false;
    clearTimeout(timer);
    window.removeEventListener("keydown", onKey, true);
    window.removeEventListener("keyup", stop, true);
    finished = true;
    if (scene === SCENES.intro) try { localStorage.setItem(SEEN, "1"); } catch (error) { }
    root.style.opacity = 0;
    closing = setTimeout(function () { root.hidden = true; root.innerHTML = ""; }, 380);
    document.querySelector("#unity-canvas").focus();
  }

  // The game must not see taps and keys that are meant for the comic.
  function stop(event) { event.stopImmediatePropagation(); }

  function onKey(event) {
    stop(event);
    if (event.repeat) return;
    if (event.key === "Escape") finish();
    else if (event.key === " " || event.key === "Enter" || event.key === "ArrowRight") next();
  }

  function prepare(name) {
    (SCENES[name] || []).forEach(function (page) {
      page.forEach(function (panel) {
        load(panel.name);
        panel.words.forEach(function (word) { load(word[0]); });
      });
    });
  }

  // Slow connection: rather go on with the game than wait for the pictures for long.
  function play(name) {
    if (running) return;
    scene = SCENES[name];
    finished = !scene;
    if (finished) return;
    prepare(name);
    var patience = 6000, started = Date.now();

    (function check() {
      if (waiting === 0) begin();
      else if (Date.now() - started >= patience) finished = true;
      else setTimeout(check, 100);
    })();
  }

  function resize() { root.style.setProperty("--u", stage.clientWidth / 540 + "px"); }

  function begin() {
    if (!pictures[scene[0][0].name]) {
      finished = true;
      return;
    }

    running = true;
    clearTimeout(closing);
    root.innerHTML = "";
    resize();

    var skip = document.createElement("button");
    skip.id = "skip";
    skip.textContent = "Skip \u25b8\u25b8";
    skip.onclick = function (event) { event.stopPropagation(); finish(); };
    root.appendChild(skip);

    window.addEventListener("keydown", onKey, true);
    window.addEventListener("keyup", stop, true);

    root.hidden = false;
    root.style.opacity = 1;
    run(0, 0, newPage());
  }

  // A tap brings in the next panel right away.
  root.onclick = function () { if (running && next) next(); };
  ["mousedown", "mouseup", "touchstart", "touchend", "pointerdown", "pointerup"].forEach(function (kind) {
    root.addEventListener(kind, function (event) { event.stopPropagation(); }, { passive: true });
  });
  window.addEventListener("resize", resize);

  // Loads the first comic along with the game, but only for people who have not seen it.
  try {
    if (!localStorage.getItem(SEEN) && !/[?&]job=/.test(location.search)) prepare("intro");
  } catch (error) { }

  window.JimmyComic = { play: play, prepare: prepare, isDone: function () { return finished; } };
})();
