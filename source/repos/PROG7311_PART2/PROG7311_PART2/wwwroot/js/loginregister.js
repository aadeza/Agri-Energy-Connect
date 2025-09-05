document.addEventListener("DOMContentLoaded", function () {
    const roleDropdown = document.getElementById("Role");
    // Only wire up and run toggleFields if the Role dropdown is present
    if (roleDropdown) {
        roleDropdown.addEventListener("change", toggleFields);
        toggleFields(); // run once on load
    }
});

function toggleFields() {
    const role = document.getElementById("Role").value;
    const farmerFields = document.querySelectorAll("#farmerFields select, #farmerFields input");
    const employeeFields = document.querySelectorAll("#employeeFields select, #employeeFields input");

    if (role === "Farmer") {
        document.getElementById("farmerFields").style.display = "block";
        farmerFields.forEach(el => el.disabled = false);

        document.getElementById("employeeFields").style.display = "none";
        employeeFields.forEach(el => el.disabled = true);
    }
    else if (role === "Employee") {
        document.getElementById("employeeFields").style.display = "block";
        employeeFields.forEach(el => el.disabled = false);

        document.getElementById("farmerFields").style.display = "none";
        farmerFields.forEach(el => el.disabled = true);
    }
    else {
        document.getElementById("farmerFields").style.display = "none";
        farmerFields.forEach(el => el.disabled = true);

        document.getElementById("employeeFields").style.display = "none";
        employeeFields.forEach(el => el.disabled = true);
    }
}


