(() => {
    "use strict";

    class TutorialPlayer {
        constructor(root) {
            this.root = root;
            this.steps = Array.from(root.querySelectorAll("[data-tutorial-step]"))
                .map(section => ({
                    section,
                    heading: section.querySelector("[data-step-heading]")
                }));

            if (!this.steps.length || this.steps.some(step => !step.heading?.id)) {
                throw new Error("Tutorial steps or headings are missing.");
            }

            this.byId = new Map(this.steps.map(step => [step.heading.id, step]));
            this.numberLinks = Array.from(root.querySelectorAll(".step-number"));

            if (this.byId.size !== this.steps.length ||
                this.numberLinks.length !== this.steps.length ||
                this.numberLinks.some(link => !this.byId.has(link.hash.slice(1)))) {
                throw new Error("Tutorial step navigation is invalid.");
            }

            // Native fragment links change the URL and browser history.
            window.addEventListener("hashchange", () => this.handleHashChange());

            // Clicking the already-current fragment may not fire hashchange.
            root.addEventListener("click", event => {
                const link = event.target.closest?.("a[data-step-link]");
                if (!link || event.button !== 0 || event.defaultPrevented ||
                    event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) {
                    return;
                }
                if (link.hash === window.location.hash && this.byId.has(link.hash.slice(1))) {
                    event.preventDefault();
                    this.show(link.hash.slice(1), true);
                }
            });

            const initial = this.byId.get(window.location.hash.slice(1)) || this.steps[0];
            this.show(initial.heading.id, false);

            // A shared link may target a step other than the first.
            if (this.byId.has(window.location.hash.slice(1))) {
                initial.heading.scrollIntoView({ block: "start" });
            }
        }

        handleHashChange() {
            const hash = window.location.hash.slice(1);
            if (this.byId.has(hash)) {
                this.show(hash, true);
            } else if (!hash) {
                this.show(this.steps[0].heading.id, true);
            }
            // Ignore other anchors, e.g. the site's #main skip link.
        }

        show(id, moveFocus = false) {
            const current = this.byId.get(id);
            if (!current) return;

            // Reveal and focus the destination before hiding the old step.
            current.section.hidden = false;
            if (moveFocus) {
                current.heading.focus({ preventScroll: true });
            }

            for (const step of this.steps) {
                step.section.hidden = step !== current;
            }

            for (const link of this.numberLinks) {
                if (link.hash.slice(1) === id) {
                    link.setAttribute("aria-current", "step");
                } else {
                    link.removeAttribute("aria-current");
                }
            }

            if (moveFocus) {
                current.heading.scrollIntoView({ block: "start" });
            }
        }
    }

    document.querySelectorAll("[data-tutorial]").forEach(root => {
        try {
            new TutorialPlayer(root);
        } catch (error) {
            // Fail open: preserve readable content if enhancement fails.
            root.querySelectorAll("[data-tutorial-step]").forEach(s => s.hidden = false);
            root.querySelectorAll(".step-number").forEach(a => a.removeAttribute("aria-current"));
            console.error("Tutorial enhancement unavailable:", error);
        }
    });
})();
