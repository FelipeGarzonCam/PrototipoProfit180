// wwwroot/js/main.js
// ----------------------------------------------
// 1. Menú móvil
// 2. Animaciones con IntersectionObserver
// 3. Tabs de entrenadores / testimonios
// 4. Pop-ups (información de entrenadores)
// ----------------------------------------------

document.addEventListener('DOMContentLoaded', () => {

    /* ---------- 1. MENÚ MÓVIL ---------- */
    const toggle = document.querySelector('.mobile-toggle');
    const navMenu = document.querySelector('.nav-menu');

    if (toggle && navMenu) {
        toggle.addEventListener('click', () => {
            navMenu.classList.toggle('open');
        });
    }

    /* ---------- 2. ANIMACIONES REVEAL ---------- */
    const revealItems = document.querySelectorAll('.reveal, .reveal-sm');
    const observer = new IntersectionObserver(
        entries => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    entry.target.classList.add('revealed');
                    observer.unobserve(entry.target);
                }
            });
        },
        { threshold: 0.12 }
    );
    revealItems.forEach(el => observer.observe(el));

    /* ---------- 3. TABS ---------- */
    const tabs = document.querySelectorAll('.tab');
    const contents = document.querySelectorAll('.tab-content');

    tabs.forEach(tab => {
        tab.addEventListener('click', () => {
            // quitar active
            tabs.forEach(t => t.classList.remove('active'));
            contents.forEach(c => c.classList.remove('active'));
            // activar seleccionado
            tab.classList.add('active');
            const targetId = tab.getAttribute('data-tab');
            const target = document.getElementById(targetId);
            if (target) target.classList.add('active');
        });
    });

    /* ---------- 4. POP-UPS ---------- */
    // Llamar desde HTML:  <div onclick="abrirPopup('pop-sebastian')">
    window.abrirPopup = id => {
        const popup = document.getElementById(id);
        if (!popup) return;
        popup.style.display = 'flex';
        // clic fuera cierra
        popup.addEventListener('click', e => {
            if (e.target === popup) cerrarPopup(id);
        }, { once: true });
    };

    window.cerrarPopup = id => {
        const popup = document.getElementById(id);
        if (popup) popup.style.display = 'none';
    };
});
