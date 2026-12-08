var kavek = [];
var regiok = [];

function regioNeve(id) {
    for (var i = 0; i < regiok.length; i++) {
        if (regiok[i].id == id) {
            return regiok[i].country + " – " + regiok[i].region;
        }
    }
    return "";
}

function kaveNeve(id) {
    for (var i = 0; i < kavek.length; i++) {
        if (kavek[i].id == id) {
            return kavek[i].name;
        }
    }
    return "";
}

function szuresreIllik(kave, keresett) {
    var szoveg = (kave.name + " " + kave.tastingNotes + " " + regioNeve(kave.originId)).toLowerCase();
    return szoveg.includes(keresett.toLowerCase());
}

function fozesEllenorzese(adag, viz, ido, ertekeles) {
    if (adag == "" || viz == "" || ido == "" || ertekeles == "") {
        return "Tölts ki minden kötelező mezőt!";
    }
    if (Number(viz) <= Number(adag)) {
        return "A víz legyen több, mint a dózis!";
    }
    if (Number(ertekeles) < 1 || Number(ertekeles) > 10) {
        return "Az értékelés 1 és 10 között lehet!";
    }
    return "";
}

document.getElementById("mentesGomb").addEventListener("click", () => {
    var hiba = fozesEllenorzese(
        document.getElementById("adag").value,
        document.getElementById("viz").value,
        document.getElementById("ido").value,
        document.getElementById("ertekeles").value);
    if (hiba != "") {
        alert(hiba);
        return;
    }

    var tds = document.getElementById("tds").value;
    if (tds == "") {
        tds = null;
    }
    var fozesData = {
        "coffeeId": document.getElementById("kave").value,
        "method": document.getElementById("mod").value,
        "doseG": document.getElementById("adag").value,
        "waterG": document.getElementById("viz").value,
        "brewTimeSec": document.getElementById("ido").value,
        "tds": tds,
        "rating": document.getElementById("ertekeles").value
    }
    fetch("api/brews", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(fozesData)
    }).then(v => {
        if (v.ok) {
            naploBetoltese();
        } else {
            alert("Hibás adatok!");
        }
    })
})

function torles(id) {
    if (confirm("Biztosan törlöd ezt a főzést?")) {
        fetch(`api/brews/${id}`, {
            method: "DELETE"
        }).then(v => {
            naploBetoltese();
        })
    }
}

function elemzes(id) {
    fetch(`api/brews/${id}/analysis`).then(v => v.json()).then(o => {
        alert("Kioldási arány: " + o.kioldasiArany + "% (ideális: 18–22%)\n" +
              "Frissesség: " + o.frissesseg + "% (" + o.napok + " nappal a pörkölés után)\n" +
              o.ertekeles);
    })
}
