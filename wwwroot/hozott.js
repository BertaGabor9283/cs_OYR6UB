let aktivFuto = null;
let edzesek = []; 
let aktivCimke = null;

function idoSzoveg(mp) {
    let ora = Math.floor(mp / 3600);
    let perc = Math.floor((mp % 3600) / 60);
    let masodperc = mp % 60;
    let szoveg = String(perc).padStart(2, "0") + ":" + String(masodperc).padStart(2, "0");
    if (ora > 0) {
        szoveg = ora + ":" + szoveg;
    }
    return szoveg;
}

function tempoSzoveg(mp, km) {
    let mpPerKm = Math.round(mp / km);
    return Math.floor(mpPerKm / 60) + ":" + String(mpPerKm % 60).padStart(2, "0") + " /km";
}

function idoBeolvas(szoveg) {
    let regex = /^((\d+):)?(\d+):(\d\d)$/;
    if (!regex.test(szoveg)) {
        return null;
    }
    let reszek = szoveg.match(regex);
    let ora = Number(reszek[2] || 0);
    return ora * 3600 + Number(reszek[3]) * 60 + Number(reszek[4]);
}

function futokBetoltese(kivalasztando) {
    fetch("api/futok")
        .then(valasz => valasz.json())
        .then(futok => {
            let valaszto = document.getElementById("futoValaszto");
            valaszto.innerHTML = "";
            for (let i = 0; i < futok.length; i++) {
                let opcio = document.createElement("option");
                opcio.value = futok[i].futoSk;
                opcio.innerText = futok[i].nev;
                valaszto.appendChild(opcio);
            }
            if (kivalasztando == null) {
                kivalasztando = futok[0].futoSk;
            }
            futoKivalasztas(kivalasztando);
        });
}

function futoKivalasztas(id) {
    fetch("api/futok/" + id)
        .then(valasz => valasz.json())
        .then(futo => {
            aktivFuto = futo;
            aktivCimke = null;
            document.getElementById("futoValaszto").value = id;

            document.getElementById("futoAdatok").innerHTML =
                "<p><strong>" + futo.nev + "</strong><br>" +
                "<span class='halvany'>" + futo.varos + " · " + futo.szuletesiEv + " · max " + futo.maxPulzus + " bpm</span></p>" +
                "<p>" + futo.edzesSzam + " edzés · " + futo.osszKm.toFixed(1) + " km</p>";

            cipokMegjelenitese();
            elorejelzesMegjelenites();
            edzesekBetoltese();
            cimkekBetoltese();

            if (typeof varosBetoltes == "function") {
                varosBetoltes(futo.varos);
            }
        });
}

function cipokMegjelenitese() {
    let lista = document.getElementById("cipoLista");
    let valaszto = document.getElementById("cipo");
    lista.innerHTML = "";
    valaszto.innerHTML = "<option value=''>(nincs)</option>";

    for (let i = 0; i < aktivFuto.cipok.length; i++) {
        let c = aktivFuto.cipok[i];
        let arany = Math.min(100, c.futottKm / c.maxKm * 100);

        let sor = document.createElement("div");
        sor.innerHTML = c.marka + " " + c.modell +
            " <span class='halvany'>" + c.futottKm.toFixed(0) + " / " + c.maxKm + " km</span>" +
            "<div class='savtarto'><div class='sav' style='width:" + arany + "%'></div></div>";
        if (arany > 80) {
            sor.querySelector(".sav").classList.add("kopott");
        }
        lista.appendChild(sor);

        let opcio = document.createElement("option");
        opcio.value = c.cipoSk;
        opcio.innerText = c.marka + " " + c.modell;
        valaszto.appendChild(opcio);
    }
}

function elorejelzesMegjelenites() {
    let tarolo = document.getElementById("elorejelzesTartalom");
    let e = aktivFuto.elorejelzes;
    if (e == null) {
        tarolo.innerHTML = "<p class='halvany'>Nincs elég adat.</p>";
        return;
    }

    tarolo.innerHTML = "<p>Legjobb futás: <strong>" + e.alapTav + " km, " + idoSzoveg(e.alapMp) + "</strong> " +
        "<span class='halvany'>(" + tempoSzoveg(e.alapMp, e.alapTav) + ")</span></p>";

    let racs = document.createElement("div");
    racs.classList.add("elorejelzes-racs");
    for (let i = 0; i < e.idok.length; i++) {
        let doboz = document.createElement("div");
        doboz.innerHTML = "<strong>" + e.idok[i].nev + "</strong><br>" + idoSzoveg(e.idok[i].mp) +
            "<br><span class='halvany'>" + tempoSzoveg(e.idok[i].mp, e.idok[i].km) + "</span>";
        racs.appendChild(doboz);
    }
    tarolo.appendChild(racs);
}

function edzesekBetoltese() {
    fetch("api/edzesek?futoId=" + aktivFuto.futoSk)
        .then(valasz => valasz.json())
        .then(adat => {
            edzesek = adat;
            tablaRajzolas();
        });
}

function cimkekBetoltese() {
    fetch("api/edzesek/cimkek?futoId=" + aktivFuto.futoSk)
        .then(valasz => valasz.json())
        .then(cimkek => {
            let tarolo = document.getElementById("cimkek");
            tarolo.innerHTML = "";
            for (let i = 0; i < cimkek.length; i++) {
                let cimke = cimkek[i].cimke;
                let span = document.createElement("span");
                span.classList.add("cimke");
                if (cimke == aktivCimke) {
                    span.classList.add("aktiv");
                }
                span.innerText = "#" + cimke + " (" + cimkek[i].darab + ")";
                span.addEventListener("click", () => {
                    if (aktivCimke == cimke) {
                        aktivCimke = null;
                    } else {
                        aktivCimke = cimke;
                    }
                    cimkekBetoltese();
                    tablaRajzolas();
                });
                tarolo.appendChild(span);
            }
        });
}

function tablaRajzolas() {
    let kereses = document.getElementById("szuro").value.toLowerCase();
    let rendezes = document.getElementById("rendezes").value;

    let lista = [];
    for (let i = 0; i < edzesek.length; i++) {
        let e = edzesek[i];
        let megjegyzes = (e.megjegyzes || "").toLowerCase();
        if (megjegyzes.includes(kereses) && (aktivCimke == null || e.cimkek.includes(aktivCimke))) {
            lista.push(e);
        }
    }

    lista.sort((a, b) => {
        if (rendezes == "tav") return b.tavolsagKm - a.tavolsagKm;
        if (rendezes == "tempo") return a.idotartamMp / a.tavolsagKm - b.idotartamMp / b.tavolsagKm;
        return b.datum.localeCompare(a.datum);
    });

    let tabla = document.getElementById("edzesTabla");
    tabla.innerHTML = "";
    for (let i = 0; i < lista.length; i++) {
        let e = lista[i];
        let sor = document.createElement("tr");
        sor.innerHTML =
            "<td>" + e.datum + "</td>" +
            "<td>" + e.tavolsagKm.toFixed(2) + "</td>" +
            "<td>" + idoSzoveg(e.idotartamMp) + "</td>" +
            "<td>" + tempoSzoveg(e.idotartamMp, e.tavolsagKm) + "</td>" +
            "<td>" + (e.atlagPulzus || "–") + "</td>" +
            "<td>" + (e.megjegyzes || "") + "</td>";

        sor.addEventListener("click", () => edzesSzerkesztes(e.edzesSk));

        let cella = document.createElement("td");
        let gomb = document.createElement("button");
        gomb.classList.add("torles");
        gomb.innerText = "✕";
        gomb.addEventListener("click", (esemeny) => {
            esemeny.stopPropagation();
            edzesTorles(e.edzesSk);
        });
        cella.appendChild(gomb);
        sor.appendChild(cella);

        tabla.appendChild(sor);
    }
}

function urlapUrites() {
    document.getElementById("edzesForm").reset();
    document.getElementById("edzesSk").value = "";
    document.getElementById("datum").value = new Date().toISOString().slice(0, 10);
    document.getElementById("urlapCim").innerText = "Új edzés";
    document.getElementById("hiba").innerText = "";
}

function edzesSzerkesztes(id) {
    fetch("api/edzesek/" + id)
        .then(valasz => valasz.json())
        .then(e => {
            document.getElementById("edzesSk").value = e.edzesSk;
            document.getElementById("datum").value = e.datum;
            document.getElementById("tav").value = e.tavolsagKm;
            document.getElementById("ido").value = idoSzoveg(e.idotartamMp);
            document.getElementById("pulzus").value = e.atlagPulzus || "";
            document.getElementById("cipo").value = e.cipoFk || "";
            document.getElementById("megjegyzes").value = e.megjegyzes || "";
            document.getElementById("urlapCim").innerText = "Edzés módosítása (#" + e.edzesSk + ")";
        });
}

function edzesMentes(esemeny) {
    esemeny.preventDefault();

    let mp = idoBeolvas(document.getElementById("ido").value.trim());
    if (mp == null || mp <= 0) {
        document.getElementById("hiba").innerText = "Az idő formátuma: óó:pp:mm vagy pp:mm";
        return;
    }

    let cipo = document.getElementById("cipo").value;
    let pulzus = document.getElementById("pulzus").value;
    let adat = {
        futoFk: aktivFuto.futoSk,
        cipoFk: cipo ? Number(cipo) : null,
        datum: document.getElementById("datum").value,
        tavolsagKm: Number(document.getElementById("tav").value),
        idotartamMp: mp,
        atlagPulzus: pulzus ? Number(pulzus) : null,
        megjegyzes: document.getElementById("megjegyzes").value
    };

    let id = document.getElementById("edzesSk").value;
    let url = "api/edzesek";
    if (id) {
        url = "api/edzesek/" + id + "/modosit";
    }

    fetch(url, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(adat)
    })
        .then(valasz => {
            if (!valasz.ok) {
                document.getElementById("hiba").innerText = "Mentés sikertelen!";
                return;
            }
            urlapUrites();
            futoKivalasztas(aktivFuto.futoSk);
        });
}

function edzesTorles(id) {
    if (!confirm("Biztosan törlöd ezt az edzést?")) {
        return;
    }
    fetch("api/edzesek/" + id, { method: "DELETE" })
        .then(valasz => {
            if (valasz.ok) {
                futoKivalasztas(aktivFuto.futoSk);
            }
        });
}

function atnevezes(esemeny) {
    esemeny.preventDefault();
    let nev = document.getElementById("ujNev").value.trim();
    if (nev == "") {
        return;
    }
    fetch("api/futok/" + aktivFuto.futoSk + "/nev", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ nev: nev })
    })
        .then(valasz => {
            if (valasz.ok) {
                document.getElementById("ujNev").value = "";
                futokBetoltese(aktivFuto.futoSk);
            }
        });
}


document.getElementById("futoValaszto").addEventListener("change", (e) => futoKivalasztas(e.target.value));
document.getElementById("szuro").addEventListener("input", tablaRajzolas);
document.getElementById("rendezes").addEventListener("change", tablaRajzolas);
document.getElementById("edzesForm").addEventListener("submit", edzesMentes);
document.getElementById("megse").addEventListener("click", urlapUrites);
document.getElementById("atnevezesForm").addEventListener("submit", atnevezes);

urlapUrites();
futokBetoltese(null);
