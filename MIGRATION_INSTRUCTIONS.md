# تعليمات تطبيق Migration لجدول تراخيص الغياب

## المشكلة
```
PostgresException: 42P01: relation "leave_requests" does not exist
```

هذا يعني أن جدول `leave_requests` غير موجود في قاعدة البيانات.

## الحل

### الطريقة 1: استخدام Entity Framework CLI (الأفضل)

1. **أوقف تشغيل التطبيق** (Inspinia.exe)

2. **افتح Terminal/PowerShell** في مجلد المشروع

3. **نفذ الأمر التالي:**
```bash
dotnet ef database update --project Inspinia.csproj
```

4. **أعد تشغيل التطبيق**

---

### الطريقة 2: استخدام ملف SQL مباشرة

إذا لم تنجح الطريقة الأولى، استخدم أحد الملفات التالية:

#### أ) استخدام PowerShell Script:
```powershell
.\apply_migration.ps1
```

#### ب) استخدام Batch File:
```cmd
apply_migration.bat
```

#### ج) استخدام psql مباشرة:
```bash
psql -h localhost -p 5432 -U postgres -d glory77_dev -f apply_leave_requests_migration.sql
```

---

## التحقق من نجاح العملية

بعد تطبيق Migration، تحقق من وجود الجدول:

```sql
SELECT table_name 
FROM information_schema.tables 
WHERE table_name = 'leave_requests';
```

يجب أن يظهر الجدول في النتائج.

---

## الجداول التي سيتم إنشاؤها

1. **leave_requests** - جدول تراخيص الغياب
2. **attendance_records** - سجلات الحضور والانصراف
3. **employee_shift_schedules** - جداول مناوبات الموظفين

---

## ملاحظات مهمة

- تأكد من إيقاف التطبيق قبل تطبيق Migration
- تأكد من صحة معلومات الاتصال بقاعدة البيانات في `appsettings.json`
- الـ Migration الحالي: `20260301001452_AddLeaveRequestsTable`
- إذا واجهت مشاكل، تحقق من:
  - اسم قاعدة البيانات: `glory77_dev`
  - المنفذ: `5432`
  - اسم المستخدم: `postgres`
  - كلمة المرور: `postgres`

---

## استكشاف الأخطاء

### خطأ: "psql not found"
- تأكد من تثبيت PostgreSQL
- أضف مسار PostgreSQL إلى PATH
- أو عدّل المسار في ملفات الـ scripts

### خطأ: "password authentication failed"
- تحقق من كلمة مرور PostgreSQL
- عدّل كلمة المرور في الملفات:
  - `apply_migration.bat`
  - `apply_migration.ps1`
  - `appsettings.json`

### خطأ: "database does not exist"
- أنشئ قاعدة البيانات أولاً:
```sql
CREATE DATABASE glory77_dev;
```
