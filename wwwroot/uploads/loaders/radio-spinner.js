// Minimal loader controller to avoid 404 and allow optional usage
(function () {
  var overlayId = 'radioSpinnerOverlay';
  function ensureOverlay() {
    var existing = document.getElementById(overlayId);
    if (existing) return existing;
    var overlay = document.createElement('div');
    overlay.id = overlayId;
    overlay.className = 'radio-spinner-overlay';
    var spinner = document.createElement('div');
    spinner.className = 'radio-spinner';
    overlay.appendChild(spinner);
    document.body.appendChild(overlay);
    return overlay;
  }
  window.RadioSpinner = {
    show: function () {
      var o = ensureOverlay();
      o.style.display = 'flex';
    },
    hide: function () {
      var o = ensureOverlay();
      o.style.display = 'none';
    }
  };
})();