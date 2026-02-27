document.addEventListener("DOMContentLoaded", () => {
  const firstCard = document.querySelectorAll(".card")[0];
  const firstBtn = document.querySelector(".card__btn--first");

  firstBtn.addEventListener("click", () => {
    firstCard.classList.toggle("card--active");
  });
});