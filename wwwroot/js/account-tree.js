// wwwroot/js/account-tree.js
(function () {
    // Inject custom tree styles
    const styleId = 'custom-tree-style';
    if (!document.getElementById(styleId)) {
        const style = document.createElement('style');
        style.id = styleId;
        style.innerHTML = `
            .custom-tree ul { list-style: none; padding-right: 20px; margin: 0; }
            .custom-tree li { position: relative; }
            .custom-tree .tree-item { display: flex; align-items: center; padding: 4px 8px; cursor: pointer; border-radius: 4px; transition: background 0.2s; }
            .custom-tree .tree-item:hover { background-color: #f0f2f5; }
            [data-bs-theme="dark"] .custom-tree .tree-item:hover { background-color: #2c313a !important; }
            .custom-tree .tree-item.selected { background-color: #e3f2fd; color: #0d6efd; font-weight: bold; }
            .custom-tree .tree-toggler { width: 20px; height: 20px; display: flex; align-items: center; justify-content: center; margin-left: 5px; cursor: pointer; color: #6c757d; transition: transform 0.2s; }
            .custom-tree .tree-toggler:hover { color: #0d6efd; }
            .custom-tree .tree-toggler.expanded { transform: rotate(90deg); }
            .custom-tree .tree-icon { margin-left: 8px; color: #ffc107; }
            .custom-tree .tree-text { flex-grow: 1; font-size: 14px; }
            .custom-tree .tree-item.non-selectable { cursor: not-allowed; }
            .custom-tree .tree-item .tree-block-icon { margin-left: 8px; color: #dc3545; opacity: 0; transition: opacity 0.15s; pointer-events: none; }
            .custom-tree .tree-item.non-selectable:hover .tree-block-icon { opacity: 1; }
            .custom-tree .tree-children { display: none; }
            .custom-tree .tree-children.show { display: block; }
            .custom-tree .no-results { padding: 10px; text-align: center; color: #999; font-size: 13px; }
            .tree-dropdown .dropdown-menu ul,
            .tree-dropdown .dropdown-menu li,
            .tree-dropdown .custom-tree ul,
            .tree-dropdown .custom-tree li { list-style: none !important; padding: 0 !important; margin: 0 !important; }
            .tree-dropdown .custom-tree ul { padding-right: 18px !important; }
            .tree-dropdown .btn { background-color: var(--form-control-bg, #1e1f27) !important; color: var(--input-text, #d1d5db) !important; border: 1px solid var(--tree-border, #374151) !important; }
            .tree-dropdown .dropdown-menu { background-color: var(--dropdown-bg, #1e1f27) !important; border: 1px solid var(--tree-border, #374151) !important; }
        `;
        document.head.appendChild(style);
    }

    function normalizeText(x) {
        const raw = String(x.text ?? '').trim();
        if (raw && /[A-Za-z0-9\u0600-\u06FF]/.test(raw)) return raw;
        const name = String(x.name ?? x.accountName ?? '').trim();
        const code = String(x.accountNumber ?? '').trim();
        const t = [code, name].filter(Boolean).join(' - ').trim();
        return t || '—';
    }

    window.initAccountTree = function (opts) {
        const $treeContainer = $(opts.treeSelector);
        const $hidden = $(opts.hiddenInputSelector);
        const $btn = $(opts.dropdownBtnSelector);
        const $search = $(opts.searchInputSelector);

        // Clear container and add class
        $treeContainer.empty().addClass('custom-tree');
        $treeContainer.html('<div class="text-center p-3 text-muted"><i class="fas fa-spinner fa-spin me-2"></i>جاري التحميل...</div>');

        // Fetch data
        $.getJSON(opts.endpoint, function (res) {
            // Handle response format
            const rawData = (res && res.data) ? res.data : (Array.isArray(res) ? res : []);
            
            // Map to standard format
            const nodes = rawData.map(x => {
                const id = String(x.id ?? x.accountId ?? x.value ?? "").trim();
                let parent = String(x.parent ?? x.parentId ?? x.parentAccountId ?? "#").trim() || "#";
                if (parent === "0" || parent === "null") parent = "#";
                const text = normalizeText(x);
                const isPrimary = Number(x.AccountType ?? x.accountType ?? (x.li_attr && x.li_attr.data_type) ?? x.data_type ?? x.isPrimary) === 1;
                return { id, parent, text, original: x, children: [], isPrimary };
            }).filter(n => n.id);

            // Build hierarchy
            const nodeMap = {};
            const roots = [];

            // Initialize map
            nodes.forEach(n => {
                n.children = [];
                nodeMap[n.id] = n;
            });

            // Link children to parents
            nodes.forEach(n => {
                if (n.parent === "#" || n.parent === "0" || n.parent === "null" || !nodeMap[n.parent]) {
                    roots.push(n);
                } else {
                    nodeMap[n.parent].children.push(n);
                }
            });

            // Render Tree
            $treeContainer.empty();
            if (nodes.length === 0) {
                $treeContainer.html('<div class="no-results">لا توجد حسابات</div>');
                return;
            }

            const $ul = $('<ul>');
            roots.forEach(root => {
                $ul.append(renderNode(root));
            });
            $treeContainer.append($ul);

            // Helper to render a node recursively
            function renderNode(node) {
                const hasChildren = node.children && node.children.length > 0;
                const $li = $('<li>');
                
                const $itemDiv = $('<div>').addClass('tree-item').attr('data-id', node.id).attr('data-text', node.text);
                const nonSelectable = (opts.selectParents === false && (hasChildren || node.isPrimary === true));
                if (nonSelectable) $itemDiv.addClass('non-selectable');
                
                // Toggler icon
                const $toggler = $('<span>').addClass('tree-toggler');
                if (hasChildren) {
                    $toggler.html('<i class="fas fa-chevron-left"></i>'); // RTL arrow (left points into content)
                    $toggler.on('click', function(e) {
                        e.stopPropagation();
                        toggleNode($(this), $li.find('> .tree-children'));
                    });
                } else {
                    $toggler.html('<i class="fas fa-circle" style="font-size: 6px; opacity: 0.3;"></i>');
                }
                $itemDiv.append($toggler);

                // Folder/File Icon
                const iconClass = hasChildren ? 'fa-folder' : 'fa-file-alt';
                $itemDiv.append(`<i class="fas ${iconClass} tree-icon"></i>`);

                // Text
                $itemDiv.append($('<span>').addClass('tree-text').text(node.text));
                if (nonSelectable) { $itemDiv.append('<i class="fas fa-ban tree-block-icon" title="غير قابل للاختيار"></i>'); }

                // Selection Event
                $itemDiv.on('click', function() {
                    // Check if selection is allowed (e.g. parents not selectable)
                    if (opts.selectParents === false && (hasChildren || node.isPrimary === true)) {
                        toggleNode($toggler, $li.find('> .tree-children'));
                        return;
                    }

                    // Remove previous selection
                    $treeContainer.find('.tree-item.selected').removeClass('selected');
                    $(this).addClass('selected');

                    // Update inputs
                    if ($hidden.length) $hidden.val(node.id);
                    if ($btn.length) $btn.text(node.text);

                    // Callback
                    if (typeof opts.onSelected === "function") {
                        opts.onSelected(node);
                    }

                    // Close dropdown
                    try {
                        const dd = bootstrap.Dropdown.getInstance($btn[0]) || new bootstrap.Dropdown($btn[0]);
                        dd.hide();
                    } catch (e) {
                        if ($btn.dropdown) $btn.dropdown('hide');
                    }
                });

                $li.append($itemDiv);

                // Children
                if (hasChildren) {
                    const $childrenUl = $('<ul>').addClass('tree-children');
                    node.children.forEach(child => {
                        $childrenUl.append(renderNode(child));
                    });
                    $li.append($childrenUl);
                }

                return $li;
            }

            function toggleNode($toggler, $children) {
                if ($children.hasClass('show')) {
                    $children.slideUp(200, function() {
                        $(this).removeClass('show').removeAttr('style');
                    });
                    $toggler.removeClass('expanded').find('i').removeClass('fa-chevron-down').addClass('fa-chevron-left');
                } else {
                    $children.slideDown(200, function() {
                        $(this).addClass('show').removeAttr('style');
                    });
                    $toggler.addClass('expanded').find('i').removeClass('fa-chevron-left').addClass('fa-chevron-down');
                }
            }

            // Search Functionality
            if ($search.length) {
                let searchTimeout;
                $search.off('input.customTree').on('input.customTree', function() {
                    clearTimeout(searchTimeout);
                    const term = $(this).val().toLowerCase().trim();
                    
                    searchTimeout = setTimeout(() => {
                        if (!term) {
                            $treeContainer.find('li').show();
                            $treeContainer.find('.tree-children').removeClass('show').removeAttr('style');
                            $treeContainer.find('.tree-toggler').removeClass('expanded').find('i').removeClass('fa-chevron-down').addClass('fa-chevron-left');
                            // Collapse all except root? Or just leave as is.
                            // Let's just hide children of roots
                            $treeContainer.find('> ul > li > .tree-children').removeClass('show');
                            return;
                        }

                        let hasResults = false;
                        $treeContainer.find('.tree-item').each(function() {
                            const text = $(this).data('text').toLowerCase();
                            const $li = $(this).parent();
                            
                            if (text.includes(term)) {
                                $li.show();
                                // Show parents
                                $li.parents('li').show();
                                $li.parents('.tree-children').addClass('show').show();
                                // Expand parents togglers
                                $li.parents('li').find('> .tree-item > .tree-toggler').addClass('expanded').find('i').removeClass('fa-chevron-left').addClass('fa-chevron-down');
                                hasResults = true;
                            } else {
                                $li.hide();
                            }
                        });
                        
                        // Clean up: if a parent is hidden but has visible children, show it?
                        // The logic above `$li.parents('li').show()` handles showing parents of matched nodes.
                        // But we initially iterate all items. 
                        // If a node matches, we show it and its parents.
                        // If a node doesn't match, we hide it. But if it was shown by a child later, it will be visible.
                        // Wait, the order matters. 
                        // Better approach: Hide all, then show matches and their parents.
                        
                        $treeContainer.find('li').hide();
                        
                        $treeContainer.find('.tree-item').each(function() {
                            const text = $(this).data('text').toLowerCase();
                            if (text.includes(term)) {
                                const $li = $(this).parent();
                                $li.show();
                                $li.parents('li').show();
                                $li.parents('.tree-children').addClass('show').show();
                                $li.parents('li').find('> .tree-item > .tree-toggler').addClass('expanded').find('i').removeClass('fa-chevron-left').addClass('fa-chevron-down');
                            }
                        });

                    }, 250);
                });
                
                // Auto focus search
                if ($btn.length) {
                    $btn.off("shown.bs.dropdown.tree").on("shown.bs.dropdown.tree", function () {
                        setTimeout(() => { $search.trigger("focus"); }, 30);
                    });
                }
            }

        }).fail(function() {
            $treeContainer.html('<div class="text-danger p-3 text-center">فشل تحميل الحسابات</div>');
        });
    };
    
    window.loadAccountTreeOnce = function () {
        if (window.__accountTreeInitDone) return;
        window.__accountTreeInitDone = true;
        const setups = [];
        if ($('#filterFromAccountTree').length) setups.push({tree:'#filterFromAccountTree',btn:'#filterFromAccountBtn',hidden:'#filterFromAccountId',search:'#filterFromTreeSearch',selectParents:true});
        if ($('#filterToAccountTree').length) setups.push({tree:'#filterToAccountTree',btn:'#filterToAccountBtn',hidden:'#filterToAccountId',search:'#filterToTreeSearch',selectParents:true});
        if ($('#fromAccountTree').length) setups.push({tree:'#fromAccountTree',btn:'#fromAccountBtn',hidden:'#fromAccountId',search:'#fromTreeSearch',selectParents:false});
        if ($('#toAccountTree').length) setups.push({tree:'#toAccountTree',btn:'#toAccountBtn',hidden:'#toAccountId',search:'#toTreeSearch',selectParents:false});
        setups.forEach(cfg => {
            const onSelected = function(node){
                if (cfg.hidden === '#fromAccountId'){
                    if ($('#toAccountId').val() === node.id){
                        $('#toAccountId').val('');
                        $('#toAccountBtn').text('اختر الحساب');
                    }
                }
                if (cfg.hidden === '#toAccountId'){
                    if ($('#fromAccountId').val() === node.id){
                        $('#fromAccountId').val('');
                        $('#fromAccountBtn').text('اختر الحساب');
                    }
                }
            };
            window.initAccountTree({
                treeSelector: cfg.tree,
                dropdownBtnSelector: cfg.btn,
                hiddenInputSelector: cfg.hidden,
                searchInputSelector: cfg.search,
                selectParents: cfg.selectParents,
                endpoint: '/AccountTree/GetAccountTree',
                onSelected
            });
            $(cfg.btn).on('shown.bs.dropdown', function(){ setTimeout(function(){ $(cfg.search).trigger('focus'); }, 10); });
        });
    };
})();
