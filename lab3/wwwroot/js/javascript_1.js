document.addEventListener("DOMContentLoaded", () => {

  /* ================= FONT CHANGE ================= */

  const firstCard = document.querySelectorAll(".card")[0];
  const firstBtn = document.querySelector(".card__btn--first");

  firstBtn.addEventListener("click", () => {
    firstCard.classList.toggle("card--active");
  });


  /* ================= TABLE SORT ================= */

  const sortBtn = document.querySelector(".card__btn--second");

  sortBtn.addEventListener("click", () => {

    const table = document.querySelector(".dataTable tbody");
    const rows = Array.from(table.querySelectorAll("tr"));

    rows.sort((a, b) => {
      const finalA = parseInt(a.children[3].innerText);
      const finalB = parseInt(b.children[3].innerText);
      return finalA - finalB;
    });

    table.innerHTML = "";

    rows.forEach(row => table.appendChild(row));
  });


  /* ================= IMAGE CHANGE ================= */

  const imageBtn = document.querySelector(".card__btn--third");
  const image = document.querySelector(".card__image");

  let toggle = false;

const basePath = image.src.substring(0, image.src.lastIndexOf("/") + 1);

imageBtn.addEventListener("click", () => {
    image.src = toggle
        ? basePath + "image_2.jpeg"
        : basePath + "image_2.jpg";
    toggle = !toggle;
});

});
  /* ================= STAR + SPARK TRAIL (CARD ONLY) ================= */

  const card = document.querySelector("#star-card");
  const star = document.querySelector("#star");
  const sparks = document.querySelector("#sparks");

  let tx = 0, ty = 0;
  let x = 0, y = 0;
  let lastX = 0, lastY = 0;

  function reset() {
    const r = card.getBoundingClientRect();
    tx = r.width / 2;
    ty = r.height / 2;
    x = tx; y = ty;
    lastX = x; lastY = y;
    star.style.left = x + "px";
    star.style.top = y + "px";
  }
  reset();

  card.addEventListener("mouseenter", reset);

  card.addEventListener("mousemove", (e) => {
    const r = card.getBoundingClientRect();
    tx = e.clientX - r.left;
    ty = e.clientY - r.top;
  });

  function spawnSpark(px, py, strength){
    const s = document.createElement("div");
    s.className = "spark";

    // leke gibi: biraz rastgele boyut + opaklık
    const size = 6 + Math.random() * (10 * strength);
    s.style.width = size + "px";
    s.style.height = size + "px";
    s.style.opacity = String(0.25 + 0.7 * strength);

    // biraz saçılma
    const jitter = 8 * strength;
    s.style.left = (px - (Math.random()*jitter - jitter/2)) + "px";
    s.style.top  = (py - (Math.random()*jitter - jitter/2)) + "px";

    sparks.appendChild(s);
    s.addEventListener("animationend", () => s.remove());
  }

  function animate(){
    // smooth takip
    const ease = 0.28;
    x += (tx - x) * ease;
    y += (ty - y) * ease;

    star.style.left = x + "px";
    star.style.top = y + "px";

    // hız -> iz miktarı
    const dx = x - lastX;
    const dy = y - lastY;
    const speed = Math.hypot(dx, dy);

    // duruyorsa iz yok ✅
    if (speed > 0.35) {
      // strength 0..1
      const strength = Math.min(speed / 10, 1);

      // hız arttıkça daha çok leke üret
      const count = 1 + Math.floor(3 * strength);
      for (let i = 0; i < count; i++){
        spawnSpark(lastX, lastY, strength);
      }
    }

    lastX = x;
    lastY = y;

    requestAnimationFrame(animate);
  }
  animate();
  document.getElementById("imageInput")?.addEventListener("change", function (event) {
    const file = event.target.files[0];
    const preview = document.getElementById("previewImage");

    if (file) {
        const reader = new FileReader();

        reader.onload = function (e) {
            preview.src = e.target.result;
        };

        reader.readAsDataURL(file);
    }
});
