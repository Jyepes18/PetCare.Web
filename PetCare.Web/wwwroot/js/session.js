// A tab that changes accounts starts a fresh circuit in every other open tab.
window.petcareSession = (() => {
    const key = "petcare.access_token";
    window.addEventListener("storage", event => {
        if (event.storageArea === localStorage && (event.key === key || event.key === null)) {
            location.reload();
        }
    });
    window.addEventListener("pageshow", event => {
        if (event.persisted) location.reload();
    });
    return {
        read: () => localStorage.getItem(key),
        save: token => localStorage.setItem(key, token),
        remove: expected => {
            if (localStorage.getItem(key) === expected) localStorage.removeItem(key);
        }
    };
})();