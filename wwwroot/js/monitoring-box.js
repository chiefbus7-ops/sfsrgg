// Monitoring Box behavior:
// - إشعار (Popover) على الأيقونة الرئيسية فقط
// - تبديل صندوق المراقبة يبقى على أيقونة الإرسال كما كان
document.addEventListener('DOMContentLoaded', function () {
  var homeBtn = document.querySelector('.floating-icons .icon-btn.home');
  var sendBtn = document.querySelector('.floating-icons .icon-btn.send');
  if (!homeBtn && !sendBtn) return;

  // ملاحظة: لم نعد نحتاج إلى تعويض شريط الأعلى هنا لأن التموضع ثابت بالنسبة للنافذة ويتم حسابه من موقع الأيقونة مباشرة.

  // تموضع بجانب الأيقونة المفعِّلة مباشرة مع انزلاق قصير
  var currentAnchorEl = null;
  function positionNextToIcon(anchorEl) {
    var wrapper = ensureMonitoringBox();
    // العرض يُدار عبر CSS لضمان الاتساق وعدم تضارب القيم
    var anchor = anchorEl || currentAnchorEl || sendBtn || homeBtn;
    if (!anchor) return wrapper;
    var btnRect = anchor.getBoundingClientRect();
    var boxRect = wrapper.getBoundingClientRect();
    var margin = 6; // قريب جداً من الأيقونة
    var vw = document.documentElement.clientWidth;
    var vh = document.documentElement.clientHeight;

    // الموضع الرأسي: وسط الزر تقريباً مع قيود للحواف
    var top = Math.round(btnRect.top + (btnRect.height - boxRect.height) / 2);
    top = Math.max(4, Math.min(top, vh - boxRect.height - 4));

    // الموضع الأفقي: يمين الأيقونة، وإذا لم توجد مساحة كافية ضع يسارها
    var spaceRight = vw - btnRect.right;
    var spaceLeft = btnRect.left;
    var left;
    if (spaceRight >= boxRect.width + margin) {
      left = btnRect.right + margin;
    } else if (spaceLeft >= boxRect.width + margin) {
      left = btnRect.left - boxRect.width - margin;
    } else {
      left = Math.max(4, Math.min(btnRect.right + margin, vw - boxRect.width - 4));
    }

    wrapper.style.top = top + 'px';
    wrapper.style.left = Math.round(left) + 'px';
    return wrapper;
  }

  function ensureMonitoringBox() {
    var wrapper = document.getElementById('monitoring-box-wrapper');
    if (!wrapper) {
      wrapper = document.createElement('div');
      wrapper.id = 'monitoring-box-wrapper';
      wrapper.className = 'monitoring-wrapper';
      wrapper.innerHTML = `
<div class="monitoring-box">
  <div class="monitoring-header">
    <i class="fa fa-chart-bar"></i>
    <span>روبوت شاشة المراقبة</span>
    <span class="live-badge">لايــف</span>
  </div>
  <table class="monitoring-table">
    <thead>
      <tr>
        <th>الخدمة</th>
        <th>الهاتف</th>
        <th>المبلغ</th>
        <th>الحالة</th>
        <th>المزود</th>
        <th>روبوت</th>
        <th>الوقت</th>
      </tr>
    </thead>
    <tbody>
      <tr>
        <td>تحويل رصيد</td>
        <td>777123456</td>
        <td>5000</td>
        <td>نشط</td>
        <td>سبأفون</td>
        <td>RBT-001</td>
        <td>10:45 ص</td>
      </tr>
    </tbody>
  </table>
</div>`;
      document.body.appendChild(wrapper);
    }
    return wrapper;
  }

  function toggleMonitoringBox(anchorEl) {
    currentAnchorEl = anchorEl || sendBtn || homeBtn || null;
    var wrapper = positionNextToIcon(currentAnchorEl);
    // بدّل حالة الظهور مع حركة انسيابية قصيرة من اليسار إلى اليمين
    wrapper.classList.toggle('is-visible');
  }

  // الإشعار على الأيقونة الرئيسية فقط
  if (homeBtn) {
    homeBtn.addEventListener('click', function (e) {
      e.preventDefault();
      showInfoBanner(homeBtn);
    });
  }

  // إبقاء تبديل صندوق المراقبة على أيقونة الإرسال كما كان
  if (sendBtn) {
    sendBtn.addEventListener('click', function (e) {
      e.preventDefault();
      toggleMonitoringBox(sendBtn);
    });
  }

  // إعادة التموضع عند تغيير الحجم والتمرير إذا كان مرئياً
  ['resize', 'scroll'].forEach(function(evt){
    window.addEventListener(evt, function(){
      var wrapper = document.getElementById('monitoring-box-wrapper');
      if (wrapper && wrapper.classList.contains('is-visible')) {
        positionNextToIcon(currentAnchorEl);
      }
    });
  });

  // Toast سفلي بمحاذاة الأيقونات العائمة أسفل
  function ensureBottomToastContainerAlignedToIcons() {
    var id = 'monitoring-toast-container-bottom';
    var container = document.getElementById(id);
    if (!container) {
      container = document.createElement('div');
      container.id = id;
      container.className = 'toast-container position-fixed p-3';
      container.style.bottom = '20px';
      container.style.zIndex = '1100';
      document.body.appendChild(container);
    }

    try {
      var dir = (document.documentElement.getAttribute('dir') || document.body.dir || 'ltr').toLowerCase();
      // محاذاة ملاصقة لحافة الشاشة حسب الاتجاه، لتفادي الفراغ الكبير
      if (dir === 'rtl') {
        container.style.left = '12px';
        container.style.right = '';
      } else {
        container.style.right = '12px';
        container.style.left = '';
      }
      // تأكد من عدم وجود تحويل مركزي
      container.style.transform = '';
    } catch (_) {}

    return container;
  }

  function showInfoBanner() {
    try {
      var container = ensureBottomToastContainerAlignedToIcons();
      // أزل أي Toastات قديمة بنفس الصنف لتفادي التكرار عند النقرات المتتالية
      Array.prototype.slice.call(container.querySelectorAll('.monitoring-info-toast')).forEach(function(el){
        try { el.remove(); } catch(_) {}
      });

      var toastEl = document.createElement('div');
      toastEl.className = 'toast monitoring-info-toast';
      toastEl.setAttribute('role', 'alert');
      toastEl.setAttribute('aria-live', 'polite');
      toastEl.setAttribute('aria-atomic', 'true');
      toastEl.innerHTML = (
        '<div class="toast-header">' +
          '<i class="fa fa-info-circle me-2"></i>' +
          '<strong class="me-auto">معلومة</strong>' +
          '<small>الآن</small>' +
          '<button type="button" class="btn-close ms-2 mb-1" data-bs-dismiss="toast" aria-label="Close"></button>' +
        '</div>' +
        '<div class="toast-body" dir="rtl" style="text-align: right; white-space: normal;">' +
          'عندما تكون هذه الأيقونة ظاهرة في النافذة، يعني ذلك أن التزامن للعمليات المعلقة وشاشة المراقبة لايــف يعملان فقط من هذه النافذة.' +
        '</div>'
      );
      container.appendChild(toastEl);

      if (window.bootstrap && bootstrap.Toast) {
        var toast = new bootstrap.Toast(toastEl, { autohide: true, delay: 8000 });
        toastEl.addEventListener('hidden.bs.toast', function(){
          try { toastEl.remove(); } catch(_) {}
        });
        toast.show();
      } else {
        // في حال عدم توفر bootstrap، استخدم تنبيه بسيط كبديل
        alert('عندما تكون هذه الأيقونة ظاهرة في النافذة، يعني ذلك أن التزامن للعمليات المعلقة وشاشة المراقبة لايــف يعملان فقط من هذه النافذة.');
      }
    } catch (err) {
      console.warn('Toast unavailable, falling back to alert:', err);
      alert('عندما تكون هذه الأيقونة ظاهرة في النافذة، يعني ذلك أن التزامن للعمليات المعلقة وشاشة المراقبة لايــف يعملان فقط من هذه النافذة.');
    }
  }
});