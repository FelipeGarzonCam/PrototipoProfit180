// main.js - intersection observer + mobile menu + tabs + pop-ups

document.addEventListener('DOMContentLoaded', function () {

    // Mobile menu toggle
    const toggle = document.querySelector('.mobile-toggle');
    const nav = document.querySelector('.nav-menu');

    if (toggle && nav) {
        toggle.addEventListener('click', () => nav.classList.toggle('open'));
    }

    // IntersectionObserver for reveal animations
    const revealElems = document.querySelectorAll('.reveal');
    const revealSmall = document.querySelectorAll('.reveal-sm');
    const options = { threshold: 0.12 };

    const observer = new IntersectionObserver((entries, obs) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('revealed');
                obs.unobserve(entry.target);
            }
        });
    }, options);

    revealElems.forEach(el => observer.observe(el));
    revealSmall.forEach(el => observer.observe(el));

    // Ensure video plays with correct size (portrait)
    const heroVideo = document.getElementById('heroVideo');
    if (heroVideo) {
        heroVideo.addEventListener('loadedmetadata', () => {
            console.log('Video metadata loaded:', heroVideo.videoWidth, 'x', heroVideo.videoHeight);
        });
    }

    // Tabs functionality
    const tabs = document.querySelectorAll('.tab');
    const contents = document.querySelectorAll('.tab-content');

    tabs.forEach(tab => {
        tab.addEventListener('click', () => {
            // Remove active class from all tabs and contents
            tabs.forEach(t => t.classList.remove('active'));
            contents.forEach(c => c.classList.remove('active'));

            // Add active class to clicked tab and corresponding content
            tab.classList.add('active');
            const targetId = tab.getAttribute('data-tab');
            const targetContent = document.getElementById(targetId);
            if (targetContent) {
                targetContent.classList.add('active');
            }
        });
    });

    // Plan info display functionality
    window.showPlanInfo = function (planType) {
        // Hide all plan info divs first
        document.querySelectorAll('.plan-info').forEach(info => {
            info.style.display = 'none';
        });

        // Show the selected plan info
        const planInfo = document.getElementById(planType + '-info');
        if (planInfo) {
            planInfo.style.display = planInfo.style.display === 'block' ? 'none' : 'block';
        }
    };

});

//////////////////////////
// Pop-up functionality

function abrirPopup(id) {
    const popup = document.getElementById(id);
    popup.style.display = "flex";

    // Click on background closes it
    popup.addEventListener("click", function (e) {
        if (e.target === popup) {
            cerrarPopup(id);
        }
    });
}

function cerrarPopup(id) {
    const popup = document.getElementById(id);
    popup.style.display = "none";
}

// Make functions globally available
window.abrirPopup = abrirPopup;
window.cerrarPopup = cerrarPopup;

// main.js - intersection observer + mobile menu + tabs + pop-ups

document.addEventListener('DOMContentLoaded', function () {

    // Mobile menu toggle
    const toggle = document.querySelector('.mobile-toggle');
    const nav = document.querySelector('.nav-menu');

    if (toggle && nav) {
        toggle.addEventListener('click', () => {
            nav.classList.toggle('open');

            // Cambiar ícono del botón
            const icon = toggle.querySelector('i');
            if (nav.classList.contains('open')) {
                icon.className = 'fas fa-times';
            } else {
                icon.className = 'fas fa-bars';
            }
        });

        // Cerrar menú al hacer clic en un enlace (en móvil)
        nav.addEventListener('click', (e) => {
            if (e.target.tagName === 'A' && e.target.getAttribute('href').startsWith('#')) {
                nav.classList.remove('open');
                const icon = toggle.querySelector('i');
                icon.className = 'fas fa-bars';
            }
        });
    }

    // IntersectionObserver for reveal animations
    const revealElems = document.querySelectorAll('.reveal');
    const revealSmall = document.querySelectorAll('.reveal-sm');
    const options = { threshold: 0.12 };

    const observer = new IntersectionObserver((entries, obs) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('revealed');
                obs.unobserve(entry.target);
            }
        });
    }, options);

    revealElems.forEach(el => observer.observe(el));
    revealSmall.forEach(el => observer.observe(el));

    // Ensure video plays with correct size (portrait)
    const heroVideo = document.getElementById('heroVideo');
    if (heroVideo) {
        heroVideo.addEventListener('loadedmetadata', () => {
            console.log('Video metadata loaded:', heroVideo.videoWidth, 'x', heroVideo.videoHeight);
        });
    }

    // Tabs functionality
    const tabs = document.querySelectorAll('.tab');
    const contents = document.querySelectorAll('.tab-content');

    tabs.forEach(tab => {
        tab.addEventListener('click', () => {
            // Remove active class from all tabs and contents
            tabs.forEach(t => t.classList.remove('active'));
            contents.forEach(c => c.classList.remove('active'));

            // Add active class to clicked tab and corresponding content
            tab.classList.add('active');
            const targetId = tab.getAttribute('data-tab');
            const targetContent = document.getElementById(targetId);
            if (targetContent) {
                targetContent.classList.add('active');
            }
        });
    });

    // Plan info display functionality
    window.showPlanInfo = function (planType) {
        // Hide all plan info divs first
        document.querySelectorAll('.plan-info').forEach(info => {
            info.style.display = 'none';
        });

        // Show the selected plan info
        const planInfo = document.getElementById(planType + '-info');
        if (planInfo) {
            planInfo.style.display = planInfo.style.display === 'block' ? 'none' : 'block';
        }
    };

});

//////////////////////////
// Pop-up functionality

function abrirPopup(id) {
    const popup = document.getElementById(id);
    popup.style.display = "flex";

    // Click on background closes it
    popup.addEventListener("click", function (e) {
        if (e.target === popup) {
            cerrarPopup(id);
        }
    });
}

function cerrarPopup(id) {
    const popup = document.getElementById(id);
    popup.style.display = "none";
}

// Make functions globally available
window.abrirPopup = abrirPopup;
window.cerrarPopup = cerrarPopup;

