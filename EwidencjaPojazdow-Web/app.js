(function () {
  const nrRejEl = document.getElementById('nrRej');
  const markaEl = document.getElementById('marka');
  const modelEl = document.getElementById('model');
  const rokEl = document.getElementById('rok');
  const dataPrzegladuEl = document.getElementById('dataPrzegladu');
  const wlascicielEl = document.getElementById('wlasciciel');
  const formPojazd = document.getElementById('formPojazd');
  const tabelaPojazdy = document.getElementById('tabelaPojazdy');
  const modalPojazd = document.getElementById('modalPojazd');
  const modalUsun = document.getElementById('modalUsun');
  const pojazdIndexEl = document.getElementById('pojazdIndex');
  const modalPojazdLabel = document.getElementById('modalPojazdLabel');
  const btnZapisz = document.getElementById('btnZapisz');
  const usunNrRej = document.getElementById('usunNrRej');
  const btnPotwierdzUsun = document.getElementById('btnPotwierdzUsun');
  const alertContainer = document.getElementById('alertContainer');

  let pojazdy = [];
  let indeksDoUsuniecia = null;

  const nrRejPattern = /^[A-Za-z0-9\s\-]{2,10}$/;

  function pokazAlert(wiadomosc, typ) {
    const id = 'alert-' + Date.now();
    const html = '<div id="' + id + '" class="alert alert-' + typ + ' alert-dismissible fade show" role="alert">' + wiadomosc + '<button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Zamknij"></button></div>';
    alertContainer.insertAdjacentHTML('beforeend', html);
    setTimeout(function () {
      const el = document.getElementById(id);
      if (el) {
        const bsAlert = bootstrap.Alert.getOrCreateInstance(el);
        bsAlert.close();
      }
    }, 4000);
  }

  function walidujNrRej(v) {
    return typeof v === 'string' && nrRejPattern.test(v.trim());
  }

  function walidujRok(v) {
    const num = parseInt(v, 10);
    return !isNaN(num) && num >= 1900 && num <= 2030;
  }

  function walidujData(v) {
    if (!v) return false;
    const d = new Date(v);
    return !isNaN(d.getTime());
  }

  function odswiezTabele() {
    tabelaPojazdy.innerHTML = '';
    pojazdy.forEach(function (p, i) {
      const tr = document.createElement('tr');
      tr.innerHTML = '<td>' + escapeHtml(p.nrRej) + '</td><td>' + escapeHtml(p.marka) + '</td><td>' + escapeHtml(p.model) + '</td><td>' + p.rok + '</td><td>' + formatDate(p.dataPrzegladu) + '</td><td>' + escapeHtml(p.wlasciciel) + '</td><td class="text-end"><button type="button" class="btn btn-sm btn-outline-primary me-1 edytuj" data-index="' + i + '">Edytuj</button><button type="button" class="btn btn-sm btn-outline-danger usun" data-index="' + i + '">Usuń</button></td>';
      tabelaPojazdy.appendChild(tr);
    });
    tabelaPojazdy.querySelectorAll('.edytuj').forEach(function (btn) {
      btn.addEventListener('click', onEdytuj);
    });
    tabelaPojazdy.querySelectorAll('.usun').forEach(function (btn) {
      btn.addEventListener('click', onUsun);
    });
  }

  function escapeHtml(s) {
    if (s == null) return '';
    const div = document.createElement('div');
    div.textContent = s;
    return div.innerHTML;
  }

  function formatDate(s) {
    if (!s) return '';
    const d = new Date(s);
    if (isNaN(d.getTime())) return s;
    const y = d.getFullYear();
    const m = String(d.getMonth() + 1).padStart(2, '0');
    const day = String(d.getDate()).padStart(2, '0');
    return day + '.' + m + '.' + y;
  }

  function czyscFormularz() {
    pojazdIndexEl.value = '';
    formPojazd.reset();
    nrRejEl.classList.remove('is-invalid');
    markaEl.classList.remove('is-invalid');
    rokEl.classList.remove('is-invalid');
    dataPrzegladuEl.classList.remove('is-invalid');
    wlascicielEl.classList.remove('is-invalid');
  }

  function ustawTrybEdycji(index) {
    modalPojazdLabel.textContent = 'Edytuj pojazd';
    btnZapisz.textContent = 'Zapisz';
    const p = pojazdy[index];
    pojazdIndexEl.value = String(index);
    nrRejEl.value = p.nrRej;
    markaEl.value = p.marka;
    modelEl.value = p.model || '';
    rokEl.value = String(p.rok);
    dataPrzegladuEl.value = p.dataPrzegladu ? p.dataPrzegladu.substring(0, 10) : '';
    wlascicielEl.value = p.wlasciciel;
  }

  function ustawTrybDodawania() {
    modalPojazdLabel.textContent = 'Dodaj pojazd';
    btnZapisz.textContent = 'Zapisz';
    czyscFormularz();
  }

  function onEdytuj(e) {
    const index = parseInt(e.currentTarget.getAttribute('data-index'), 10);
    ustawTrybEdycji(index);
    const modal = new bootstrap.Modal(modalPojazd);
    modal.show();
  }

  function onUsun(e) {
    const index = parseInt(e.currentTarget.getAttribute('data-index'), 10);
    indeksDoUsuniecia = index;
    usunNrRej.textContent = pojazdy[index].nrRej;
    const modal = new bootstrap.Modal(modalUsun);
    modal.show();
  }

  btnPotwierdzUsun.addEventListener('click', function () {
    if (indeksDoUsuniecia !== null) {
      pojazdy.splice(indeksDoUsuniecia, 1);
      indeksDoUsuniecia = null;
      odswiezTabele();
      bootstrap.Modal.getInstance(modalUsun).hide();
      pokazAlert('Pojazd został usunięty.', 'success');
    }
  });

  document.getElementById('btnDodaj').addEventListener('click', function () {
    ustawTrybDodawania();
  });

  modalPojazd.addEventListener('show.bs.modal', function (e) {
    if (e.relatedTarget && e.relatedTarget.id === 'btnDodaj') {
      ustawTrybDodawania();
    }
  });

  modalPojazd.addEventListener('hidden.bs.modal', function () {
    czyscFormularz();
  });

  formPojazd.addEventListener('submit', function (e) {
    e.preventDefault();
    const nrRej = nrRejEl.value.trim();
    const marka = markaEl.value.trim();
    const model = modelEl.value.trim();
    const rokVal = rokEl.value;
    const dataVal = dataPrzegladuEl.value;
    const wlasciciel = wlascicielEl.value.trim();

    let valid = true;
    if (!walidujNrRej(nrRej)) {
      nrRejEl.classList.add('is-invalid');
      valid = false;
    } else {
      nrRejEl.classList.remove('is-invalid');
    }
    if (!marka) {
      markaEl.classList.add('is-invalid');
      valid = false;
    } else {
      markaEl.classList.remove('is-invalid');
    }
    if (!walidujRok(rokVal)) {
      rokEl.classList.add('is-invalid');
      valid = false;
    } else {
      rokEl.classList.remove('is-invalid');
    }
    if (!walidujData(dataVal)) {
      dataPrzegladuEl.classList.add('is-invalid');
      valid = false;
    } else {
      dataPrzegladuEl.classList.remove('is-invalid');
    }
    if (!wlasciciel) {
      wlascicielEl.classList.add('is-invalid');
      valid = false;
    } else {
      wlascicielEl.classList.remove('is-invalid');
    }
    if (!valid) {
      pokazAlert('Popraw błędy w formularzu.', 'danger');
      return;
    }

    const rekord = {
      nrRej: nrRej,
      marka: marka,
      model: model,
      rok: parseInt(rokVal, 10),
      dataPrzegladu: dataVal,
      wlasciciel: wlasciciel
    };

    const idx = pojazdIndexEl.value;
    if (idx !== '') {
      const i = parseInt(idx, 10);
      if (i >= 0 && i < pojazdy.length) {
        pojazdy[i] = rekord;
        pokazAlert('Pojazd został zaktualizowany.', 'success');
      }
    } else {
      pojazdy.push(rekord);
      pokazAlert('Pojazd został dodany.', 'success');
    }
    odswiezTabele();
    bootstrap.Modal.getInstance(modalPojazd).hide();
  });

  nrRejEl.addEventListener('input', function () {
    if (this.value.trim() !== '') {
      this.classList.remove('is-invalid');
    }
  });
  rokEl.addEventListener('input', function () {
    if (walidujRok(this.value)) {
      this.classList.remove('is-invalid');
    }
  });
  dataPrzegladuEl.addEventListener('input', function () {
    if (walidujData(this.value)) {
      this.classList.remove('is-invalid');
    }
  });

  odswiezTabele();
})();
