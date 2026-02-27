document.addEventListener("DOMContentLoaded", () => {
  const firstCard = document.querySelectorAll(".card")[0];
  const firstBtn = document.querySelector(".card__btn--first");

  firstBtn.addEventListener("click", () => {
    firstCard.classList.toggle("card--active");
  });
});
document.addEventListener("DOMContentLoaded", () => {

  const sortBtn = document.querySelector(".card__btn--second");

  sortBtn.addEventListener("click", () => {

    const table = document.querySelector(".dataTable tbody");
    const rows = Array.from(table.querySelectorAll("tr"));

    // Final sütununa göre küçükten büyüğe sırala
    rows.sort((a, b) => {
      const finalA = parseInt(a.children[3].innerText);
      const finalB = parseInt(b.children[3].innerText);
      return finalA - finalB;
    });

    // Eski satırları temizle
    table.innerHTML = "";

    // Sıralanmış satırları tekrar ekle
    rows.forEach(row => table.appendChild(row));
  });

});
document.addEventListener("DOMContentLoaded", () => {

  const imageBtn = document.querySelector(".card__btn--third");
  const image = document.querySelector(".card__image");

  imageBtn.addEventListener("click", () => {
    image.src = "indir2.jpeg";   // değiştirmek istediğin yeni resim
  });

});
