document.addEventListener("DOMContentLoaded", function () {
    const cultureSelect = document.getElementById("culture-select");
    if (cultureSelect) {
        cultureSelect.addEventListener("change", function () {
            // يرسل الفورم تلقائياً عند تغيير اللغة
            this.form.submit();
        });
    }
});


