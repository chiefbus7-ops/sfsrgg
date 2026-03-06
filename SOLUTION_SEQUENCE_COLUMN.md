# حل مشكلة عمود sequence في جدول discount_vouchers

## المشكلة
عند إنشاء سند خصم، يظهر خطأ:
```
column "sequence" of relation "discount_vouchers" does not exist
```

## الحل

### الطريقة 1: استخدام SQL مباشرة (الموصى بها)

قم بتنفيذ الأمر التالي مباشرة على قاعدة البيانات PostgreSQL:

```sql
ALTER TABLE discount_vouchers 
ADD COLUMN IF NOT EXISTS sequence INTEGER NOT NULL DEFAULT 0;
```

**كيفية التنفيذ:**

1. **إذا كان لديك psql مثبت:**
```bash
psql -h localhost -p 5433 -U postgres -d glory77_dev -c "ALTER TABLE discount_vouchers ADD COLUMN IF NOT EXISTS sequence INTEGER NOT NULL DEFAULT 0;"
```

2. **أو عبر أي أداة إدارة قاعدة بيانات (مثل pgAdmin):**
   - افتح أداة إدارة قاعدة البيانات
   - اتصل بقاعدة البيانات `glory77_dev`
   - نفذ الأمر SQL أعلاه

3. **أو عبر PowerShell مع Npgsql (إذا كان مثبت):**
```powershell
$connectionString = "Host=localhost;Port=5433;Database=glory77_dev;Username=postgres;Password=782871439"
# استخدام Npgsql.NET إذا كان متاحاً
```

### الطريقة 2: استخدام Migration عبر Entity Framework

تم تعديل Migration `20260111001543_AddSequenceToDiscountVouchersTable.cs` لاستخدام SQL مباشرة.

لكن لأن Migration تم تطبيقها بالفعل (بشكل فارغ)، يجب:

1. **حذف Migration من جدول __EFMigrationsHistory:**
```sql
DELETE FROM "__EFMigrationsHistory" 
WHERE "MigrationId" = '20260111001543_AddSequenceToDiscountVouchersTable';
```

2. **ثم إعادة تطبيق Migration:**
```bash
dotnet ef database update
```

**أو** يمكنك ببساطة استخدام الطريقة 1 (SQL مباشر) - وهي الأسهل والأسرع!

## التحقق من النجاح

بعد تطبيق الحل، تحقق من وجود العمود:

```sql
SELECT column_name, data_type, is_nullable, column_default 
FROM information_schema.columns 
WHERE table_name = 'discount_vouchers' 
AND column_name = 'sequence';
```

يجب أن ترى النتيجة:
```
column_name | data_type | is_nullable | column_default
------------|-----------|-------------|---------------
sequence    | integer   | NO          | 0
```

## بعد تطبيق الحل

بعد إضافة العمود، يجب أن يعمل إنشاء سندات الخصم بشكل صحيح بدون أي أخطاء.
