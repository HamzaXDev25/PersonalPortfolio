document.addEventListener("DOMContentLoaded", () => {
    // 1. Typing Effect for Hero Subtitle
    const roleElement = document.getElementById("typed-role");
    const roles = [
        "Microsoft Certified Full-Stack Developer",
        ".NET Backend Development Specialist",
        "ASP.NET Core MVC Developer"
    ];

    let roleIndex = 0;
    let charIndex = 0;
    let isDeleting = false;

    function typeEffect() {
        if (!roleElement) return;

        const currentRole = roles[roleIndex];
        roleElement.textContent = isDeleting
            ? currentRole.substring(0, charIndex - 1)
            : currentRole.substring(0, charIndex + 1);

        charIndex = isDeleting ? charIndex - 1 : charIndex + 1;

        let speed = isDeleting ? 40 : 75;

        if (!isDeleting && charIndex === currentRole.length) {
            speed = 1800;
            isDeleting = true;
        } else if (isDeleting && charIndex === 0) {
            isDeleting = false;
            roleIndex = (roleIndex + 1) % roles.length;
            speed = 400;
        }

        setTimeout(typeEffect, speed);
    }

    typeEffect();

    // 2. Scroll Progress Bar
    const progressBar = document.getElementById("scroll-progress");
    const updateProgress = () => {
        if (!progressBar) return;
        const scrollTop = window.scrollY;
        const docHeight = document.documentElement.scrollHeight - window.innerHeight;
        const progress = docHeight > 0 ? (scrollTop / docHeight) * 100 : 0;
        progressBar.style.width = `${progress}%`;
    };

    // 3. Modern Scroll-Reveal (guaranteed visible)
    const revealElements = document.querySelectorAll(".reveal");
    const revealOnScroll = () => {
        const triggerBottom = window.innerHeight * 0.92;
        revealElements.forEach((el) => {
            const rect = el.getBoundingClientRect();
            if (rect.top < triggerBottom) {
                el.classList.add("active");
            }
        });
    };

    window.addEventListener("scroll", () => {
        updateProgress();
        revealOnScroll();
    }, { passive: true });

    updateProgress();
    revealOnScroll();

    // 4. Cursor-Following Spotlight Glow on Glass Cards
    document.querySelectorAll(".glass-card").forEach((card) => {
        card.addEventListener("mousemove", (e) => {
            const rect = card.getBoundingClientRect();
            const x = ((e.clientX - rect.left) / rect.width) * 100;
            const y = ((e.clientY - rect.top) / rect.height) * 100;
            card.style.setProperty("--mouse-x", `${x}%`);
            card.style.setProperty("--mouse-y", `${y}%`);
        });
    });

    // 5. Auto-close mobile navbar on link click
    const navCollapse = document.getElementById("navbarNav");
    document.querySelectorAll(".navbar-nav .nav-link, .navbar-nav .btn").forEach((link) => {
        link.addEventListener("click", () => {
            if (navCollapse && navCollapse.classList.contains("show")) {
                const bsCollapse = bootstrap.Collapse.getInstance(navCollapse);
                bsCollapse?.hide();
            }
        });
    });

    // 6. Web3Forms Client-Side Contact Form Submission (Free Plan)
    const contactForm = document.getElementById("contact-form");
    const formAlert = document.getElementById("form-alert");
    const submitBtn = document.getElementById("submit-btn");

    if (contactForm) {
        contactForm.addEventListener("submit", async (e) => {
            e.preventDefault();

            if (!contactForm.checkValidity()) {
                contactForm.reportValidity();
                return;
            }

            const originalText = submitBtn.innerHTML;
            submitBtn.disabled = true;
            submitBtn.innerHTML = `<span class="spinner-border spinner-border-sm me-2"></span>Sending...`;

            const formData = new FormData(contactForm);
            const payload = Object.fromEntries(formData.entries());

            try {
                const response = await fetch("https://api.web3forms.com/submit", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "Accept": "application/json"
                    },
                    body: JSON.stringify(payload)
                });

                const result = await response.json();

                if (result.success) {
                    formAlert.className = "alert alert-success-custom mb-4";
                    formAlert.innerHTML = `<i class="bi bi-check-circle-fill me-2"></i>Thanks! Your message has been sent to hamzaawaris24@gmail.com.`;
                    contactForm.reset();
                } else {
                    formAlert.className = "alert alert-danger mb-4";
                    formAlert.innerHTML = `<i class="bi bi-exclamation-triangle-fill me-2"></i>${result.message || "Could not send message."}`;
                }
            } catch (err) {
                formAlert.className = "alert alert-danger mb-4";
                formAlert.innerHTML = `<i class="bi bi-exclamation-triangle-fill me-2"></i>Network error. Please try again or email me directly at hamzaawaris24@gmail.com.`;
            } finally {
                submitBtn.disabled = false;
                submitBtn.innerHTML = originalText;
            }
        });
    }
});
