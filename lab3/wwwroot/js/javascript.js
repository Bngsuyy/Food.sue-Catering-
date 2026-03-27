function calculateGrades() {

    const rows = document.querySelectorAll("tbody tr");

    rows.forEach(row => {

        const midterm = parseFloat(row.querySelector(".midterm").innerText);
        const final = parseFloat(row.querySelector(".final").innerText);

        const average = midterm * 0.4 + final * 0.6;

        let letter = "";

        if (average >= 90) letter = "AA";
        else if (average >= 85) letter = "BA";
        else if (average >= 80) letter = "BB";
        else if (average >= 70) letter = "CB";
        else if (average >= 60) letter = "CC";
        else if (average >= 50) letter = "DC";
        else if (average >= 45) letter = "DD";
        else letter = "FF";

        row.querySelector(".letter").innerText = letter;

    });

}
document.addEventListener("DOMContentLoaded", function () {
    const input = document.getElementById("imageInput");
    const preview = document.getElementById("previewImage");
    const text = document.getElementById("placeholderText");

    if (!input || !preview || !text) return;

    input.addEventListener("change", function () {
        const file = this.files[0];
        if (!file) return;

        const reader = new FileReader();

        reader.onload = function (e) {
            preview.src = e.target.result;
            preview.style.display = "block";
            text.style.display = "none";
        };

        reader.readAsDataURL(file);
    });
});
