function kavekMegjelenitese() {
    var keresett = document.getElementById("szuro").value;
    var lista = document.getElementById("kaveLista");
    lista.innerHTML = "";

    for (var i = 0; i < kavek.length; i++) {
        if (szuresreIllik(kavek[i], keresett)) {
            var kartya = document.createElement("div");
            kartya.className = "kartya";
            kartya.innerHTML = `
                <span class="pont">${kavek[i].scaScore}</span>
                <h3>${kavek[i].name}</h3>
                <div class="halvany">${regioNeve(kavek[i].originId)}</div>
                <p>${kavek[i].process}, ${kavek[i].roastLevel} pörkölés</p>
                <p>${kavek[i].tastingNotes}</p>
                <p><b>${kavek[i].priceHuf250g} Ft</b> / 250 g</p>
                <div class="halvany">Pörkölve: ${kavek[i].roastDate}</div>`;
            lista.appendChild(kartya);
        }
    }
}

function kaveValasztoFeltoltese() {
    var valaszto = document.getElementById("kave");
    for (var i = 0; i < kavek.length; i++) {
        var opcio = document.createElement("option");
        opcio.value = kavek[i].id;
        opcio.textContent = kavek[i].name;
        valaszto.appendChild(opcio);
    }
}

document.getElementById("szuro").addEventListener("input", () => {
    kavekMegjelenitese();
})

function naploBetoltese() {
    fetch("api/brews").then(v => v.json()).then(o => {
        var tabla = document.getElementById("tb_naplo");
        tabla.innerHTML = "";
        for (var i = 0; i < o.length; i++) {
            var sor = document.createElement("tr");
            sor.innerHTML = `
                <td>${o[i].brewedAt.substring(0, 10)}</td>
                <td>${kaveNeve(o[i].coffeeId)}</td>
                <td>${o[i].method}</td>
                <td>${o[i].doseG}</td>
                <td>${o[i].waterG}</td>
                <td>${o[i].brewTimeSec}</td>
                <td>${o[i].tds}</td>
                <td>${o[i].rating}</td>
                <td>
                    <button onclick="elemzes(${o[i].id})">Elemzés</button>
                    <button onclick="torles(${o[i].id})">Törlés</button>
                </td>`;
            tabla.appendChild(sor);
        }
    })
}

fetch("api/origins").then(v => v.json()).then(o => {
    regiok = o;
    fetch("api/coffees").then(v => v.json()).then(o2 => {
        kavek = o2;
        kavekMegjelenitese();
        kaveValasztoFeltoltese();
        naploBetoltese();
    })
    for (var i = 0; i < o.length; i++) {
        idojarasKartya(o[i]);
    }
})

function idojarasKartya(regio) {
    var url = `https://api.open-meteo.com/v1/forecast?latitude=${regio.latitude}&longitude=${regio.longitude}&current=temperature_2m,relative_humidity_2m`;
    fetch(url).then(v => v.json()).then(o => {
        var kartya = document.createElement("div");
        kartya.className = "kartya";
        kartya.innerHTML = `
            <h3>${regio.region}, ${regio.country}</h3>
            <div class="halvany">${regio.altitudeM} m magasan</div>
            <p><b>${o.current.temperature_2m} °C</b>, páratartalom: ${o.current.relative_humidity_2m}%</p>`;
        document.getElementById("idojarasLista").appendChild(kartya);
    })
}

fetch("https://api.frankfurter.dev/v1/latest?base=EUR&symbols=HUF,USD").then(v => v.json()).then(o => {
    var dollar = o.rates.HUF / o.rates.USD;
    document.getElementById("arfolyam").textContent =
        `Árfolyam (${o.date}): 1 EUR = ${o.rates.HUF} Ft, 1 USD = ${dollar.toFixed(1)} Ft`;
})
