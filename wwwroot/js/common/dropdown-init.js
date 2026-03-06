/**
 * Template Name: INSPINIA - Multipurpose Admin & Dashboard Template
 * By (Author): WebAppLayers
 * Module/App (File Name): Common Dropdown Initialization
 * Version: 4.2.0
 */

// Common dropdown initialization function to avoid duplication
function initializeDropdowns() {
    // Re-initialize all dropdowns on this page
    document.querySelectorAll('[data-bs-toggle="dropdown"]').forEach((el) => {
        // Check if dropdown is already initialized
        if (!bootstrap.Dropdown.getInstance(el)) {
            new bootstrap.Dropdown(el);
        }
    });

    // Add this to fix any potential issues with all header dropdowns (notification, message and user profile)
    document.querySelectorAll('.topbar-item .dropdown').forEach((dropdown) => {
        const dropdownToggle = dropdown.querySelector('.dropdown-toggle');
        if (dropdownToggle) {
            // Remove any existing click event listeners first to avoid duplicates
            dropdownToggle.removeEventListener('click', handleDropdownClick);
            dropdownToggle.addEventListener('click', handleDropdownClick);
        }
    });
    
    // Specifically target the user profile dropdown in the nav-user class
    const userProfileToggle = document.querySelector('.nav-user .dropdown-toggle');
    if (userProfileToggle) {
        // Remove any existing click event listeners first to avoid duplicates
        userProfileToggle.removeEventListener('click', handleDropdownClick);
        userProfileToggle.addEventListener('click', handleDropdownClick);
    }
    
    function handleDropdownClick(e) {
        e.preventDefault();
        e.stopPropagation();
        
        const dropdownInstance = bootstrap.Dropdown.getInstance(this);
        if (dropdownInstance) {
            dropdownInstance.toggle();
        } else {
            new bootstrap.Dropdown(this).toggle();
        }
    }
}

// Initialize dropdowns when DOM is loaded
document.addEventListener('DOMContentLoaded', initializeDropdowns);