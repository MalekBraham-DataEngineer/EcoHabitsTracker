// EcoTracker JavaScript Functions

// Initialize tooltips
document.addEventListener('DOMContentLoaded', function () {
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"]'))
    var tooltipList = tooltipTriggerList.map(function (tooltipTriggerEl) {
        return new bootstrap.Tooltip(tooltipTriggerEl)
    });
});

// File upload preview
function previewImage(input, previewId) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            document.getElementById(previewId).src = e.target.result;
            document.getElementById(previewId).style.display = 'block';
        }
        reader.readAsDataURL(input.files[0]);
    }
}

// Calculate points based on impact level
function updatePointsPreview() {
    const impactLevel = document.getElementById('ImpactLevel').value;
    let points = 10;

    switch (impactLevel) {
        case '1': points = 10; break;
        case '2': points = 25; break;
        case '3': points = 50; break;
    }

    const pointsElement = document.getElementById('pointsPreview');
    if (pointsElement) {
        pointsElement.textContent = `You will earn: ${points} points`;
    }
}

// Confirm actions (delete, reject, etc.)
function confirmAction(message) {
    return confirm(message || 'Are you sure you want to proceed?');
}

// Form validation for file uploads
function validateFileSize(input, maxSizeMB) {
    if (input.files.length > 0) {
        const fileSize = input.files[0].size / 1024 / 1024; // in MB
        if (fileSize > maxSizeMB) {
            alert(`File size must be less than ${maxSizeMB}MB`);
            input.value = '';
            return false;
        }
    }
    return true;
}

// Toggle reward details
function toggleRewardDetails(id) {
    const element = document.getElementById('rewardDetails-' + id);
    if (element) {
        element.classList.toggle('d-none');
    }
}

// Update available points
async function updateUserPoints() {
    try {
        const response = await fetch('/Account/GetPoints');
        if (response.ok) {
            const points = await response.json();
            const pointsElement = document.getElementById('userPoints');
            if (pointsElement) {
                pointsElement.textContent = points;
            }
        }
    } catch (error) {
        console.error('Error updating points:', error);
    }
}

// Auto-update points every 30 seconds
setInterval(updateUserPoints, 30000);

// Initialize when page loads
document.addEventListener('DOMContentLoaded', function () {
    // Update points preview if on eco-action create page
    const impactSelect = document.getElementById('ImpactLevel');
    if (impactSelect) {
        impactSelect.addEventListener('change', updatePointsPreview);
        updatePointsPreview(); // Initial call
    }

    // File size validation
    const fileInputs = document.querySelectorAll('input[type="file"]');
    fileInputs.forEach(input => {
        input.addEventListener('change', function () {
            validateFileSize(this, 10); // 10MB max
        });
    });
});