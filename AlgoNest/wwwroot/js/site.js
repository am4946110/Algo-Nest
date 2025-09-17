document.addEventListener('DOMContentLoaded', function () {

    // ========== إرسال معلومات الجهاز ==========
    const deviceInfo = {
        userAgent: navigator.userAgent,
        platform: navigator.platform,
        language: navigator.language,
        screenWidth: window.innerWidth || document.documentElement.clientWidth || screen.width,
        screenHeight: window.innerHeight || document.documentElement.clientHeight || screen.height
    };

    fetch('/Device/SaveDeviceInfo', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(deviceInfo)
    }).catch(err => console.error("Error sending device info:", err));


    // ========== تهيئة القائمة المنسدلة Bootstrap ==========
    const adminDropdown = document.getElementById('adminDropdownItem');
    if (adminDropdown) {
        const dropdownToggle = adminDropdown.querySelector('.dropdown-toggle');
        if (dropdownToggle) {
            const bsDropdown = new bootstrap.Dropdown(dropdownToggle);
            adminDropdown.addEventListener('mouseenter', () => bsDropdown.show());
            adminDropdown.addEventListener('mouseleave', () => bsDropdown.hide());
        }
    }


    // ========== ترقيم الصفحات ==========
    const tableRows = document.querySelectorAll("#audienceTable tbody tr");
    const pagination = document.getElementById("pagination");

    if (tableRows.length && pagination) {
        let rowsPerPage = 10;
        let currentPage = 1;
        let totalPages = Math.ceil(tableRows.length / rowsPerPage);

        function showPage(page) {
            currentPage = page;
            tableRows.forEach(row => row.style.display = "none");
            const start = (page - 1) * rowsPerPage;
            const end = start + rowsPerPage;
            for (let i = start; i < end && i < tableRows.length; i++) {
                tableRows[i].style.display = "";
            }
            updatePagination();
        }

        function updatePagination() {
            pagination.innerHTML = "";

            const createPageItem = (text, disabled, onClick) => {
                const li = document.createElement("li");
                li.className = "page-item" + (disabled ? " disabled" : "");
                const a = document.createElement("a");
                a.className = "page-link";
                a.href = "#";
                a.textContent = text;
                a.onclick = e => { e.preventDefault(); if (!disabled) onClick(); };
                li.appendChild(a);
                return li;
            };

            pagination.appendChild(createPageItem("Previous", currentPage === 1, () => showPage(currentPage - 1)));
            for (let i = 1; i <= totalPages; i++) {
                pagination.appendChild(createPageItem(i, i === currentPage, () => showPage(i)));
            }
            pagination.appendChild(createPageItem("Next", currentPage === totalPages, () => showPage(currentPage + 1)));
        }

        showPage(1);
    }


    // ========== تعبئة قائمة الأقسام ==========
    const departmentSelect = document.getElementById("departmentSelect");
    if (departmentSelect) {
        ["Customer Service", "HR", "Storekeeper", "Sales", "Finance", "IT", "Management"]
            .forEach(dept => {
                const option = document.createElement("option");
                option.value = dept;
                option.textContent = dept;
                departmentSelect.appendChild(option);
            });
    }


    // ========== تعبئة قائمة الأدوار ==========
    const roleSelect = document.getElementById("RoleModelSelect");
    if (roleSelect) {
        [
            "Customer Service", "Customer Service Manager", "HR", "HR Manager",
            "Storekeeper", "Warehouse Manager", "Sales", "Sales Manager",
            "Finance", "Finance Manager", "It", "It Management",
            "Management", "Administrators", "client"
        ].forEach(role => {
            const option = document.createElement("option");
            option.value = role;
            option.textContent = role;
            roleSelect.appendChild(option);
        });
    }


    // ========== التحقق من صحة رابط صورة ==========
    const imageInput = document.getElementById('imageInput');
    const urlError = document.getElementById('urlError');
    if (imageInput && urlError) {
        imageInput.addEventListener('input', function () {
            const urlPattern = new RegExp('^(https?:\\/\\/)?' +
                '((([a-zA-Z\\d]([a-zA-Z\\d-]*[a-zA-Z\\d])*)\\.)+[a-zA-Z]{2,}|' +
                '((\\d{1,3}\\.){3}\\d{1,3}))(:\\d+)?(\\/[-a-zA-Z\\d%@_.~+&:]*)*' +
                '(\\?[;&a-zA-Z\\d%@_.,~+&:=-]*)?(\\#[-a-zA-Z\\d_]*)?$', 'i');
            urlError.style.display = urlPattern.test(this.value) ? 'none' : 'block';
        });
    }


    // ========== تحميل الدول والمدن من API ==========
    const countrySelect = document.getElementById('country');
    const citySelect = document.getElementById('city');
    if (countrySelect && citySelect) {
        fetch('https://api.countrystatecity.in/v1/countries', {
            headers: { 'X-CSCAPI-KEY': 'NHhvOEcyWk50N2Vna3VFTE00bFp3MjFKR0ZEOUhkZlg4RTk1MlJlaA==' }
        })
            .then(res => res.json())
            .then(data => {
                data.forEach(country => {
                    const option = document.createElement('option');
                    option.value = country.iso2;
                    option.textContent = country.name;
                    countrySelect.appendChild(option);
                });
            })
            .catch(err => console.error('خطأ في تحميل قائمة البلدان:', err));

        countrySelect.addEventListener('change', function () {
            const countryCode = this.value;
            citySelect.innerHTML = '';
            fetch(`https://api.countrystatecity.in/v1/countries/${countryCode}/cities`, {
                headers: { 'X-CSCAPI-KEY': 'NHhvOEcyWk50N2Vna3VFTE00bFp3MjFKR0ZEOUhkZlg4RTk1MlJlaA==' }
            })
                .then(res => res.json())
                .then(data => {
                    data.forEach(city => {
                        const option = document.createElement('option');
                        option.value = city.name;
                        option.textContent = city.name;
                        citySelect.appendChild(option);
                    });
                })
                .catch(err => console.error('خطأ في تحميل قائمة المدن:', err));
        });
    }

});


// ========== شاشة البداية ==========
window.addEventListener('load', function () {
    const splash = document.getElementById('splash-screen');
    const content = document.getElementById('content');
    if (splash && content) {
        setTimeout(() => {
            splash.style.display = 'none';
            content.style.display = 'block';
        }, 10000);
    }
});
