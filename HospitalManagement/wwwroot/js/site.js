// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Theme toggle functionality (Light, Dark, System Default)
document.addEventListener('DOMContentLoaded', function () {
    // Create theme toggle button
    const toggleButton = document.createElement('button');
    toggleButton.className = 'theme-toggle';
    toggleButton.innerHTML = '<i class="fas fa-adjust"></i>';
    toggleButton.title = 'Toggle Theme';

    // Add to navbar
    const navbarCollapse = document.querySelector('.navbar-collapse');
    if (navbarCollapse) {
        const navUl = navbarCollapse.querySelector('.navbar-nav');
        if (navUl) {
            const li = document.createElement('li');
            li.className = 'nav-item';
            li.appendChild(toggleButton);
            navUl.appendChild(li);
        }
    }

    // Check for saved theme preference or default to system
    const currentTheme = localStorage.getItem('theme') || 'system';
    applyTheme(currentTheme);

    // Update button icon based on current theme
    updateToggleIcon(currentTheme);

    // Toggle theme on button click
    toggleButton.addEventListener('click', function () {
        const currentTheme = localStorage.getItem('theme') || 'system';
        let newTheme;
        if (currentTheme === 'light') {
            newTheme = 'dark';
        } else if (currentTheme === 'dark') {
            newTheme = 'system';
        } else {
            newTheme = 'light';
        }

        localStorage.setItem('theme', newTheme);
        applyTheme(newTheme);
        updateToggleIcon(newTheme);
    });

    function applyTheme(theme) {
        if (theme === 'system') {
            const prefersDark = window.matchMedia('(prefers-color-scheme: dark)').matches;
            document.documentElement.setAttribute('data-theme', prefersDark ? 'dark' : 'light');
        } else {
            document.documentElement.setAttribute('data-theme', theme);
        }
    }

    function updateToggleIcon(theme) {
        const icon = toggleButton.querySelector('i');
        if (theme === 'dark') {
            icon.className = 'fas fa-sun';
            toggleButton.title = 'Switch to System Default';
        } else if (theme === 'system') {
            icon.className = 'fas fa-adjust';
            toggleButton.title = 'Switch to Light Mode';
        } else {
            icon.className = 'fas fa-moon';
            toggleButton.title = 'Switch to Dark Mode';
        }
    }

    // Listen for system theme changes
    window.matchMedia('(prefers-color-scheme: dark)').addEventListener('change', function(e) {
        const currentTheme = localStorage.getItem('theme') || 'system';
        if (currentTheme === 'system') {
            applyTheme('system');
        }
    });
});
