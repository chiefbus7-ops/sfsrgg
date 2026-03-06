// Chat App floating panel behavior: يظهر ويُموضع بجانب أيقونة الدردشة بنفس أسلوب روبوت المراقبة
document.addEventListener('DOMContentLoaded', function () {
  var chatBtn = document.querySelector('.floating-icons .icon-btn.chat');
  if (!chatBtn) return;

  var currentAnchorEl = chatBtn;
  var chatUI = { wrapper: null, list: null, input: null, sendBtn: null };
  var activeClientId = null;
  var hubConnection = null;

  function ensureChatApp() {
    var wrapper = document.getElementById('chat-app-wrapper');
    if (!wrapper) {
      wrapper = document.createElement('div');
      wrapper.id = 'chat-app-wrapper';
      wrapper.className = 'chatapp-wrapper';
      wrapper.setAttribute('dir', (document.documentElement.getAttribute('dir') || document.body.dir || 'rtl'));

      // المحتوى الداخلي وفق النموذج المرسل مع تحسينات طفيفة ليتماشى مع الحاوية العائمة
      wrapper.innerHTML = `
<div class="chatapp-box">
  <div class="header-left-style">
    <div class="selector-title">
      <i class="fa fa-comments"></i>
      <span>شات آب</span>
      <span class="live">لايــف</span>
    </div>
  </div>

  <div class="chat-wrapper">
    <!-- القائمة اليمنى -->
    <div class="sidebarchat">
      <div class="header">
        <img src="https://via.placeholder.com/40" style="border-radius:50%; float:right;">
        <strong style="color:#06c;">المدير</strong>
      </div>
      <div style="background:#e2e2df;text-align:center;padding:5px;">
        <input placeholder="البحث برقم الحساب، الاسم، الاسم التجاري">
      </div>
      <div class="div-clients"></div>
    </div>

    <!-- منطقة الرسائل -->
    <div class="contmsg">
      <div class="mheader">
        <div>
          <img src="https://via.placeholder.com/50" style="width:50px;height:50px;border-radius:50%;margin-left:8px;">
          <span style="font-weight:bold;">عبدالمجيد طايف محمد سفيان / بقاله</span>
        </div>
        <button class="btn-toggle-op" style="background:#4CAF50;"><i class="fa fa-plus"></i> عملية جديدة</button>
      </div>
      <div class="op-form" style="display:none; padding:8px; background:#f5f5f5; border:1px solid #ddd; margin:8px; border-radius:8px;">
        <div style="display:flex; gap:8px; flex-wrap:wrap;">
          <input class="op-service" placeholder="الخدمة" style="flex:1; min-width:160px;">
          <input class="op-phone" placeholder="رقم الهاتف" style="flex:1; min-width:150px;">
          <input class="op-amount" type="number" placeholder="المبلغ" style="width:120px;">
          <input class="op-provider" placeholder="المزوّد" style="flex:1; min-width:120px;">
          <select class="op-status" style="width:140px;">
            <option value="pending">قيد التنفيذ</option>
            <option value="success">تم بنجاح</option>
            <option value="failed">فشل</option>
          </select>
        </div>
        <div style="margin-top:8px; display:flex; gap:8px;">
          <button class="btn-send-op" style="background:#2196F3;color:white;padding:6px 12px;border-radius:6px;">
            <i class="fa fa-paper-plane"></i> إرسال عملية
          </button>
          <small style="color:#777; align-self:center;">يسجل العملية في قاعدة البيانات ويذيعها عبر SignalR</small>
        </div>
      </div>

      <div class="listmsgs">
        <div class="bmsg">
          <div class="dt">2024-11-15 00:48</div>
          هل النظام شغال أم مازال قيد التحديث؟
        </div>
      </div>

      <div class="boxmsg">
        <i class="fa fa-image falt"></i>
        <textarea class="msginput" placeholder="اكتب الرسالة"></textarea>
        <button class="btnsnd"><i class="fa fa-paper-plane"></i> إرسال</button>
      </div>
    </div>
  </div>
</div>`;

      document.body.appendChild(wrapper);

      // التعرّف على عناصر الواجهة للرسائل والإدخال والإرسال
      chatUI.wrapper = wrapper;
      chatUI.list = wrapper.querySelector('.listmsgs');
      chatUI.input = wrapper.querySelector('.msginput');
      chatUI.sendBtn = wrapper.querySelector('.boxmsg .btnsnd');

      // ربط أحداث الإرسال: زر "إرسال" و Enter مع دعم Shift+Enter كسطر جديد
      if (chatUI.sendBtn) {
        chatUI.sendBtn.addEventListener('click', function(e){
          e.preventDefault();
          sendCurrentMessage();
        });
      }
      // زر إظهار/إخفاء نموذج العملية
      var toggleOpBtn = wrapper.querySelector('.btn-toggle-op');
      var opForm = wrapper.querySelector('.op-form');
      if (toggleOpBtn && opForm) {
        toggleOpBtn.addEventListener('click', function(e){
          e.preventDefault();
          opForm.style.display = (opForm.style.display === 'none' ? 'block' : 'none');
        });
      }
      // زر إرسال العملية
      var sendOpBtn = wrapper.querySelector('.btn-send-op');
      if (sendOpBtn) {
        sendOpBtn.addEventListener('click', function(e){
          e.preventDefault();
          sendOperation();
        });
      }
      if (chatUI.input) {
        chatUI.input.addEventListener('keydown', function(e){
          if (e.key === 'Enter' && !e.shiftKey) {
            e.preventDefault();
            sendCurrentMessage();
          }
        });
      }
    }
    return wrapper;
  }

  // تموضع بجانب الأيقونة المفعِّلة مباشرة مع انزلاق قصير، نفس منطق صندوق المراقبة
  function positionNextToIcon(anchorEl) {
    var wrapper = ensureChatApp();
    var anchor = anchorEl || currentAnchorEl || chatBtn;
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

  function toggleChatApp(anchorEl) {
    currentAnchorEl = anchorEl || chatBtn || null;
    var wrapper = positionNextToIcon(currentAnchorEl);
    wrapper.classList.toggle('is-visible');

    // تركيز المؤشر على خانة الإدخال عند الفتح
    try { chatUI.input && chatUI.input.focus(); } catch(_) {}

    // عند الفتح، حمّل العملاء وابدأ اتصال SignalR
    if (wrapper.classList.contains('is-visible')) {
      loadClients();
      ensureSignalRConnection();
    }
  }

  // ربط التبديل بزر الدردشة
  chatBtn.addEventListener('click', function (e) {
    e.preventDefault();
    toggleChatApp(chatBtn);
  });

  // إعادة التموضع عند تغيير الحجم والتمرير إذا كان مرئياً
  ['resize', 'scroll'].forEach(function(evt){
    window.addEventListener(evt, function(){
      var wrapper = document.getElementById('chat-app-wrapper');
      if (wrapper && wrapper.classList.contains('is-visible')) {
        positionNextToIcon(currentAnchorEl);
      }
    });
  });

  // ======== تكامل API: تحميل العملاء والمحادثات ========
  async function loadClients(){
    try {
      var res = await fetch('/api/clients', { credentials: 'same-origin' });
      if (!res.ok) throw new Error('فشل جلب العملاء');
      var clients = await res.json();
      var container = chatUI.wrapper.querySelector('.div-clients');
      if (!container) return;

      container.innerHTML = '';
      clients.forEach(function(c){
        var el = document.createElement('div');
        el.className = 'block-cid';
        el.setAttribute('data-client-id', c.id);
        el.innerHTML = '<label>'+escapeHtml(c.name || c.email || ('مستخدم #' + c.id))+'</label><br>'+
                       '<small style="color:#777;">&nbsp;</small>';
        el.addEventListener('click', function(){
          activeClientId = c.id;
          loadConversation(activeClientId);
        });
        container.appendChild(el);
      });

      // اختيار أول عميل افتراضيًا
      if (clients.length > 0 && activeClientId == null) {
        activeClientId = clients[0].id;
        loadConversation(activeClientId);
      }
    } catch(err){
      console.warn('خطأ تحميل العملاء:', err);
    }
  }

  async function loadConversation(clientId){
    if (!clientId) return;
    try {
      var res = await fetch('/api/messages/' + encodeURIComponent(clientId), { credentials: 'same-origin' });
      if (!res.ok) throw new Error('فشل جلب الرسائل');
      var msgs = await res.json();
      renderConversationFromServer(msgs, clientId);
    } catch(err){
      console.warn('خطأ تحميل المحادثة:', err);
    }
  }

  function renderConversationFromServer(messages, clientId){
    if (!chatUI.list) return;
    chatUI.list.innerHTML = '';
    (messages || []).forEach(function(m){
      var timeStr = formatTime(new Date(m.created_at || m.createdAt || Date.now()));
      appendMessageBubble(m.message || '', timeStr);
    });
    try { chatUI.list.scrollTop = chatUI.list.scrollHeight; } catch(_) {}
  }

  // ======== SignalR: اتصال واستقبال الرسائل الحية ========
  async function ensureSignalRConnection(){
    try {
      if (hubConnection && hubConnection.state === 'Connected') return;
      if (typeof signalR === 'undefined') return; // المكتبة غير محمّلة

      hubConnection = new signalR.HubConnectionBuilder()
        .withUrl('/chatHub')
        .withAutomaticReconnect()
        .build();

      hubConnection.on('ReceiveMessage', function(payload){
        if (!payload) return;
        var cid = activeClientId;
        if (!cid) return;
        var involvesActive = (payload.senderId === cid) || (payload.receiverId === cid);
        if (!involvesActive) return;
        var timeStr = formatTime(new Date(payload.createdAt || Date.now()));
        appendMessageBubble(payload.message || '', timeStr);
      });

      await hubConnection.start();

      // اتصال هَب المراقبة لاستقبال التحديثات الحية للعمليات
      if (!chatUI.monitorConnection || chatUI.monitorConnection.state !== 'Connected'){
        chatUI.monitorConnection = new signalR.HubConnectionBuilder()
          .withUrl('/monitoringHub')
          .withAutomaticReconnect()
          .build();

        chatUI.monitorConnection.on('LiveOperationsUpdated', function(ops){
          try {
            (ops || []).forEach(function(o){
              var timeStr = formatTime(new Date(o.time || Date.now()));
              var desc = '[عملية] ' + (o.service_name || '') + ' - ' + (o.phone || '') + ' - ' + (o.amount || 0) + ' (' + (o.status || '') + ')';
              appendMessageBubble(desc, timeStr);
            });
          } catch(_) {}
        });
        await chatUI.monitorConnection.start();
      }
    } catch(err){
      console.warn('تعذر بدء اتصال SignalR:', err);
    }
  }

  // إضافة الرسالة إلى القائمة والتمرير للأسفل
  function appendMessage(text, time){
    if (!chatUI.list) return;
    var msgEl = document.createElement('div');
    msgEl.className = 'bmsg';
    msgEl.innerHTML = '<div class="dt">' + (time || formatTime(new Date())) + '</div>' + escapeHtml(text);
    chatUI.list.appendChild(msgEl);
    // تمرير إلى آخر الرسائل
    try { chatUI.list.scrollTop = chatUI.list.scrollHeight; } catch(_) {}
  }

  function formatTime(date){
    try {
      return date.toLocaleString('ar-EG', { hour: '2-digit', minute: '2-digit' });
    } catch (_) {
      return date.toLocaleTimeString([], { hour: '2-digit', minute: '2-digit' });
    }
  }

  function escapeHtml(str){
    return String(str).replace(/[&<>"]+/g, function(s){
      return ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;'}[s]);
    });
  }

  // منطق الإرسال: تحقق من النص، عطّل الزر مؤقتاً، أضف الرسالة، امسح الإدخال
  function sendCurrentMessage(){
    if (!chatUI.input) return;
    var text = (chatUI.input.value || '').trim();
    if (!text) return;

    try { chatUI.sendBtn && (chatUI.sendBtn.disabled = true); } catch(_) {}
    var when = new Date();
    chatUI.input.value = '';

    if (hubConnection && hubConnection.state === 'Connected' && activeClientId) {
      hubConnection.invoke('SendMessage', activeClientId, text)
        .catch(function(err){
          console.warn('فشل إرسال عبر SignalR، استخدام API:', err);
          return sendViaApiFallback(text, when);
        })
        .finally(function(){
          try { chatUI.sendBtn && (chatUI.sendBtn.disabled = false); } catch(_) {}
        });
    } else {
      sendViaApiFallback(text, when).finally(function(){
        try { chatUI.sendBtn && (chatUI.sendBtn.disabled = false); } catch(_) {}
      });
    }
  }

  async function sendViaApiFallback(text, when){
    try {
      if (!activeClientId) throw new Error('لا يوجد عميل محدد');
      var res = await fetch('/api/messages', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'same-origin',
        body: JSON.stringify({ receiverId: activeClientId, message: text })
      });
      if (!res.ok) throw new Error('فشل إرسال الرسالة');
      var payload = await res.json();
      var timeStr = formatTime(new Date(payload.createdAt || when));
      appendMessageBubble(payload.message || text, timeStr);
    } catch(err){
      console.error('تعذر إرسال الرسالة:', err);
    }
  }

  function appendMessageBubble(text, timeStr){
    appendMessage(text, timeStr);
  }
  // إرسال عملية جديدة من النموذج داخل الأيقونة العائمة
  async function sendOperation(){
    try {
      var wrapper = ensureChatApp();
      var service = (wrapper.querySelector('.op-service')?.value || '').trim();
      var phone = (wrapper.querySelector('.op-phone')?.value || '').trim();
      var amountStr = (wrapper.querySelector('.op-amount')?.value || '').trim();
      var provider = (wrapper.querySelector('.op-provider')?.value || '').trim();
      var statusVal = (wrapper.querySelector('.op-status')?.value || 'pending');

      var amount = parseFloat(amountStr);
      if (!isFinite(amount)) amount = 0;
      if (!service) service = 'إرسال من الشات';

      var payload = {
        serviceName: service,
        phone: phone || null,
        amount: amount,
        status: statusVal,
        provider: provider || null,
        robotCode: 'chat-widget'
      };

      var res = await fetch('/api/live-ops', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        credentials: 'same-origin',
        body: JSON.stringify(payload)
      });
      if (!res.ok) throw new Error('فشل إرسال العملية');
      var op = await res.json();

      var timeStr = formatTime(new Date(op.time || Date.now()));
      var desc = '✅ تم تسجيل العملية: ' + (op.service_name || service) + ' - ' + (op.phone || phone) + ' - ' + (op.amount || amount) + ' (' + (op.status || statusVal) + ')';
      appendMessageBubble(desc, timeStr);

      // تصفية الحقول بعد الإرسال
      try {
        wrapper.querySelector('.op-service').value = '';
        wrapper.querySelector('.op-phone').value = '';
        wrapper.querySelector('.op-amount').value = '';
        wrapper.querySelector('.op-provider').value = '';
        wrapper.querySelector('.op-status').value = 'pending';
      } catch(_) {}
    } catch(err){
      console.error('تعذر إرسال العملية:', err);
      appendMessageBubble('❌ تعذر إرسال العملية: ' + (err && err.message ? err.message : 'خطأ غير معروف'), formatTime(new Date()));
    }
  }
});