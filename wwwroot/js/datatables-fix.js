/**
 * DataTables Fix for Responsive Issues
 * This file contains fixes for common DataTables responsive issues
 */

$(document).ready(function() {
    // Fix for DataTables responsive issues
    if (typeof $.fn.DataTable !== 'undefined') {
        
        // Global DataTables defaults for RTL support
        $.extend(true, $.fn.dataTable.defaults, {
            language: {
                emptyTable: "لا توجد بيانات متاحة في الجدول",
                info: "إظهار _START_ إلى _END_ من أصل _TOTAL_ مدخل",
                infoEmpty: "يعرض 0 إلى 0 من أصل 0 مدخل",
                infoFiltered: "(منتقاة من مجموع _MAX_ مُدخل)",
                thousands: ",",
                lengthMenu: "أظهر _MENU_ مدخلات",
                loadingRecords: "جارٍ التحميل...",
                processing: "جارٍ المعالجة...",
                search: "ابحث:",
                zeroRecords: "لم يعثر على أية سجلات",
                paginate: {
                    first: "الأول",
                    last: "الأخير",
                    next: "التالي",
                    previous: "السابق"
                },
                aria: {
                    sortAscending: ": تفعيل لترتيب العمود تصاعدياً",
                    sortDescending: ": تفعيل لترتيب العمود تنازلياً"
                }
            },
            // إيقاف إضافة Responsive لإخفاء الأعمدة؛ نريد بقاءها مرئية
            responsive: false,
            // تمكين حساب عرض الأعمدة تلقائياً
            autoWidth: true,
            columnDefs: [
                {
                    targets: '_all',
                    className: 'text-center'
                }
            ]
        });

        // Fix for responsive tables in RTL layouts
        $('.table-responsive').each(function() {
            var $table = $(this).find('table');
            if ($table.hasClass('dataTable')) {
                $table.css('direction', 'rtl');
            }
        });

        // Fix for DataTables buttons in RTL
        $(document).on('init.dt', function(e, settings) {
            var api = new $.fn.dataTable.Api(settings);
            var $wrapper = $(api.table().container());
            
            // Add RTL class to wrapper
            $wrapper.addClass('rtl-datatable');
            
            // Fix button positioning
            $wrapper.find('.dt-buttons').addClass('text-end');
        });

        // Fix for column visibility toggle
        $(document).on('column-visibility.dt', function(e, settings, column, state) {
            setTimeout(function() {
                var api = new $.fn.dataTable.Api(settings);
                try {
                    api.columns.adjust();
                    if (api.responsive && typeof api.responsive.recalc === 'function') {
                        api.responsive.recalc();
                    }
                } catch (err) {}
            }, 100);
        });

        // Fix for search input RTL
        $(document).on('draw.dt', function() {
            $('.dataTables_filter input').attr('dir', 'rtl').attr('placeholder', 'بحث...');
            $('.dataTables_length select').attr('dir', 'rtl');
        });
    }

    // Fix for responsive collapse/expand buttons
    $(document).on('click', 'td.dtr-control', function() {
        setTimeout(function() {
            $('.dtr-details').css('direction', 'rtl');
        }, 50);
    });
});

// Additional fixes for specific responsive issues
function fixDataTableResponsive() {
    if (typeof $.fn.DataTable !== 'undefined') {
        $('.dataTable').each(function() {
            var table = $(this).DataTable();
            try {
                table.columns.adjust();
                if (table.responsive && typeof table.responsive.recalc === 'function') {
                    table.responsive.recalc();
                }
            } catch (err) {}
        });
    }
}

// Call fix function on window resize
$(window).on('resize', function() {
    setTimeout(fixDataTableResponsive, 250);
});
