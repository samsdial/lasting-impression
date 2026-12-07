"use strict";

/* =========================================================
   GUARDIANS OF THE WETLAND – E-PORTFOLIO
   Navigation, content rendering and interactive behavior.

   HOW TO UPDATE THE PORTFOLIO
   - Links: set "url" in LINKS (null means "Pending").
   - Video: set VIDEO_URL (YouTube or Microsoft Stream link).
   - Game: set GAME_PATH when the WebGL build is in docs/play/.
   - Reflections: write each member's text in TEAM[].reflection.
   ========================================================= */

/* Final video URL (YouTube or Microsoft Stream). null = pending. */
const VIDEO_URL = null;

/* Relative path of the WebGL build inside docs/. null = pending. */
const GAME_PATH = "play/index.html"; // e.g. "play/index.html"

const REPO_URL = "https://github.com/samsdial/lasting-impression";

/* Team members, roles, Stage 5 contribution and individual reflection. */
const TEAM = [
  {
    name: "Sergio Martínez E",
    github: "samsdial",
    role: "Lead programmer, engine systems and repository",
    contribution: "Game state (Playing, Won, Lost) and scene restart; integration of the end screen; WebGL build and itch.io page; technical and summary reports; AI usage log; final tag v2.0.",
    reflection: null
  },
  {
    name: "Mariana Ramírez",
    github: "marianaramirez2413-dotcom",
    role: "Technical designer (level design)",
    contribution: "Victory condition after the wetland restoration (3-second pause, “Level 1 of 1 completed”); accessibility report with WAVE, axe DevTools and NVDA (WCAG 2.2 / UDL).",
    reflection: null
  },
  {
    name: "Esteban Camargo",
    github: "estebancsar",
    role: "Gameplay programming and character art",
    contribution: "Defeat condition when the third water drop is lost and player stop; tests with three real players with informed consent.",
    reflection: null
  },
  {
    name: "Yisel Sofía Moreno Muñoz",
    github: null,
    role: "Graphics and rendering",
    contribution: "Accessible end screen (dark panel, title by result, statistics, restart instructions); e-portfolio; citizen contribution report.",
    reflection: null
  },
  {
    name: "David Arana",
    github: "DARANA9",
    role: "Sound design",
    contribution: "Victory and defeat sound effects with captions, so every ending has visual and audio feedback; editing of the final video.",
    reflection: null
  }
];

/* Delivery links required by the Stage 5 guide. url null = pending. */
const LINKS = [
  { title: "Final video", detail: "Max. 10 minutes · YouTube institutional or Microsoft Stream", url: VIDEO_URL, icon: "player_walk_1" },
  { title: "Repository", detail: "samsdial/lasting-impression on GitHub", url: REPO_URL, icon: "ground_top_restored" },
  { title: "Final tag v2.0", detail: "Release with the final version of the game", url: null, icon: "finish" },
  { title: "Playable game (itch.io)", detail: "WebGL build published on itch.io", url: "https://impressiongame.itch.io/guardians-of-the-wetland", icon: "player_jump" },
  { title: "Executable (.zip)", detail: "Build uploaded to the evaluation environment", url: null, icon: "trash" },
  { title: "E-portfolio", detail: "This site, published with GitHub Pages", url: "https://samsdial.github.io/lasting-impression/", icon: "seed" }
];

/* Evidence of Stage 5 and where to find it. */
const EVIDENCE = [
  ["Functional prototype with end-game logic", { text: "guardianesDelHumedal/", url: REPO_URL + "/tree/main/guardianesDelHumedal" }, "pending"],
  ["Pull requests and commits in English", { text: "Pull requests (#19 onwards)", url: REPO_URL + "/pulls?q=is%3Apr" }, "progress"],
  ["Technical report (1 page, English)", { text: "Technical report", url: null }, "progress"],
  ["Summary report (English)", { text: "Summary report", url: null }, "progress"],
  ["Accessibility report (WAVE, axe, NVDA)", { text: "docs/", url: null }, "pending"],
  ["Player testing log (3 players, informed consent)", { text: "docs/", url: null }, "pending"],
  ["Citizen contribution report", { text: "docs/", url: null }, "pending"],
  ["Screenshots of Unity and GitHub in English", { text: "docs/evidence/", url: REPO_URL + "/tree/main/docs/evidence" }, "pending"],
  ["Generative AI declaration", { text: "docs/AI-USAGE.md", url: REPO_URL + "/blob/main/docs/AI-USAGE.md" }, "progress"],
  ["Individual contribution reports", { text: "docs/contributions/", url: REPO_URL + "/tree/main/docs/contributions" }, "progress"],
  ["Earlier stage deliverables", { text: "docs/stage-1/, docs/stage-2/", url: REPO_URL + "/tree/main/docs" }, "done"]
];

/* Ordered pull requests of Stage 5. */
const TIMELINE = [
  ["Game state", "Sergio", "GameState enum, GameEnded event, play time and scene restart.", "done"],
  ["End sounds", "David", "Victory and defeat sounds with captions in SubtitleManager.", "pending"],
  ["Defeat", "Esteban", "Losing the third drop calls LoseGame() and stops the player.", "pending"],
  ["Victory", "Mariana", "RestorationController calls CompleteLevel() after 3 seconds.", "pending"],
  ["End screen", "Sofi", "EndScreenController with title, statistics and restart text.", "pending"],
  ["Integration", "Sergio", "Wiring in GameBootstrap, WebGL build, itch.io and tag v2.0.", "pending"]
];

const STATUS_TEXT = { done: "Done", progress: "In progress", pending: "Pending" };

document.addEventListener("DOMContentLoaded", () => {
  const header = document.querySelector(".site-header");
  const menuToggle = document.querySelector(".menu-toggle");
  const navLinks = document.querySelector(".nav-links");
  const toast = document.querySelector("#toast");
  const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  let toastTimer;

  /* Escapes text before it is joined into HTML. */
  function escapeHtml(value) {
    return String(value).replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
  }

  /* Shows a short accessible message at the bottom of the screen. */
  function showToast(message) {
    if (!toast) return;
    window.clearTimeout(toastTimer);
    toast.textContent = message;
    toast.classList.add("is-visible");
    toastTimer = window.setTimeout(() => toast.classList.remove("is-visible"), 3800);
  }

  /* Returns the initials of a name, used when there is no avatar. */
  function initials(name) {
    return name.split(" ").filter(Boolean).slice(0, 2).map((w) => w[0]).join("");
  }

  /* ---------- Render the team cards ---------- */
  const creatorGrid = document.querySelector("#creator-grid");
  if (creatorGrid) {
    creatorGrid.innerHTML = TEAM.map((member) => {
      const profile = member.github
        ? `<a class="creator-github" href="https://github.com/${escapeHtml(member.github)}">@${escapeHtml(member.github)}</a>`
        : `<span class="creator-github text-pending">GitHub user pending</span>`;
      const avatar = member.github
        ? `<img class="avatar-image" src="https://github.com/${escapeHtml(member.github)}.png?size=160" alt="" loading="lazy" width="80" height="80">`
        : "";
      const reflection = member.reflection
        ? `<p>${escapeHtml(member.reflection)}</p>`
        : `<p class="text-pending">Pending: ${escapeHtml(member.name.split(" ")[0])} writes a reflection on the process and on the citizen contribution of the game.</p>`;
      return `
        <article class="creator-card reveal">
          <div class="creator-avatar" aria-hidden="true"><span>${escapeHtml(initials(member.name))}</span>${avatar}</div>
          <span class="creator-label">${escapeHtml(member.role)}</span>
          <h3>${escapeHtml(member.name)}</h3>
          ${profile}
          <p class="creator-contribution"><strong>Stage 5:</strong> ${escapeHtml(member.contribution)}</p>
          <details class="reflection">
            <summary>Individual reflection</summary>
            ${reflection}
          </details>
        </article>`;
    }).join("");

    /* Remove avatars that fail to load so the initials stay visible. */
    creatorGrid.querySelectorAll(".avatar-image").forEach((image) => {
      image.addEventListener("error", () => image.remove());
    });
  }

  /* ---------- Render the delivery links ---------- */
  const linkGrid = document.querySelector("#link-grid");
  if (linkGrid) {
    linkGrid.innerHTML = LINKS.map((link) => {
      const pending = !link.url;
      const inner = `
        <img src="site/img/${link.icon}.png" alt="" width="40" height="40">
        <div>
          <strong>${escapeHtml(link.title)}</strong>
          <span>${escapeHtml(link.detail)}</span>
        </div>
        <span class="chip ${pending ? "chip-pending" : "chip-done"}">${pending ? "Pending" : "Open ↗"}</span>`;
      return pending
        ? `<button type="button" class="link-card is-pending reveal" data-pending="${escapeHtml(link.title)}">${inner}</button>`
        : `<a class="link-card reveal" href="${escapeHtml(link.url)}">${inner}</a>`;
    }).join("");

    linkGrid.addEventListener("click", (event) => {
      const card = event.target.closest("[data-pending]");
      if (card) showToast(`${card.dataset.pending}: this link will be added when it is published.`);
    });
  }

  /* ---------- Render the evidence table ---------- */
  const evidenceBody = document.querySelector("#evidence-body");
  if (evidenceBody) {
    evidenceBody.innerHTML = EVIDENCE.map(([name, where, status]) => {
      const place = where.url
        ? `<a href="${escapeHtml(where.url)}">${escapeHtml(where.text)}</a>`
        : escapeHtml(where.text);
      return `<tr><td data-l="Evidence">${escapeHtml(name)}</td><td data-l="Where">${place}</td><td data-l="Status"><span class="chip chip-${status}">${STATUS_TEXT[status]}</span></td></tr>`;
    }).join("");
  }

  /* ---------- Render the pull request timeline ---------- */
  const timeline = document.querySelector("#timeline");
  if (timeline) {
    timeline.innerHTML = TIMELINE.map(([title, owner, text, status], index) => `
      <li class="timeline-item is-${status}">
        <span class="timeline-step">PR ${index + 1}</span>
        <strong>${escapeHtml(title)} <em>· ${escapeHtml(owner)}</em></strong>
        <span>${escapeHtml(text)}</span>
        <span class="chip chip-${status}">${STATUS_TEXT[status]}</span>
      </li>`).join("");
  }

  /* ---------- Footer year ---------- */
  const currentYear = document.querySelector("#current-year");
  if (currentYear) currentYear.textContent = new Date().getFullYear();

  /* ---------- Header style while scrolling ---------- */
  function updateHeader() {
    if (header) header.classList.toggle("is-scrolled", window.scrollY > 20);
  }
  updateHeader();
  window.addEventListener("scroll", updateHeader, { passive: true });

  /* ---------- Mobile menu ---------- */
  function closeMenu() {
    if (!menuToggle || !navLinks) return;
    menuToggle.setAttribute("aria-expanded", "false");
    menuToggle.setAttribute("aria-label", "Open menu");
    navLinks.classList.remove("is-open");
    document.body.classList.remove("menu-open");
  }

  if (menuToggle && navLinks) {
    menuToggle.addEventListener("click", () => {
      const isOpen = menuToggle.getAttribute("aria-expanded") === "true";
      menuToggle.setAttribute("aria-expanded", String(!isOpen));
      menuToggle.setAttribute("aria-label", isOpen ? "Open menu" : "Close menu");
      navLinks.classList.toggle("is-open", !isOpen);
      document.body.classList.toggle("menu-open", !isOpen);
    });
    navLinks.querySelectorAll("a").forEach((link) => link.addEventListener("click", closeMenu));
    document.addEventListener("keydown", (event) => {
      if (event.key === "Escape") closeMenu();
    });
    window.addEventListener("resize", () => {
      if (window.innerWidth > 860) closeMenu();
    });
  }

  /* ---------- Progressive reveal of sections ---------- */
  const revealElements = document.querySelectorAll(".reveal");
  if ("IntersectionObserver" in window && !reduceMotion) {
    const revealObserver = new IntersectionObserver((entries, observer) => {
      entries.forEach((entry) => {
        if (entry.isIntersecting) {
          entry.target.classList.add("is-visible");
          observer.unobserve(entry.target);
        }
      });
    }, { threshold: 0.12, rootMargin: "0px 0px -35px 0px" });

    revealElements.forEach((element, index) => {
      // Cards in a grid appear one after another.
      if (element.matches(".creator-card, .value-card, .link-card, .feature-card")) {
        element.style.transitionDelay = `${(index % 4) * 75}ms`;
      }
      revealObserver.observe(element);
    });
  } else {
    revealElements.forEach((element) => element.classList.add("is-visible"));
  }

  /* ---------- Before / after slider of the wetland ---------- */
  const compare = document.querySelector("#compare");
  const compareRange = document.querySelector("#compare-range");
  if (compare && compareRange) {
    compareRange.addEventListener("input", () => {
      compare.style.setProperty("--pos", `${compareRange.value}%`);
    });
  }

  /* ---------- Final video inside the same frame ---------- */
  const videoButton = document.querySelector("#video-play");
  if (videoButton) {
    if (!VIDEO_URL) {
      document.querySelector("#video-status").textContent = "VIDEO PENDING";
      document.querySelector("#video-caption").textContent = "The final video will be published here soon.";
    }
    videoButton.addEventListener("click", () => {
      if (!VIDEO_URL) {
        showToast("The final video is not published yet.");
        return;
      }
      const embed = toEmbedUrl(VIDEO_URL);
      if (!embed) {
        // Links that cannot be embedded (for example Microsoft Stream) open in a new tab.
        window.open(VIDEO_URL, "_blank", "noopener");
        return;
      }
      const frame = document.querySelector("#cinema-frame");
      const iframe = document.createElement("iframe");
      iframe.className = "cinema-video";
      iframe.src = embed;
      iframe.title = "Guardians of the Wetland, final video";
      iframe.allow = "autoplay; fullscreen; picture-in-picture";
      iframe.allowFullscreen = true;
      frame.replaceChildren(iframe);
    });
  }

  /* Converts a YouTube link into its embed URL; returns null for other sites. */
  function toEmbedUrl(url) {
    const match = url.match(/(?:youtu\.be\/|v=|embed\/)([\w-]{11})/);
    return match ? `https://www.youtube-nocookie.com/embed/${match[1]}?autoplay=1` : null;
  }

  /* ---------- Embedded WebGL game ---------- */
  const gameInvitation = document.querySelector("#game-invitation");
  const gameExperience = document.querySelector("#game-experience");
  const gameFrame = document.querySelector("#game-iframe");
  const gameButton = document.querySelector("#game-link");
  const gameBack = document.querySelector("#game-back");
  const gamePending = document.querySelector("#game-pending");
  const fullscreenButton = document.querySelector("#game-fullscreen");
  const gamePlayer = document.querySelector(".game-player");
  let gameLoaded = false;

  if (gameInvitation && gameExperience && gameFrame && gameButton) {
    // Open the game in the same section; the build loads only once.
    gameButton.addEventListener("click", () => {
      gameInvitation.hidden = true;
      gameExperience.hidden = false;
      if (!gameLoaded) {
        if (GAME_PATH) {
          gameFrame.src = GAME_PATH;
        } else {
          gameFrame.hidden = true;
          gamePending.hidden = false;
        }
        gameLoaded = true;
      }
      gameExperience.scrollIntoView({ behavior: reduceMotion ? "auto" : "smooth", block: "start" });
    });

    // Go back to the invitation without unloading the game.
    gameBack.addEventListener("click", () => {
      gameExperience.hidden = true;
      gameInvitation.hidden = false;
      gameInvitation.scrollIntoView({ behavior: reduceMotion ? "auto" : "smooth", block: "center" });
    });

    // Fullscreen for the game player.
    fullscreenButton.addEventListener("click", async () => {
      try {
        if (!document.fullscreenElement) {
          await gamePlayer.requestFullscreen();
        } else {
          await document.exitFullscreen();
        }
      } catch (error) {
        showToast("Fullscreen is not available in this browser.");
      }
    });
    document.addEventListener("fullscreenchange", () => {
      fullscreenButton.textContent = document.fullscreenElement === gamePlayer ? "✕ Exit fullscreen" : "⛶ Fullscreen";
    });
  }

  document.documentElement.classList.add("js-ready");
});
