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

  imageBtn.addEventListener("click", () => {

    if(toggle){
      image.src = "image_2.jpeg";
    } else {
      image.src = "image_2.jpg";
    }

    toggle = !toggle;
  });

});