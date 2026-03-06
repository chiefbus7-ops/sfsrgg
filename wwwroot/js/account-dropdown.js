(function(){
    var __accddCounter = 0;
    window.createAccountDropdown = function(opts){
        var $container = $(opts.container);
        var idBase = 'accdd-' + (++__accddCounter);
        var ids = {
            hidden: (opts.hiddenId ? opts.hiddenId.replace('#','') : (idBase + '-hidden')),
            btn: idBase + '-btn',
            search: idBase + '-search',
            tree: idBase + '-tree'
        };
        var placeholder = opts.placeholder || 'اختر الحساب';
        var html =
            '<div class="dropdown w-100 tree-dropdown">' +
            (opts.hiddenId ? '' : '<input type="hidden" id="'+ids.hidden+'" value="">') +
            '<button class="btn btn-light dropdown-toggle w-100 text-end" id="'+ids.btn+'" data-bs-toggle="dropdown" aria-expanded="false">'+placeholder+'</button>' +
            '<div class="dropdown-menu w-100 p-2" style="max-height: 420px; overflow-y: auto;">' +
            '<input type="text" id="'+ids.search+'" class="form-control form-control-sm mb-2" placeholder="بحث في الحسابات">' +
            '<div id="'+ids.tree+'"></div>' +
            '</div>' +
            '</div>';
        $container.empty().append(html);
        var onSel = function(node){
            if (opts.onlyPrimary && !node.isPrimary) { return; }
            if (opts.onSelected) opts.onSelected(node);
        };
        window.initAccountTree({
            treeSelector: '#'+ids.tree,
            dropdownBtnSelector: '#'+ids.btn,
            hiddenInputSelector: '#'+ids.hidden,
            searchInputSelector: '#'+ids.search,
            selectParents: !!opts.selectParents,
            endpoint: opts.endpoint || '/AccountTree/GetAccountTree',
            onSelected: onSel
        });
        $('#'+ids.btn).on('shown.bs.dropdown', function(){ setTimeout(function(){ $('#'+ids.search).trigger('focus'); }, 10); });
        var hiddenSel = '#'+ids.hidden;
        return {
            getValue: function(){ return $(hiddenSel).val(); },
            setText: function(t){ $('#'+ids.btn).text(t || placeholder); },
            setValue: function(v, t){ $(hiddenSel).val(v); if (t) $('#'+ids.btn).text(t); },
            clear: function(){ $(hiddenSel).val(''); $('#'+ids.btn).text(placeholder); }
        };
    };
})(); 
