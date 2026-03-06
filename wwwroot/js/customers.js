$(document).ready(function () {
    // Initialize DataTable with the same structure as feeding voucher
    if (typeof $ !== 'undefined' && typeof $.fn.DataTable !== 'undefined') {
        const dt = $("#myTable").DataTable({
          paging: true, lengthChange: false, searching: false, ordering: true, info: true, autoWidth: false, responsive: true,
          language: {
            emptyTable: "لا توجد بيانات",
            info: "إظهار _START_ إلى _END_ من أصل _TOTAL_ مدخل",
            infoEmpty: "إظهار 0 إلى 0 من أصل 0 مدخل",
            paginate: { first:"الأولى", last:"الأخيرة", next:"التالي", previous:"السابق" }
          }
        });
    }
    
    // ✅ إصلاح ظهور القوائم المنسدلة فوق الجدول
    $(document)
        .on('show.bs.dropdown', '.dropdown', function () {
            $(this).closest('td').css({ overflow: 'visible', position: 'relative' });
        })
        .on('hide.bs.dropdown', '.dropdown', function () {
            $(this).closest('td').css({ overflow: '', position: '' });
        });
        
    // Initialize tooltips for action toolbar
    $('[data-bs-toggle="tooltip"]').tooltip();
    
    // Handle select all functionality
    $('#selectAll').on('change', function() {
      $('.customer-checkbox').prop('checked', $(this).is(':checked'));
    });
    
    // Handle individual checkboxes
    $('tbody').on('change', '.customer-checkbox', function() {
      $('#selectAll').prop('checked', $('.customer-checkbox').length === $('.customer-checkbox:checked').length);
    });
    
    // Handle select all functionality for toolbar
    $('.selectall').on('click', function() {
        const isChecked = $(this).hasClass('fa-check-square');
        $('.customer-checkbox').prop('checked', !isChecked);
        $(this).toggleClass('fa-square-o fa-check-square');
    });
    
    // Update select all icon when individual checkboxes are changed
    $(document).on('change', '.customer-checkbox', function() {
        const allChecked = $('.customer-checkbox').length === $('.customer-checkbox:checked').length;
        $('.selectall').toggleClass('fa-square-o fa-check-square', allChecked);
    });
    
    // Handle print all functionality
    $('.printall').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل للطباعة', 'warning');
            return;
        }
        
        showNotification('جاري طباعة العملاء المحددين', 'info');
    });
    
    // Handle preview all functionality
    $('.previewall').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل للمشاهدة', 'warning');
            return;
        }
        
        // Show the view modal with selected customers
        $('#viewCustomerModal').modal('show');
    });
    
    // Handle activate functionality
    $('.activate').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل للتفعيل', 'warning');
            return;
        }
        
        unbanCustomers(selected);
    });
    
    // Handle deactivate functionality
    $('.unactivate').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل لإلغاء التفعيل', 'warning');
            return;
        }
        
        banCustomers(selected);
    });
    
    // Handle ban functionality
    $('.ban').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل للحظر', 'warning');
            return;
        }
        
        banCustomers(selected);
    });
    
    // Handle delete all functionality
    $('.fa-trash-alt').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل للحذف', 'warning');
            return;
        }
        
        if (confirm('هل أنت متأكد من حذف العملاء المحددين؟')) {
            showNotification('تم حذف العملاء المحددين', 'success');
        }
    });
    
    // Handle add functionality
    $('.btn-add').on('click', function() {
        $('#addDataModal').modal('show');
    });
    
    // Handle solfa functionality
    $('.fa-credit-card').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل لإضافة سلفة', 'warning');
            return;
        }
        
        showNotification('تمت إضافة السلفة للعملاء المحددين', 'success');
    });
    
    // Handle running by user functionality
    $('.runningbyuser').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل للربط بالتأمين', 'warning');
            return;
        }
        
        showNotification('تم ربط العملاء المحددين بالتأمين', 'success');
    });
    
    // Handle no running by user functionality
    $('.norunningbyuser').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل لإلغاء الربط بالتأمين', 'warning');
            return;
        }
        
        showNotification('تم إلغاء ربط العملاء المحددين بالتأمين', 'success');
    });
    
    // Handle unban functionality
    $('.unban').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل لإعادة التفعيل', 'warning');
            return;
        }
        
        showNotification('تم إعادة تفعيل العملاء المحددين', 'success');
    });
    
    // Handle set price functionality
    $('.fa-tag').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل لتحديد السعر', 'warning');
            return;
        }
        
        showNotification('تم تحديد السعر للعملاء المحددين', 'success');
    });
    
    // Handle add another sum functionality
    $('.addanothersum').on('click', function() {
        const selected = getSelectedIds();
        if (selected.length === 0) {
            showNotification('يرجى تحديد عميل واحد على الأقل لإضافة مبلغ', 'warning');
            return;
        }
        
        showNotification('تمت إضافة المبلغ للعملاء المحددين', 'success');
    });
    
    // Handle check Yem functionality
    $('.fa-stethoscope').on('click', function() {
        showNotification('جاري فحص حالة العملية', 'info');
    });
    
    // Handle back cards functionality
    $('.fa-rotate-left').on('click', function() {
        showNotification('جاري إرجاع الكروت إلى غير مستخدم', 'info');
    });
    
    // Font Awesome loading check with fallback
    function checkFontAwesome() {
        // Create a test element
        var testIcon = document.createElement('i');
        testIcon.className = 'fa-solid fa-check';
        testIcon.style.visibility = 'hidden';
        testIcon.style.position = 'absolute';
        document.body.appendChild(testIcon);
        
        // Check if the icon has proper styling
        var computedStyle = window.getComputedStyle(testIcon);
        var fontFamily = computedStyle.fontFamily;
        
        // If Font Awesome is not loaded properly, add a class to body for CSS fallback
        if (!fontFamily || fontFamily.indexOf('Font Awesome') === -1) {
            console.warn('Font Awesome may not be loaded properly. Adding fallback styles.');
            document.body.classList.add('no-fontawesome');
            
            // Add fallback CSS for icons
            addIconFallbackStyles();
        }
        
        // Clean up
        document.body.removeChild(testIcon);
    }
    
    // Add fallback styles for icons if Font Awesome fails to load
    function addIconFallbackStyles() {
        var style = document.createElement('style');
        style.type = 'text/css';
        style.innerHTML = `
            .no-fontawesome .actions-dtble i:before {
                content: "⚙";
                font-size: 16px;
            }
            .no-fontawesome .fa-check-square:before { content: "☑"; }
            .no-fontawesome .fa-link:before { content: "🔗"; }
            .no-fontawesome .fa-unlink:before { content: "✂"; }
            .no-fontawesome .fa-search:before { content: "🔍"; }
            .no-fontawesome .fa-toggle-on:before { content: "🔘"; }
            .no-fontawesome .fa-times-circle:before { content: "❌"; }
            .no-fontawesome .fa-credit-card:before { content: "💳"; }
            .no-fontawesome .fa-trash-alt:before { content: "🗑"; }
            .no-fontawesome .fa-toggle-off:before { content: "⚪"; }
            .no-fontawesome .fa-user-plus:before { content: "👤+"; }
            .no-fontawesome .fa-undo:before { content: "↩"; }
            .no-fontawesome .fa-tag:before { content: "🏷"; }
            .no-fontawesome .fa-cart-arrow-down:before { content: "🛒"; }
            .no-fontawesome .fa-print:before { content: "🖨"; }
            .no-fontawesome .fa-stethoscope:before { content: "⚕"; }
            .no-fontawesome .fa-rotate-left:before { content: "🔄"; }
        `;
        document.getElementsByTagName('head')[0].appendChild(style);
    }
    
    // Run the check after a delay to ensure all resources are loaded
    setTimeout(checkFontAwesome, 1000);
    
    // Refresh button functionality
    $('#refreshBtn').on('click', function() {
        location.reload();
    });
    
    // Handle filter toggle button
    $('#toggleFilters').on('click', function() {
      var filterSection = $('#filterSection');
      var icon = $(this).find('i');
      var textSpan = $('#toggleFiltersText');
      
      if (filterSection.is(':visible')) {
        // Hide the filter section
        filterSection.hide();
        icon.removeClass('ti-filter-off').addClass('ti-filter');
        textSpan.text('إظهار الفلترة');
      } else {
        // Show the filter section
        filterSection.show();
        icon.removeClass('ti-filter').addClass('ti-filter-off');
        textSpan.text('إخفاء الفلترة');
      }
    });
    
    // Handle search button
    $('.btn-search').on('click', function() {
        showNotification('جاري البحث...', 'info');
    });
    
    // Handle print button
    $('.btn-print').on('click', function() {
        showNotification('جاري الطباعة...', 'info');
    });
    
    // Handle export button
    $('.btn-export').on('click', function() {
        showNotification('جاري تصدير البيانات...', 'info');
    });
    
    // Handle select columns button
    $('.btn-secondary').on('click', function() {
        showNotification('جاري تحديد الحقول...', 'info');
    });
});

// Loading indicator functions - improved to show inside table
const showLoading = () => {
    const tableBody = document.querySelector('#myTable tbody');
    if (tableBody) {
        // Create loading row
        const loadingRow = document.createElement('tr');
        loadingRow.id = 'table-loading-row';
        loadingRow.innerHTML = `
            <td colspan="20" class="text-center py-5">
                <div class="loading-spinner">
                    <div class="spinner-border text-primary" role="status">
                        <span class="visually-hidden">جاري التحميل...</span>
                    </div>
                    <p class="mt-2">جاري تحميل البيانات...</p>
                </div>
            </td>
        `;
        tableBody.innerHTML = '';
        tableBody.appendChild(loadingRow);
    }
};

const hideLoading = () => {
    const loadingRow = document.getElementById('table-loading-row');
    if (loadingRow) {
        loadingRow.remove();
    }
};

// Error handling function
const handleError = (error, userMessage = 'حدث خطأ غير متوقع') => {
    console.error('Error:', error);
    
    // Display error message to user
    showNotification(userMessage, 'error');
    
    // Send error report to server in production
    if (window.location.hostname !== 'localhost' && window.location.hostname !== '127.0.0.1') {
        sendErrorReport(error);
    }
};

// Function to show notifications
const showNotification = (message, type = 'info') => {
    // Create notification container if it doesn't exist
    let container = document.getElementById('notificationContainer');
    if (!container) {
        container = document.createElement('div');
        container.id = 'notificationContainer';
        container.className = 'notification-container';
        document.body.appendChild(container);
    }
    
    // Create notification element
    const notification = document.createElement('div');
    notification.className = `notification ${type}`;
    notification.innerHTML = `
        <span>${message}</span>
        <button class="close-btn">&times;</button>
    `;
    
    // Add close button functionality
    const closeBtn = notification.querySelector('.close-btn');
    closeBtn.addEventListener('click', () => {
        notification.classList.remove('show');
        setTimeout(() => {
            if (notification.parentNode) {
                notification.parentNode.removeChild(notification);
            }
        }, 300);
    });
    
    // Add notification to container
    container.appendChild(notification);
    
    // Show notification with animation
    setTimeout(() => {
        notification.classList.add('show');
    }, 10);
    
    // Auto-hide notification after 5 seconds
    setTimeout(() => {
        notification.classList.remove('show');
        setTimeout(() => {
            if (notification.parentNode) {
                notification.parentNode.removeChild(notification);
            }
        }, 300);
    }, 5000);
};

// Function to send error report to server
const sendErrorReport = (error) => {
    // In a real application, you would send the error report to your server
    // This is a simplified example
    try {
        const errorData = {
            message: error.message || error,
            stack: error.stack || '',
            url: window.location.href,
            timestamp: new Date().toISOString(),
            userAgent: navigator.userAgent
        };
        
        // Log to console as a fallback
        console.log('Error report:', errorData);
        
        // In a real application, you would send this to your server:
        // fetch('/api/error-report', {
        //     method: 'POST',
        //     headers: {
        //         'Content-Type': 'application/json'
        //     },
        //     body: JSON.stringify(errorData)
        // });
    } catch (e) {
        console.error('Failed to send error report:', e);
    }
};

// Function to get selected customer IDs
function getSelectedIds() {
    const selected = [];
    $('.customer-checkbox:checked').each(function() {
        selected.push($(this).val());
    });
    return selected;
}

// Function to ban customers
function banCustomers(ids) {
    // In a real application, you would make an AJAX call to ban the customers
    showNotification('تم إلغاء تفعيل العملاء المحددين', 'success');
}

// Function to unban customers
function unbanCustomers(ids) {
    // In a real application, you would make an AJAX call to activate the customers
    showNotification('تم تفعيل العملاء المحددين', 'success');
}

// Additional functions for action toolbar
const table = {
    getselected: function() {
        // Get all selected customer checkboxes
        const selected = [];
        $('.customer-checkbox:checked').each(function() {
            selected.push($(this).val());
        });
        return selected.join(',');
    },
    
    deleteall: function() {
        const selected = this.getselected();
        if (!selected) {
            showNotification('يرجى تحديد عميل واحد على الأقل للحذف', 'warning');
            return;
        }
        
        if (confirm('هل أنت متأكد من حذف العملاء المحددين؟')) {
            // In a real application, you would make an AJAX call to delete the customers
            showNotification('تم حذف العملاء المحددين', 'success');
        }
    },
    
    add: function(id) {
        // Open add customer modal
        $('#addDataModal').modal('show');
    },
    
    ban: function(ids) {
        if (!ids) {
            showNotification('يرجى تحديد عميل واحد على الأقل', 'warning');
            return;
        }
        
        // In a real application, you would make an AJAX call to ban the customers
        showNotification('تم إلغاء تفعيل العملاء المحددين', 'success');
    },
    
    solfa: function(ids) {
        if (!ids) {
            showNotification('يرجى تحديد عميل واحد على الأقل', 'warning');
            return;
        }
        
        // In a real application, you would make an AJAX call to add loan
        showNotification('تمت إضافة القرض', 'success');
    },
    
    runningbyuser: function(ids) {
        if (!ids) {
            showNotification('يرجى تحديد عميل واحد على الأقل', 'warning');
            return;
        }
        
        // In a real application, you would make an AJAX call to link to insurance
        showNotification('تم ربط العملاء بالتأمين', 'success');
    },
    
    norunningbyuser: function(ids) {
        if (!ids) {
            showNotification('يرجى تحديد عميل واحد على الأقل', 'warning');
            return;
        }
        
        // In a real application, you would make an AJAX call to unlink from insurance
        showNotification('تم إلغاء ربط العملاء بالتأمين', 'success');
    },
    
    unban: function(ids) {
        if (!ids) {
            showNotification('يرجى تحديد عميل واحد على الأقل', 'warning');
            return;
        }
        
        // In a real application, you would make an AJAX call to activate the customers
        showNotification('تم تفعيل العملاء المحددين', 'success');
    },
    
    setprice: function(ids) {
        if (!ids) {
            showNotification('يرجى تحديد عميل واحد على الأقل', 'warning');
            return;
        }
        
        // In a real application, you would make an AJAX call to set price
        showNotification('تم تحديد السعر للعملاء المحددين', 'success');
    },
    
    setanothersum: function(ids) {
        if (!ids) {
            showNotification('يرجى تحديد عميل واحد على الأقل', 'warning');
            return;
        }
        
        // In a real application, you would make an AJAX call to add another sum
        showNotification('تمت إضافة المبلغ للعملاء المحددين', 'success');
    }
};

// Function for checking Yem
function checkYem() {
    showNotification('جاري فحص حالة العملية', 'info');
}

// Function for returning cards
function backcardsb() {
    var ids = table.getselected();
    var s = "4";
    $("#sound").load("backcardsb?s="+s+"&id="+ids);
}