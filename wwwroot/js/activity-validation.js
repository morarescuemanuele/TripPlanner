$(function () {
    $.validator.addMethod("afterStart", function (value, element) {
        return value === "" || new Date(value) > new Date($("#StartDate").val()); 
    }, "Data de sfârșit trebuie să fie după data de început.");

    $("#EndDate").rules("add", { afterStart: true });

    $("#StartDate").on("change", function () { $("#EndDate").valid(); });
});
