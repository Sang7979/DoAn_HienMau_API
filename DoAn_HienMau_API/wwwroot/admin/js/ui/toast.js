// wwwroot/admin/js/ui/toast.js
const elId = "toast";
let timer = null;

export function toast(message, ms = 2200) {
    const el = document.getElementById(elId);
    if (!el) {
        console.warn("toast element not found (#toast). Message:", message);
        return;
    }

    el.textContent = message ?? "";
    el.classList.add("show");

    if (timer) clearTimeout(timer);
    timer = setTimeout(() => {
        el.classList.remove("show");
    }, ms);
}
