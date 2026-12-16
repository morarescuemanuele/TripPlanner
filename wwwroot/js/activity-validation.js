$(function () {
    $.validator.addMethod("afterStart", function (value, element) {
        return value === "" || new Date(value) > new Date($("#StartDate").val()); 
    }, "Data de sfârșit trebuie să fie după data de început.");

    $("#EndDate").rules("add", { afterStart: true });

    $("#StartDate").on("change", function () { $("#EndDate").valid(); });

    $("input[name='imageFile']").on("change", function () {
        if (this.files.length > 0 && this.files[0].size > 5 * 1024 * 1024) {
            alert("Fișierul depășește mărimea acceptată - 5MB!")
            this.value = "";
        }
    })

    $("input[name='videoFile']").on("change", function () {
        if (this.files.length > 0 && this.files[0].size > 25 * 1024 * 1024) {
            alert("Fișierul depășește mărimea acceptată - 25MB!")
            this.value = "";
        }
    })
});
