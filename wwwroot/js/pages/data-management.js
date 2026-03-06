// Data Management Page - Dynamic Data Loading
// File: wwwroot/js/pages/data-management.js

$(function () {
    // تفعيل جميع selectpicker مع البحث
    $('.selectpicker').selectpicker({
        liveSearch: true,
        style: 'btn-outline-primary btn-sm text-start'
    });

    // التقويم
    $('#filter-date-from, #filter-date-to').datepicker({
        format: 'dd/mm/yyyy',
        todayHighlight: true,
        autoclose: true,
        language: 'ar'
    });

    $('#filter-date-from-btn').on('click', function () {
        $('#filter-date-from').datepicker('show');
    });

    $('#filter-date-to-btn').on('click', function () {
        $('#filter-date-to').datepicker('show');
    });

    // ✅ تهيئة DataTable مع تحميل البيانات من السيرفر
    var table = $('#fixed-header-data').DataTable({
        ajax: {
            url: '/Data/GetDataItems',
            dataSrc: 'data',
            error: function(xhr, error, thrown) {
                console.error('خطأ في تحميل البيانات:', error);
                alert('فشل تحميل البيانات من قاعدة البيانات. تأكد من اتصال PostgreSQL.');
            }
        },
        columns: [
            { 
                data: null,
                render: function() {
                    return '<input type=\"checkbox\">';
                },
                orderable: false
            },
            { data: 'id' },
            { data: 'service' },
            { data: 'device' },
            { data: 'card' },
            { data: 'executionLink' },
            { data: 'phoneNumber' },
            { data: 'simOrDevice' },
            { 
                data: 'submissionDate',
                render: function(data) {
                    if (!data) return '';
                    return new Date(data).toLocaleDateString('ar-EG');
                }
            },
            { data: 'review' },
            { data: 'readiness' },
            { data: 'customer' },
            { data: 'processPrice' },
            { data: 'actualPrice' },
            { data: 'additionalAmount' },
            { data: 'cost' },
            { data: 'currency' },
            { data: 'customerNumber' },
            {
                data: 'id',
                render: function(data) {
                    return '<button class=\"btn btn-sm btn-primary view-btn\" data-id=\"' + data + '\">عرض</button>';
                },
                orderable: false
            }
        ],
        responsive: true,
        fixedHeader: true,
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
        pageLength: 50,
        order: [[1, 'desc']]
    });

    // ✅ تطبيق الفلاتر مع استدعاء API
    $('#applyFilters').on('click', function () {
        var filters = {
            service: $('#filter-service').val(),
            customer: $('#filter-client').val(),
            readiness: $('#filter-ready').val(),
            review: $('#filter-review').val(),
            phoneNumber: $('#filter-phone').val(),
            dateFrom: $('#filter-date-from').val(),
            dateTo: $('#filter-date-to').val(),
            limit: $('#filter-limit').val() || 100
        };

        // إعادة تحميل الجدول مع الفلاتر
        table.ajax.url('/Data/GetDataItems?' + $.param(filters)).load();
    });

    // إعادة تعيين
    $('#resetFilters').on('click', function () {
        $('#filtersForm')[0].reset();
        $('.selectpicker').selectpicker('refresh');
        table.ajax.url('/Data/GetDataItems').load();
    });

    // طباعة
    $('#printResults').on('click', function () {
        window.print();
    });

    // ✅ تصدير إلى Excel (يحتاج مكتبة إضافية)
    $('#exportExcel').on('click', function () {
        alert('سيتم إضافة تصدير Excel قريباً');
    });
    
    // تفعيل زر إظهار/إخفاء الفلاتر
    $('#toggleFilters').on('click', function() {
        const filterSection = $('#filterSection');
        const toggleText = $('#toggleFiltersText');
        
        if (filterSection.is(':visible')) {
            filterSection.hide();
            toggleText.text('إظهار الفلترة');
            $(this).html('<i class=\"ti ti-filter-off me-1\"></i>إظهار الفلترة');
        } else {
            filterSection.show();
            toggleText.text('إخفاء الفلترة');
            $(this).html('<i class=\"ti ti-filter-off me-1\"></i>إخفاء الفلترة');
        }
    });

    // معالج عرض التفاصيل
    $('#fixed-header-data').on('click', '.view-btn', function() {
        var id = $(this).data('id');
        
        $.ajax({
            url: '/Data/GetDataItem/' + id,
            method: 'GET',
            success: function(response) {
                if (response.success) {
                    // عرض التفاصيل في Modal أو صفحة أخرى
                    console.log('البيانات:', response.data);
                    alert('تم تحميل البيانات بنجاح. ID: ' + id);
                } else {
                    alert('فشل تحميل البيانات');
                }
            },
            error: function() {
                alert('حدث خطأ في تحميل البيانات');
            }
        });
    });
});
