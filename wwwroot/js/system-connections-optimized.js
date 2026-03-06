// System Connections Page - Optimized JavaScript
// Load DataTables with server-side processing for better performance

document.addEventListener('DOMContentLoaded', function() {
    // Initialize DataTable with server-side processing
    const table = $('#systemConnectionsTable').DataTable({
        serverSide: true,
        processing: true,
        ajax: {
            url: '/SystemConnections/GetConnections',
            type: 'POST',
            data: function(d) {
                // Add any additional filter parameters here
                d.filterProviderName = $('#filter-provider-name').val();
                d.filterNetwork = $('#filter-network').val();
                d.filterStatus = $('#filter-status').val();
                d.filterType = $('#filter-type').val();
            }
        },
        columns: [
            { data: 'id', name: 'Id' },
            { data: 'queueNumber', name: 'QueueNumber' },
            { data: 'providerName', name: 'ProviderName' },
            { data: 'network', name: 'Network' },
            { data: 'status', name: 'Status' },
            { data: 'type', name: 'Type' },
            { data: 'balance', name: 'Balance' },
            { data: 'region', name: 'Region' },
            { data: 'createdAt', name: 'CreatedAt' },
            { 
                data: null,
                render: function(data, type, row) {
                    return `
                        <div class="btn-group btn-group-sm" role="group">
                            <a href="#" class="btn btn-outline-info btn-sm view-btn" data-id="${row.id}" title="عرض">
                                <i class="ti ti-eye"></i>
                            </a>
                            <a href="#" class="btn btn-outline-primary btn-sm edit-btn" data-id="${row.id}" title="تعديل">
                                <i class="ti ti-pencil"></i>
                            </a>
                            <a href="#" class="btn btn-outline-danger btn-sm delete-btn" data-id="${row.id}" title="حذف">
                                <i class="ti ti-trash"></i>
                            </a>
                        </div>
                    `;
                }
            }
        ],
        responsive: true,
        language: {
            "emptyTable": "لا توجد بيانات متاحة في الجدول",
            "info": "عرض _START_ إلى _END_ من أصل _TOTAL_ مدخل",
            "infoEmpty": "يعرض 0 إلى 0 من أصل 0 مدخل",
            "infoFiltered": "(مرشح من مجموع _MAX_ مدخل)",
            "infoPostFix": "",
            "thousands": ",",
            "lengthMenu": "عرض _MENU_ مدخل",
            "loadingRecords": "جارٍ التحميل...",
            "processing": "جارٍ المعالجة...",
            "search": "ابحث:",
            "zeroRecords": "لم يعثر على أية سجلات",
            "paginate": {
                "first": "الأول",
                "last": "الأخير",
                "next": "التالي",
                "previous": "السابق"
            },
            "aria": {
                "sortAscending": ": تفعيل لترتيب العمود تصاعدياً",
                "sortDescending": ": تفعيل لترتيب العمود تنازلياً"
            }
        }
    });

    // Toggle filter section
    function toggleFilters() {
        $('#filterSection').slideToggle();
        var icon = $('#toggleFilters').find('i');
        var text = $('#toggleFiltersText');
        if (icon.hasClass('ti-filter-off')) {
            icon.removeClass('ti-filter-off').addClass('ti-filter');
            text.text('إخفاء الفلترة');
        } else {
            icon.removeClass('ti-filter').addClass('ti-filter-off');
            text.text('إظهار الفلترة');
        }
    }

    // Reset filters
    function resetFilters() {
        $('#filterSection input, #filterSection select').val('');
        table.search('').columns().search('').draw();
    }

    // Search function
    function searchConnections() {
        table.draw();
    }

    // Export to Excel
    function exportToExcel() {
        // Implementation for Excel export
        Swal.fire({
            title: 'تصدير إلى Excel',
            text: 'جاري تصدير البيانات إلى ملف Excel...',
            icon: 'info',
            showConfirmButton: false,
            timer: 1500
        });
    }

    // Print function
    function printTable() {
        window.print();
    }

    // Select all checkboxes
    function selectAllRows() {
        $('.row-checkbox').prop('checked', this.checked);
    }

    // View button click
    function viewConnection() {
        var id = $(this).data('id');
        // In a real application, you would fetch the data from the server
        Swal.fire({
            title: 'عرض تفاصيل الربطية',
            text: 'عرض تفاصيل ربطية النظام رقم: ' + id,
            icon: 'info',
            confirmButtonText: 'موافق'
        });
    }

    // Edit button click
    function editConnection() {
        var id = $(this).data('id');
        // In a real application, you would fetch the data from the server
        Swal.fire({
            title: 'تعديل ربطية النظام',
            text: 'تعديل ربطية النظام رقم: ' + id,
            icon: 'info',
            confirmButtonText: 'موافق'
        });
    }

    // Delete button click
    function deleteConnection() {
        var id = $(this).data('id');
        Swal.fire({
            title: 'هل أنت متأكد؟',
            text: "لن تتمكن من التراجع عن هذا!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#3085d6',
            cancelButtonColor: '#d33',
            confirmButtonText: 'نعم، احذفه!',
            cancelButtonText: 'إلغاء'
        }).then((result) => {
            if (result.isConfirmed) {
                // In a real application, you would make an AJAX call to delete the item
                Swal.fire(
                    'تم الحذف!',
                    'تم حذف ربطية النظام بنجاح.',
                    'success'
                );
            }
        });
    }

    // Save add button
    function saveNewConnection() {
        // In a real application, you would make an AJAX call to save the data
        Swal.fire({
            title: 'تم الحفظ!',
            text: 'تم إضافة ربطية النظام بنجاح.',
            icon: 'success',
            confirmButtonText: 'موافق'
        });
        $('#addSystemConnectionModal').modal('hide');
    }

    // Save edit button
    function saveEditedConnection() {
        // In a real application, you would make an AJAX call to update the data
        Swal.fire({
            title: 'تم التحديث!',
            text: 'تم تحديث ربطية النظام بنجاح.',
            icon: 'success',
            confirmButtonText: 'موافق'
        });
        $('#editSystemConnectionModal').modal('hide');
    }

    // Event listeners
    $('#toggleFilters').on('click', toggleFilters);
    $('#resetFilters').on('click', resetFilters);
    $('#searchButton').on('click', searchConnections);
    $('#exportExcelButton').on('click', exportToExcel);
    $('#printButton').on('click', printTable);
    $('#selectAll').on('click', selectAllRows);
    $(document).on('click', '.view-btn', viewConnection);
    $(document).on('click', '.edit-btn', editConnection);
    $(document).on('click', '.delete-btn', deleteConnection);
    $('#saveAddBtn').on('click', saveNewConnection);
    $('#saveEditBtn').on('click', saveEditedConnection);

    // Lazy load Bootstrap Select and other components
    if (typeof $.fn.selectpicker !== 'undefined') {
        $('.selectpicker').selectpicker({
            liveSearch: true,
            style: 'btn-default',
            size: 5
        });
    }

    // Initialize datepickers with lazy loading
    if (typeof $.fn.datepicker !== 'undefined') {
        $('.datepicker-input').datepicker({
            format: 'yyyy-mm-dd',
            autoclose: true,
            language: 'ar'
        });
    }

    // Initialize flatpickr with lazy loading
    if (typeof flatpickr !== 'undefined') {
        flatpickr.localize(flatpickr.l10ns.ar);
        $('.flatpickr-input').flatpickr({
            locale: 'ar',
            dateFormat: 'Y-m-d'
        });
    }

    // Network box collapse functionality
    window.slminfo = function(id) {
        $(id).slideToggle();
    };

    // Refresh button
    $('#refreshBtn').on('click', function() {
        table.ajax.reload();
        Swal.fire({
            title: 'تم التحديث!',
            text: 'تم تحديث البيانات بنجاح.',
            icon: 'success',
            showConfirmButton: false,
            timer: 1000
        });
    });
});

// Performance optimization: Lazy loading for images and icons
document.addEventListener('DOMContentLoaded', function() {
    // Lazy load images if any
    if ('IntersectionObserver' in window) {
        const imageObserver = new IntersectionObserver((entries, observer) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const img = entry.target;
                    img.src = img.dataset.src;
                    img.classList.remove('lazy');
                    imageObserver.unobserve(img);
                }
            });
        });

        document.querySelectorAll('img[data-src]').forEach(img => {
            imageObserver.observe(img);
        });
    }
});