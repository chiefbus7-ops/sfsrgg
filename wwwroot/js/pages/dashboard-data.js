$(function(){
  var table = $('#fixed-header-data').DataTable({
    autoWidth: true,
    responsive: false,
    scrollX: false,
    fixedHeader: { header: true, footer: false },
    scrollY: false,
    dom: 'tp',
    info: false,
    lengthChange: false,
    searching: false,
    initComplete: function(){ $('#fixed-header-data').css('visibility','visible'); },
    columnDefs: [],
    ajax: {
      url: '/api/v1/dashboard-metrics/data-items',
      dataSrc: 'data'
    },
    columns: [
      { data: null, render: function(){ return '<input type="checkbox">'; }, orderable: false },
      { data: 'id', render: $.fn.dataTable.render.text() },
      { data: 'service', render: $.fn.dataTable.render.text() },
      { data: 'device', render: $.fn.dataTable.render.text() },
      { data: 'card', render: $.fn.dataTable.render.text() },
      { data: 'executionLink', render: $.fn.dataTable.render.text() },
      { data: 'phoneNumber', render: $.fn.dataTable.render.text() },
      { data: 'simOrDevice', render: $.fn.dataTable.render.text() },
      { data: 'submissionDate', render: function(d){ return d ? new Date(d).toLocaleDateString('ar-EG') : ''; } },
      { data: 'review', render: $.fn.dataTable.render.text() },
      { data: 'readiness', render: $.fn.dataTable.render.text() },
      { data: 'customer', render: $.fn.dataTable.render.text() },
      { data: 'processPrice', render: $.fn.dataTable.render.text() },
      { data: 'actualPrice', render: $.fn.dataTable.render.text() },
      { data: 'additionalAmount', render: $.fn.dataTable.render.text() },
      { data: 'cost', render: $.fn.dataTable.render.text() },
      { data: 'currency', render: $.fn.dataTable.render.text() },
      { data: 'customerNumber', render: $.fn.dataTable.render.text() },
      { data: 'id', render: function(id){ return '<button class="btn btn-sm btn-primary view-btn" data-id="'+id+'">عرض</button>'; }, orderable: false }
    ],
    order: [[1, 'desc']],
    pageLength: 50
  });

  function showLoader(){ try{ RadioSpinner.show(); }catch(e){} }
  function hideLoader(){ try{ RadioSpinner.hide(); }catch(e){} }
  table.on('preXhr.dt', function(){ showLoader(); });
  table.on('xhr.dt', function(){ hideLoader(); });

  function collectFilterParams(){
    var params = {
      service: $('#filter-service').val(),
      deviceType: $('#deviceType').val(),
      employee: $('#filter-employee').val(),
      agent: $('#filter-agent').val(),
      phoneNumber: $('#filter-phone').val(),
      card: $('#filter-card').val(),
      operation: $('#filter-operation').val(),
      clientId: $('#filter-clientid').val(),
      amount: $('#filter-amount').val(),
      ref: $('#filter-ref').val(),
      readiness: $('#filter-ready').val(),
      review: $('#filter-review').val(),
      dateFrom: $('#filter-date-from').val(),
      dateTo: $('#filter-date-to').val(),
      year: $('#filter-year').val(),
      limit: $('#filter-limit').val() || 100
    };
    return params;
  }

  function applyDataFilters(){
    var params = collectFilterParams();
    showLoader();
    table.ajax.url('/api/v1/dashboard-metrics/data-items?' + $.param(params)).load();
  }
  window.applyDataFilters = applyDataFilters;
  $('#applyFilters').on('click', function(){ applyDataFilters(); });

  function getAntiForgeryToken(){ return $('input[name="__RequestVerificationToken"]').val(); }

  $(document).on('click', 'button[title="اضافة"]', function(){
    var payload = {
      service: $('#filter-service').val() || 'خدمة',
      device: 'جهاز',
      card: 'بطاقة',
      executionLink: 'تنفيذ',
      phoneNumber: $('#filter-phone').val() || '',
      simOrDevice: 'شريحة',
      submissionDate: new Date().toISOString(),
      review: $('#filter-review').val() || 'تمت المراجعة',
      readiness: $('#filter-ready').val() || 'جاهز',
      customer: $('#filter-client').val() || 'عميل',
      processPrice: 0,
      actualPrice: 0,
      additionalAmount: 0,
      cost: 0,
      currency: 'ريال يمني',
      customerNumber: '',
      name: 'بيان جديد',
      description: '—',
      category: 'عام',
      status: 1,
      notes: ''
    };
    showLoader();
    fetch('/api/v1/dashboard-metrics/data-items', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': getAntiForgeryToken() },
      body: JSON.stringify(payload)
    }).then(function(r){ return r.json(); })
      .then(function(){ table.ajax.reload(null, false); })
      .catch(function(){})
      .finally(function(){ hideLoader(); });
  });

  $(document).on('click', 'button[title="حذف"]', function(){
    var ids = [];
    $('#fixed-header-data tbody input[type="checkbox"]:checked').each(function(){
      var row = $(this).closest('tr');
      var id = row.find('td:nth-child(2)').text().trim();
      if (id) ids.push(id);
    });
    if (ids.length === 0) return;
    if (!confirm('هل أنت متأكد من حذف العناصر المحددة؟')) return;
    showLoader();
    Promise.all(ids.map(function(id){
      return fetch('/api/v1/dashboard-metrics/data-items/' + id, { method: 'DELETE', headers: { 'RequestVerificationToken': getAntiForgeryToken() } });
    }))
    .then(function(){ table.ajax.reload(null, false); })
    .catch(function(){ table.ajax.reload(null, false); })
    .finally(function(){ hideLoader(); });
  });

  if (typeof signalR !== 'undefined'){
    try {
      var notif = new signalR.HubConnectionBuilder().withUrl('/notificationHub').withAutomaticReconnect().build();
      notif.on('DataItemsUpdated', function(){ table.ajax.reload(null, false); });
      notif.start();
    } catch(e) {}
  }
});

$(function(){
  $('.selectpicker').selectpicker({ liveSearch: true, style: 'btn-outline-primary btn-sm text-start' });
  $('#filter-date-from, #filter-date-to').datepicker({ format: 'dd/mm/yyyy', todayHighlight: true, autoclose: true, language: 'ar' });
  $('#filter-date-from-btn').on('click', function(){ $('#filter-date-from').datepicker('show'); });
  $('#filter-date-to-btn').on('click', function(){ $('#filter-date-to').datepicker('show'); });
  $('#resetFilters').on('click', function(){ $('#filtersForm')[0].reset(); $('.selectpicker').selectpicker('refresh'); if (window.applyDataFilters) { window.applyDataFilters(); } });
  $('#printResults').on('click', function(){ window.print(); });
  $('#exportExcel').on('click', function(){ alert('سيتم إضافة التصدير لاحقًا'); });
  $('#toggleFilters').on('click', function(){ const filterSection = $('#filterSection'); const toggleText = $('#toggleFiltersText'); if (filterSection.is(':visible')) { filterSection.hide(); toggleText.text('إظهار الفلترة'); $(this).html('<i class="ti ti-filter-off me-1"></i>إظهار الفلترة'); } else { filterSection.show(); toggleText.text('إخفاء الفلترة'); $(this).html('<i class="ti ti-filter-off me-1"></i>إخفاء الفلترة'); } });
});