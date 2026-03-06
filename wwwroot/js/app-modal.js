(function () {
    window.AppModal = {

        initSelects(context = document) {
            $(context).find('.selectpicker').each(function () {
                const $el = $(this);
                if (!$el.data('sp-init')) {
                    $el.selectpicker({
                        width: '100%',
                        liveSearch: true,
                        container: 'body'
                    });
                    $el.data('sp-init', true);
                } else {
                    $el.selectpicker('refresh');
                }
            });
        },

        open(id) {
            const modalEl = document.getElementById(id);
            if (!modalEl) return;

            const modal = new bootstrap.Modal(modalEl, {
                backdrop: 'static',
                keyboard: false
            });

            modal.show();
            this.initSelects(modalEl);
        },

        close(id) {
            const modalEl = document.getElementById(id);
            if (!modalEl) return;

            const instance = bootstrap.Modal.getInstance(modalEl);
            if (instance) instance.hide();
        }
    };
})();