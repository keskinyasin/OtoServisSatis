// Seçilen gündeki dolu saatleri listede kapatır. Asıl kontrol sunucudadır.
(function () {
    const form = document.getElementById("randevuFormu");
    const gun = document.getElementById("Gun");
    const saat = document.getElementById("Saat");
    const bilgi = document.getElementById("saatBilgisi");

    async function saatleriGuncelle() {
        if (!gun.value) {
            return;
        }

        const secilenGun = gun.value;
        const yanit = await fetch(form.dataset.doluSaatler + "?gun=" + encodeURIComponent(secilenGun));
        // Bu sırada başka bir gün seçildiyse eski yanıtı kullanma.
        if (!yanit.ok || secilenGun !== gun.value) {
            return;
        }

        const dolu = await yanit.json();
        const secenekler = Array.from(saat.options);
        secenekler.forEach(function (secenek) {
            secenek.disabled = dolu.includes(Number(secenek.value));
            secenek.textContent = secenek.value.padStart(2, "0") + ".00" + (secenek.disabled ? " (dolu)" : "");
        });

        const bos = secenekler.filter(function (secenek) { return !secenek.disabled; });
        if (bos.length > 0 && saat.selectedOptions[0]?.disabled !== false) {
            saat.value = bos[0].value;
        }
        bilgi.textContent = bos.length > 0 ? "Bu gün " + bos.length + " boş saat var." : "Bu günde boş saat kalmadı, başka bir gün seç.";
    }

    gun.addEventListener("change", saatleriGuncelle);
    saatleriGuncelle();
})();
