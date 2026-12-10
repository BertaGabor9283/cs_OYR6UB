function varosBetoltes(varos) {
    let tarolo = document.getElementById("varosTartalom");
    tarolo.innerHTML = "";

    fetch("https://hu.wikipedia.org/api/rest_v1/page/summary/" + varos)
        .then(valasz => valasz.json())
        .then(adat => {
            let kep = document.createElement("img");
            kep.src = adat.thumbnail.source;
            tarolo.appendChild(kep);

            let leiras = document.createElement("p");
            leiras.innerText = adat.extract;
            tarolo.appendChild(leiras);

            fetch("https://api.open-meteo.com/v1/forecast?latitude=" + adat.coordinates.lat +
                "&longitude=" + adat.coordinates.lon + "&current=temperature_2m")
                .then(valasz => valasz.json())
                .then(idojaras => {
                    let homerseklet = document.createElement("h3");
                    homerseklet.innerText = varos + ": most " + idojaras.current.temperature_2m + " °C";
                    tarolo.appendChild(homerseklet);
                });


        });
}