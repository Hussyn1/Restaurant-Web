// Assuming this is your AJAX POST request to book the reservation
document.getElementById("reservationForm").addEventListener("submit", async function (event) {
    event.preventDefault(); // Prevent default form submission behavior

    const formData = new FormData(this);
    const data = {};

    formData.forEach((value, key) => {
        data[key] = value; // Convert form data to an object
    });

    try {
        const response = await fetch("http://localhost:5012/api/reservation/book", {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
            },
            body: JSON.stringify(data),
        });

        const result = await response.json();

        // Handle success
        if (response.ok) {
            document.getElementById("popupMessage").textContent = "Reservation created successfully!";
            document.getElementById("popupTableDetails").textContent = `
                Reservation Details:
                Name: ${data.name}
                Date: ${data.date}
                Time: ${data.time}
                People: ${data.people}
            `;
        } else {
            // Handle error
            document.getElementById("popupMessage").textContent = `Error: ${result.message || "Unknown error"}`;
            document.getElementById("popupTableDetails").textContent = "Please try again.";
        }

        // Show the modal
        document.getElementById("popupModal").style.display = "block";
    } catch (error) {
        console.error("Unexpected error:", error);
        document.getElementById("popupMessage").textContent = "Unexpected error occurred.";
        document.getElementById("popupTableDetails").textContent = "Please try again later.";
        document.getElementById("popupModal").style.display = "block";
    }
});

// Close the modal when the close button is clicked
document.querySelector(".close-btn").addEventListener("click", () => {
    document.getElementById("popupModal").style.display = "none";  // Hide the modal
});
