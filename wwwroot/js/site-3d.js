// Basic 3D Background with Three.js
// This script creates a subtle particle effect or geometric background.

document.addEventListener('DOMContentLoaded', () => {
    const container = document.getElementById('canvas-container');
    if (!container) return;

    const scene = new THREE.Scene();
    const camera = new THREE.PerspectiveCamera(75, window.innerWidth / window.innerHeight, 0.1, 1000);
    const renderer = new THREE.WebGLRenderer({ alpha: true, antialias: true });

    renderer.setSize(window.innerWidth, window.innerHeight);
    container.appendChild(renderer.domElement);

    // Particles
    const particlesGeometry = new THREE.BufferGeometry();
    const particlesCount = 700;
    const posArray = new Float32Array(particlesCount * 3);

    for (let i = 0; i < particlesCount * 3; i++) {
        posArray[i] = (Math.random() - 0.5) * 20; // Spread
    }

    particlesGeometry.setAttribute('position', new THREE.BufferAttribute(posArray, 3));

    const material = new THREE.PointsMaterial({
        size: 0.02,
        color: 0x44aa88,
        transparent: true,
        opacity: 0.8
    });

    const particlesMesh = new THREE.Points(particlesGeometry, material);
    scene.add(particlesMesh);

    camera.position.z = 5;

    // Animation Loop
    const animate = () => {
        requestAnimationFrame(animate);

        particlesMesh.rotation.y += 0.001;
        particlesMesh.rotation.x += 0.001;

        renderer.render(scene, camera);
    };

    animate();

    // Handle Resize
    window.addEventListener('resize', () => {
        camera.aspect = window.innerWidth / window.innerHeight;
        camera.updateProjectionMatrix();
        renderer.setSize(window.innerWidth, window.innerHeight);
    });

    // Theme Toggle Logic (Matches layout buttons)
    const themeToggle = document.getElementById('themeToggle');
    const html = document.documentElement;
    const icon = document.getElementById('themeIcon');
    const text = document.querySelector('.toggle-text');

    // Function to set theme UI
    const setTheme = (themeName) => {
        html.setAttribute('data-theme', themeName);
        localStorage.setItem('theme', themeName);

        if (themeName === 'dark') {
            if (icon) icon.textContent = '🌙';
            if (text) text.textContent = 'Dark';
            if (material) material.color.setHex(0x44aa88);
        } else {
            if (icon) icon.textContent = '☀️';
            if (text) text.textContent = 'Light';
            if (material) material.color.setHex(0x333333);
        }
    };

    // Check localStorage on load
    const savedTheme = localStorage.getItem('theme');
    if (savedTheme) {
        setTheme(savedTheme);
    } 

    if (themeToggle) {
        themeToggle.addEventListener('click', () => {
            const currentTheme = html.getAttribute('data-theme');
            const newTheme = currentTheme === 'dark' ? 'light' : 'dark';
            setTheme(newTheme);
        });
    }

    // Year update
    const yearSpan = document.getElementById('year');
    if (yearSpan) yearSpan.textContent = new Date().getFullYear();

    // CONSENT MODAL LOGIC (Appended)
    const consentOverlay = document.getElementById("consentOverlay");
    const consentOk = document.getElementById("consentOk");
    const consentClose = document.getElementById("consentClose");

    // helper: now + days
    function futureTimestamp(days) {
        const now = new Date();
        now.setDate(now.getDate() + days);
        return now.getTime();
    }

    function openConsent() {
        if (consentOverlay) consentOverlay.style.display = "flex";
    }

    function closeConsent() {
        if (consentOverlay) consentOverlay.style.display = "none";
    }

    function saveConsentForDays(days) {
        const until = futureTimestamp(days);
        localStorage.setItem("consentUntil", until.toString());
    }

    if (consentOverlay) {
        // Overlay tıklayınca da kabul gibi davranıyoruz
        consentOverlay.addEventListener("click", (e) => {
            // kullanıcı modal'ın dışına tıkladıysa
            if (e.target === consentOverlay) {
                saveConsentForDays(7);
                closeConsent();
            }
        });

        if (consentOk) {
            consentOk.addEventListener("click", () => {
                saveConsentForDays(7);
                closeConsent();
            });
        }

        if (consentClose) {
            consentClose.addEventListener("click", () => {
                saveConsentForDays(7);
                closeConsent();
            });
        }

        // Check consent on load
        (function checkConsent() {
            const stored = localStorage.getItem("consentUntil");
            const nowTs = Date.now();

            if (!stored) {
                // hiç yok -> göster
                openConsent();
                return;
            }

            const untilTs = parseInt(stored, 10);
            if (isNaN(untilTs) || nowTs > untilTs) {
                // bozuk ya da süresi bitmiş -> tekrar sor
                openConsent();
            } else {
                // henüz süresi dolmadı -> gösterme
                closeConsent();
            }
        })();
    }
});
