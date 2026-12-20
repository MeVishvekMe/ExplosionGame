(() => {
  const main = document.querySelector("main");
  const canvas = document.querySelector("canvas");
  const paths = {
    play: "M5 3 L21 12 L5 21 Z",
    settings: "M3 6h7m4 0h7M3 18h3m4 0h11M3 12h12m4 0h2M10 4v4m4-4v4M6 16v4m4-4v4m5-10v4m4-4v4",
    controls: "M6 6h12c3 0 5 12 3 13s-5-3-5-3H8s-3 4-5 3S3 6 6 6ZM6 11h4M8 9v4m7-1h.1M18 10h.1",
    trophy: "M7 4h10v6a5 5 0 0 1-10 0ZM7 6H3q0 6 5 6m9-6h4q0 6-5 6m-4 3v5m-4 0h8",
    expand: "M4 9V4h5m6 0h5v5M4 15v5h5m6 0h5v-5",
    sound: "M3 9h4l5-4v14l-5-4H3Zm13 0q3 3 0 6m3-9q6 6 0 12",
    mute: "M3 9h4l5-4v14l-5-4H3Zm13 0 6 6m0-6-6 6",
    back: "M21 12H4m7-7-7 7 7 7",
    pause: "M8 5v14m8-14v14"
  };
  const icon = key => `<svg viewBox="0 0 24 24" aria-hidden="true"><path d="${paths[key]}"/></svg>`;
  const actions = `<div class="actions">
    <button class="small" data-page="settings">${icon("settings")}Settings</button>
    <button class="small" data-page="controls">${icon("controls")}Controls</button></div>`;
  const back = `<button class="small" data-back>${icon("back")}Back</button>`;
  const slider = (key, label) => `<div><label for="${key}">${label}<output id="${key}Value"></output></label>
    <input type="range" min="0" max="100" id="${key}"></div>`;
  main.insertAdjacentHTML("beforeend", `
    <button id="pause" class="square" aria-label="Pause" hidden>${icon("pause")}</button>
    <div id="overlay">
      <section class="panel" id="home">
        <h1 class="logo" aria-label="Explosion Game">
          <svg viewBox="0 0 520 207" aria-hidden="true">
            <g fill="#055d9c" transform="translate(0 8)">
              <text x="260" y="94" text-anchor="middle" textLength="502" lengthAdjust="spacingAndGlyphs">EXPLOSION</text>
            </g>
            <text x="260" y="94" text-anchor="middle" fill="#fffdf3" textLength="502" lengthAdjust="spacingAndGlyphs">EXPLOSION</text>
            <text x="260" y="196" text-anchor="middle" fill="#d83119" textLength="310" lengthAdjust="spacingAndGlyphs">GAME</text>
            <text x="260" y="188" text-anchor="middle" fill="#ffbe25" textLength="310" lengthAdjust="spacingAndGlyphs">GAME</text>
            <path fill="#39efff" d="M18 125H88L84 139H40Z M40 148H82L79 160H58Z M432 125H502L480 139H428Z M427 148H469L451 160H424Z"/>
          </svg>
        </h1>
        <div class="hero">Endless survival</div>
        <button class="primary" id="play">${icon("play")}Play</button>
        ${actions}
        <div class="record">${icon("trophy")}Best score <strong id="record">0</strong></div>
      </section>
      <section class="panel" id="settings" hidden>
        <h2>Settings</h2>
        <div class="options">
          ${slider("music","Music")}${slider("effects","Sound effects")}
          <label>Mute all<input type="checkbox" id="muted"></label>
          <label>Camera shake<input type="checkbox" id="shake"></label>
        </div>${back}
      </section>
      <section class="panel" id="controls" hidden>
        <h2>Controls</h2>
        <dl class="controls">
          <div><dt>Move</dt><dd>WASD / Arrows</dd></div>
          <div><dt>Aim and fire</dt><dd>Hold left click</dd></div>
          <div><dt>Dash</dt><dd>Right click / Space</dd></div>
          <div><dt>Slash / block shots</dt><dd>F</dd></div>
          <div><dt>Pistol / shotgun</dt><dd>1 / 2</dd></div>
          <div><dt>Reload</dt><dd>R</dd></div>
          <div><dt>Pause</dt><dd>Esc / P</dd></div>
        </dl>
        <p class="tip">Kills recharge your dash. Every fifth kill grants six seconds of rapid fire with unlimited ammo.</p>${back}
      </section>
      <section class="panel" id="paused" hidden>
        <h2>Paused</h2>
        <button class="primary" id="resume">${icon("play")}Resume</button>
        ${actions}
        <button class="link" data-home>Main menu</button>
      </section>
      <section class="panel" id="over" hidden>
        <h2>Game over</h2>
        <div class="stats"><span>Wave<strong id="wave"></strong></span><span>Score<strong id="kills"></strong></span><span>Best<strong id="best"></strong></span></div>
        <button class="primary" id="retry">${icon("play")}Play again</button>
        <button class="small" data-home>Main menu</button>
        <p class="tip">Press R or Enter to restart</p>
      </section>
      <div id="utilities">
        <button class="square" id="sound" aria-label="Mute"></button>
        <button class="square" id="fullscreen" aria-label="Toggle fullscreen">${icon("expand")}</button>
      </div>
      <p role="alert" id="message" hidden></p>
    </div>`);

  const byId = id => document.getElementById(id);
  const overlay = byId("overlay");
  const play = byId("play");
  let game, page = "home", parent = "home", loading = false;
  let prefs = {music: 25, effects: 75, muted: false, shake: true, best: 0};
  const key = "explosion.preferences.v1";
  try { Object.assign(prefs, JSON.parse(localStorage.getItem(key))); } catch {}
  function save() {
    try { localStorage.setItem(key, JSON.stringify(prefs)); } catch {}
  }
  const track = new Audio();
  track.preload = "none";
  track.loop = true;
  track.src = "music.m4a";
  function startMusic() {
    if (!document.hidden && !prefs.muted && prefs.music && track.paused)
      track.play().catch(() => {});
  }
  function send(method, value) {
    if (game) game.SendMessage("Player", method, value);
  }
  function applySettings() {
    for (const name of ["music", "effects"]) {
      const value = prefs[name];
      byId(name).value = value;
      byId(name).style.setProperty("--value", value + "%");
      byId(name + "Value").textContent = value + "%";
    }
    for (const name of ["muted", "shake"]) byId(name).checked = prefs[name];
    byId("sound").innerHTML = icon(prefs.muted ? "mute" : "sound");
    byId("sound").setAttribute("aria-label", prefs.muted ? "Unmute" : "Mute");
    track.volume = prefs.music / 100;
    track.muted = prefs.muted;
    if (prefs.muted || !prefs.music) track.pause();
    send("SetEffects", prefs.muted ? 0 : prefs.effects / 100);
    send("SetShake", prefs.shake ? 1 : 0);
    byId("record").textContent = prefs.best;
  }
  function change(name, value) {
    prefs[name] = value;
    applySettings();
    save();
    if (name === "music" || name === "muted") startMusic();
  }
  for (const name of ["music","effects"]) {
    byId(name).oninput = e => change(name, Number(e.target.value));
  }
  for (const name of ["shake","muted"]) byId(name).onchange = e => change(name,e.target.checked);
  byId("sound").onclick = () => change("muted",!prefs.muted);
  byId("fullscreen").hidden = !document.fullscreenEnabled;
  byId("fullscreen").onclick = () => {
    if (document.fullscreenElement) document.exitFullscreen();
    else document.documentElement.requestFullscreen().catch(() => {});
  };

  function show(next) {
    page = next;
    overlay.hidden = next === "playing";
    byId("pause").hidden = !overlay.hidden;
    overlay.classList.toggle("compact", next === "over" || next === "paused" ||
      (parent === "paused" && (next === "settings" || next === "controls")));
    for (const panel of overlay.querySelectorAll("section")) panel.hidden = panel.id !== next;
    if (overlay.hidden) canvas.focus();
    else if (document.activeElement !== document.body) document.activeElement.blur();
  }
  for (const button of document.querySelectorAll("[data-page]")) {
    button.onclick = () => {
      if (loading) return;
      parent = page;
      show(button.dataset.page);
    };
  }
  for (const button of document.querySelectorAll("[data-back]")) button.onclick = () => show(parent);
  for (const button of document.querySelectorAll("[data-home]")) button.onclick = () => {
    parent = "home";
    show("home");
  };

  function pause() {
    if (!game || page !== "playing" || loading) return;
    send("SetPaused", 1);
    show("paused");
  }
  function resume() {
    send("SetPaused", 0);
    show("playing");
    startMusic();
  }
  function restart() {
    if (loading || !game) return;
    loading = true;
    game.SendMessage("Player","RestartRun");
  }
  byId("pause").onclick = pause;
  byId("resume").onclick = resume;
  byId("retry").onclick = restart;
  canvas.addEventListener("contextmenu", e => e.preventDefault());
  canvas.addEventListener("pointerdown", startMusic);
  window.addEventListener("keydown", e => {
    if (loading || e.repeat) return;
    const k = e.key.toLowerCase();
    if (k === "escape" || k === "p") {
      if (page === "playing") pause();
      else if (page === "paused") resume();
      else if (k === "escape" && (page === "settings" || page === "controls")) show(parent);
    } else if (page === "over" && (k === "r" || k === "enter")) {
      e.preventDefault();
      restart();
    } else if (page === "home" && k === "enter" && document.activeElement === document.body) play.click();
    if (page === "playing") startMusic();
  }, true);
  window.addEventListener("blur", pause);
  document.addEventListener("visibilitychange", () => {
    if (document.hidden) { pause(); track.pause(); }
    else if (game) startMusic();
  });
  // Wait for both the WebGL runtime and the new player after each scene reload.
  let ready = false;
  function enter() {
    if (!ready || !game) return;
    ready = false;
    loading = false;
    play.disabled = false;
    play.innerHTML = icon("play") + "Play";
    applySettings();
    show("playing");
    startMusic();
    if (document.hidden) pause();
  }
  window.addEventListener("survival-state", ({detail}) => {
    prefs.best = Math.max(prefs.best, detail.best);
    byId("record").textContent = prefs.best;
    save();
    if (detail.ended) {
      byId("kills").textContent = detail.kills;
      byId("wave").textContent = detail.wave;
      byId("best").textContent = prefs.best;
      show("over");
    } else {
      ready = true;
      requestAnimationFrame(enter);
    }
  });
  play.onclick = async () => {
    if (loading) return;
    if (game) return restart();
    loading = true;
    play.disabled = true;
    play.textContent = "Loading 0%";
    try {
      game = await createUnityInstance(canvas, gameConfig, p => {
        play.textContent = "Loading " + Math.floor(p * 100) + "%";
      });
      enter();
    } catch (error) {
      loading = false;
      byId("message").hidden = false;
      byId("message").textContent = String(error);
      play.disabled = false;
      play.textContent = "Retry";
      play.onclick = () => location.reload();
    }
  };
  applySettings();
})();
