window.factus = {
    // Entrega un archivo recibido del servidor en base64: lo descarga o lo abre en otra pestaña.
    file(base64, fileName, contentType, open) {
        const bytes = Uint8Array.from(atob(base64), c => c.charCodeAt(0));
        const url = URL.createObjectURL(new Blob([bytes], { type: contentType }));

        const link = document.createElement('a');
        link.href = url;
        if (open) link.target = '_blank';
        else link.download = fileName;
        link.click();

        setTimeout(() => URL.revokeObjectURL(url), 60000);
    },

    // Lleva la vista al inicio de una sección solo si no se alcanza a ver.
    show(id) {
        const element = document.getElementById(id);
        const top = element?.getBoundingClientRect().top;
        if (top < 0 || top > innerHeight * .6) element.scrollIntoView({ behavior: 'smooth', block: 'start' });
    }
};

// Ayuda de los campos: un solo globo para todos los botones «?», siempre dentro de la ventana.
(() => {
    const margin = 8;
    let bubble, owner;

    const hide = () => {
        if (!owner) return;
        bubble.hidden = true;
        owner.removeAttribute('aria-describedby');
        owner = null;
    };

    const show = button => {
        if (owner === button) return;
        hide();

        if (!bubble) {
            bubble = document.createElement('div');
            bubble.id = 'field-tip';
            bubble.className = 'tip-bubble';
            bubble.setAttribute('role', 'tooltip');
        }

        // Dentro del diálogo abierto, si lo hay: fuera quedaría detrás.
        (button.closest('dialog') ?? document.body).append(bubble);
        bubble.replaceChildren(button.dataset.tip);

        if (button.dataset.tipField) {
            const field = document.createElement('code');
            field.textContent = button.dataset.tipField;
            const line = document.createElement('span');
            line.append('En la API: ', field);
            bubble.append(line);
        }

        bubble.hidden = false;
        owner = button;
        button.setAttribute('aria-describedby', bubble.id);

        const anchor = button.getBoundingClientRect();
        const box = bubble.getBoundingClientRect();
        const left = Math.min(Math.max(margin, anchor.left + anchor.width / 2 - box.width / 2), innerWidth - box.width - margin);
        const above = anchor.top - box.height - margin;
        bubble.style.left = `${left}px`;
        bubble.style.top = `${above >= margin ? above : anchor.bottom + margin}px`;
    };

    const tipOf = event => event.target instanceof Element ? event.target.closest('[data-tip]') : null;

    document.addEventListener('pointerover', event => {
        const button = tipOf(event);
        if (button) show(button);
        else if (owner && document.activeElement !== owner && !bubble.contains(event.target)) hide();
    });
    document.addEventListener('focusin', event => tipOf(event) ? show(tipOf(event)) : hide());
    document.addEventListener('focusout', event => tipOf(event) && hide());
    document.addEventListener('click', event => tipOf(event) ? show(tipOf(event)) : hide());
    document.addEventListener('keydown', event => event.key === 'Escape' && hide());
    addEventListener('scroll', hide, { capture: true, passive: true });
    addEventListener('resize', hide);
})();

document.addEventListener('click', async event => {
    const button = event.target instanceof Element ? event.target.closest('[data-copy]') : null;
    if (!button) return;

    try {
        await navigator.clipboard.writeText(button.parentElement.querySelector('code').textContent);
        button.textContent = 'Copiado';
    } catch {
        button.textContent = 'No se pudo copiar';
    }
    setTimeout(() => button.textContent = 'Copiar', 2000);
});
