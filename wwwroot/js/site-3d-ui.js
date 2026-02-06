/**
 * 3D Tilt Cards & Magnetic Buttons
 * Interactive UI enhancements for the encryption tool
 */
document.addEventListener('DOMContentLoaded', () => {

    // ========== CONFIGURATION ==========
    const CONFIG = {
        tilt: {
            maxRotation: 7,        // Max rotation in degrees
            perspective: 1000,      // CSS perspective value
            scale: 1.02,            // Scale on hover
            speed: 400,             // Transition speed (ms)
            glareOpacity: 0.02      // Glare effect opacity
        },
        magnet: {
            distance: 40,           // Activation distance in pixels
            strength: 0.4,          // Pull strength (0-1)
            scale: 1.1              // Scale on hover
        }
    };

    // ========== 3D TILT CARDS ==========
    const tiltCards = document.querySelectorAll('.glass-card, .card, .result-box');

    tiltCards.forEach(card => {
        // Skip cards inside forms or with inputs
        if (card.querySelector('input, textarea, select')) return;

        // Add tilt wrapper styles
        card.style.transformStyle = 'preserve-3d';
        card.style.transition = `transform ${CONFIG.tilt.speed}ms cubic-bezier(0.03, 0.98, 0.52, 0.99)`;

        // Create glare element
        const glare = document.createElement('div');
        glare.className = 'tilt-glare';
        glare.style.cssText = `
            position: absolute;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            pointer-events: none;
            border-radius: inherit;
            opacity: 0;
            background: linear-gradient(
                135deg,
                rgba(255, 255, 255, ${CONFIG.tilt.glareOpacity}) 0%,
                rgba(255, 255, 255, 0) 60%
            );
            transition: opacity 300ms ease;
        `;

        // Only add glare if card has relative/absolute positioning or set it
        if (getComputedStyle(card).position === 'static') {
            card.style.position = 'relative';
        }
        card.style.overflow = 'hidden';
        card.appendChild(glare);

        // Mouse enter
        card.addEventListener('mouseenter', () => {
            card.style.transition = 'none';
            glare.style.opacity = '1';
        });

        // Mouse move - calculate tilt
        card.addEventListener('mousemove', (e) => {
            const rect = card.getBoundingClientRect();
            const centerX = rect.left + rect.width / 2;
            const centerY = rect.top + rect.height / 2;

            const mouseX = e.clientX - centerX;
            const mouseY = e.clientY - centerY;

            // Calculate rotation (inverted for natural feel)
            const rotateY = (mouseX / (rect.width / 2)) * CONFIG.tilt.maxRotation;
            const rotateX = -(mouseY / (rect.height / 2)) * CONFIG.tilt.maxRotation;

            // Apply transform
            card.style.transform = `
                perspective(${CONFIG.tilt.perspective}px)
                rotateX(${rotateX}deg)
                rotateY(${rotateY}deg)
                scale3d(${CONFIG.tilt.scale}, ${CONFIG.tilt.scale}, ${CONFIG.tilt.scale})
            `;

            // Move glare based on mouse position
            const glareX = ((e.clientX - rect.left) / rect.width) * 100;
            const glareY = ((e.clientY - rect.top) / rect.height) * 100;
            glare.style.background = `
                radial-gradient(
                    circle at ${glareX}% ${glareY}%,
                    rgba(255, 255, 255, ${CONFIG.tilt.glareOpacity * 2}) 0%,
                    rgba(255, 255, 255, 0) 60%
                )
            `;
        });

        // Mouse leave - reset
        card.addEventListener('mouseleave', () => {
            card.style.transition = `transform ${CONFIG.tilt.speed}ms cubic-bezier(0.03, 0.98, 0.52, 0.99)`;
            card.style.transform = `
                perspective(${CONFIG.tilt.perspective}px)
                rotateX(0deg)
                rotateY(0deg)
                scale3d(1, 1, 1)
            `;
            glare.style.opacity = '0';
        });
    });

    // ========== MAGNETIC BUTTONS ==========
    const magneticButtons = document.querySelectorAll('.btn-primary, .btn-secondary, .btn-outline, .theme-toggle-btn, .btn-consent');

    magneticButtons.forEach(button => {
        let bounds;

        // Store original position
        button.style.transition = 'transform 0.3s cubic-bezier(0.33, 1, 0.68, 1)';

        button.addEventListener('mouseenter', () => {
            bounds = button.getBoundingClientRect();
        });

        button.addEventListener('mousemove', (e) => {
            if (!bounds) bounds = button.getBoundingClientRect();

            const centerX = bounds.left + bounds.width / 2;
            const centerY = bounds.top + bounds.height / 2;

            const deltaX = e.clientX - centerX;
            const deltaY = e.clientY - centerY;

            // Calculate magnetic pull
            const moveX = deltaX * CONFIG.magnet.strength;
            const moveY = deltaY * CONFIG.magnet.strength;

            button.style.transform = `translate(${moveX}px, ${moveY}px) scale(${CONFIG.magnet.scale})`;
        });

        button.addEventListener('mouseleave', () => {
            button.style.transform = 'translate(0px, 0px) scale(1)';
        });
    });

    // ========== HOVER GLOW EFFECT FOR CARDS ==========
    const glowCards = document.querySelectorAll('.glass-card, .card');

    glowCards.forEach(card => {
        card.addEventListener('mousemove', (e) => {
            const rect = card.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;

            card.style.setProperty('--glow-x', `${x}px`);
            card.style.setProperty('--glow-y', `${y}px`);
        });
    });

    // ========== RIPPLE EFFECT ON BUTTON CLICK ==========
    const rippleButtons = document.querySelectorAll('.btn-primary, .btn-secondary, .btn-outline, .btn-consent');

    rippleButtons.forEach(button => {
        button.style.position = 'relative';
        button.style.overflow = 'hidden';

        button.addEventListener('click', (e) => {
            const rect = button.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;

            const ripple = document.createElement('span');
            ripple.className = 'btn-ripple';
            ripple.style.cssText = `
                position: absolute;
                width: 0;
                height: 0;
                border-radius: 50%;
                background: rgba(255, 255, 255, 0.4);
                transform: translate(-50%, -50%);
                left: ${x}px;
                top: ${y}px;
                animation: rippleEffect 0.6s ease-out forwards;
                pointer-events: none;
            `;

            button.appendChild(ripple);

            setTimeout(() => ripple.remove(), 600);
        });
    });

    // Add ripple animation to document
    if (!document.getElementById('ripple-styles')) {
        const style = document.createElement('style');
        style.id = 'ripple-styles';
        style.textContent = `
            @keyframes rippleEffect {
                0% {
                    width: 0;
                    height: 0;
                    opacity: 1;
                }
                100% {
                    width: 300px;
                    height: 300px;
                    opacity: 0;
                }
            }
            
            /* Glow effect for cards */
            .glass-card::before,
            .card::before {
                content: '';
                position: absolute;
                top: var(--glow-y, 50%);
                left: var(--glow-x, 50%);
                width: 200px;
                height: 200px;
                background: radial-gradient(
                    circle,
                    rgba(56, 189, 248, 0.15) 0%,
                    transparent 70%
                );
                transform: translate(-50%, -50%);
                pointer-events: none;
                opacity: 0;
                transition: opacity 0.3s ease;
                border-radius: inherit;
            }
            
            .glass-card:hover::before,
            .card:hover::before {
                opacity: 1;
            }
            
            [data-theme="light"] .glass-card::before,
            [data-theme="light"] .card::before {
                background: radial-gradient(
                    circle,
                    rgba(14, 165, 233, 0.1) 0%,
                    transparent 70%
                );
            }
        `;
        document.head.appendChild(style);
    }

    console.log('✨ 3D Tilt Cards, Magnetic Buttons initialized');
});
