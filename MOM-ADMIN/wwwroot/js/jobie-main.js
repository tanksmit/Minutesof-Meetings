document.addEventListener('DOMContentLoaded', function() {
    const toggleBtn = document.getElementById('sidebarToggle');
    const sidebar = document.getElementById('jobieSidebar');
    const mainContent = document.getElementById('jobieMain');

    if (toggleBtn) {
        toggleBtn.addEventListener('click', function() {
            if (window.innerWidth <= 991) {
                // Mobile behavior
                sidebar.classList.toggle('open');
            } else {
                // Desktop behavior
                sidebar.classList.toggle('closed');
                mainContent.classList.toggle('sidebar-closed');
            }
        });
    }

    // Set active link based on current URL path
    const currentPath = window.location.pathname;
    const navLinks = document.querySelectorAll('.sidebar-menu a');
    
    navLinks.forEach(link => {
        // Simple matching logic
        if (link.getAttribute('href') === currentPath || 
           (currentPath === '/' && link.getAttribute('href') === '/Home/Index')) {
            link.classList.add('active');
        } else {
            link.classList.remove('active');
        }
    });
});
