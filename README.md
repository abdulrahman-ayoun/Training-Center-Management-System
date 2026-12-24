# Training Center Management System

## المرحلة الأولى • تحليل المطلوب

الموقع لمركز واحد. الزائر يقرأ القوائم والتفاصيل ويبحث عن طالب بالاسم والتخصص. بعد الدخول يستطيع المستخدم إدارة الطلاب والمدربين والدورات وتعيين مدرب وتسجيل طالب وإلغاء تسجيله. حساب المستخدم مستقل عن سجلات الطلاب والمدربين. لا توجد أدوار.

الصفحات المخطط لها هي الدخول وإنشاء حساب، قوائم الطلاب والمدربين والدورات ونماذج الإضافة والتعديل، تفاصيل الطالب ودوراته، تفاصيل الدورة وطلابها، ونموذج التسجيل. تعرض الواجهة أخطاء التحقق وتحتفظ بالقيم عند الفشل.

## المرحلة الثانية • تصميم PostgreSQL

لكل جدول مفتاح رقمي Id. الحقول مطلوبة عدا InstructorId.

| الجدول | الحقول | القيود |
|---|---|---|
| Students | Name, Email, Age, Major, Phone | العمر من 16 إلى 100 |
| Instructors | Name, Email, Specialization | يمكن للمدرب تدريس أكثر من دورة |
| Courses | Title, Description, Capacity, StartDate, EndDate, InstructorId | السعة موجبة والنهاية بعد البداية |
| Enrollments | StudentId, CourseId, EnrollmentDate, Status | تسجيل نشط واحد لكل طالب ودورة |
| Users | Email, PasswordHash | البريد فريد، ولا تُحفظ كلمة المرور الأصلية |

يرتبط الطالب بالدورة عبر Enrollments. إلغاء التسجيل يغيّر Active إلى Cancelled ويحرّر المقعد ويحتفظ بالسجل. الحالة الثالثة Completed. يمنع التصميم حذف سجل مرتبط ببيانات أخرى. ستتحقق خدمة التسجيل من السعة قبل الحفظ.

## تشغيل المشروع محليًا

المتطلبات Windows x64 و.NET 10 SDK وNode.js مع npm وPostgreSQL على localhost:5432. يحتاج أول تشغيل اتصالًا لاستعادة الحزم. أوقف النسخة السابقة على المنفذين 5000 و4200. فك الضغط في مجلد مستقل وشغّل Start.cmd. اكتب كلمة مرور postgres في النافذة فقط. لا تضع كلمة المرور أو رمز JWT في Git.

يشغّل Start.cmd الموقع على http://localhost:4200 والـAPI على http://localhost:5000 باستخدام قاعدة TrainingCenterDemo. لا يضيف سجلات اختبار عند كل تشغيل. تُضاف بيانات طالبين تجريبيين عند التهيئة الأولى فقط. تبقى قاعدة TrainingCenterFullStack القديمة وبياناتها منفصلة. الحسابات مستقلة بين القاعدتين. أنشئ حسابًا عبر Register ثم Login. أعد تسجيل الدخول بعد إعادة تشغيل الخادم لأن مفتاح JWT مؤقت. الترقيات موجودة في TrainingCenter.Api/Migrations.

## الاختبارات

لا تشغّل الاختبارات على قاعدة العرض. أوقف خادم العرض قبل بدء خادم الاختبار. افتح PowerShell داخل TrainingCenter.Api واستخدم الأوامر أدناه لتشغيل الخادم بقاعدة البيانات الأصلية TrainingCenterFullStack بعد إعداد الأدوات بواسطة Start.cmd.

```powershell
$env:TRAINING_DB_PASSWORD = [System.Net.NetworkCredential]::new('', (Read-Host 'Local postgres password' -AsSecureString)).Password
..\.tools\dotnet-ef.exe database update
dotnet run --launch-profile TrainingCenter.Api
```

من جذر المشروع في نافذة ثانية شغّل node QA/run.mjs عند الحاجة فقط. الاختبارات تضيف بيانات تجريبية إلى قاعدة الاختبار وتكتب النتائج في [Results.md](QA/Results.md). ملف [REPORT.md](QA/REPORT.md) هو الخطة الأصلية. يمكن استيراد [مجموعة Postman](QA/TrainingCenter.postman_collection.json) وتشغيلها بالترتيب على خادم الاختبار. لا تعرض كلمات المرور أو رموز JWT في الصور.
