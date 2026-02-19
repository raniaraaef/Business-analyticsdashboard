# 📦 خطوات رفع المشروع على GitHub

## الخطوة 1: إنشاء Repository على GitHub

1. اذهبي إلى https://github.com
2. اضغطي على زر "+" في الأعلى واختاري "New repository"
3. املأي البيانات:
   - Repository name: `business-analytics-dashboard`
   - Description: `Full-stack business analytics dashboard with ASP.NET Core API`
   - اختاري Public
   - لا تختاري "Initialize with README" (لأن عندنا README جاهز)
4. اضغطي "Create repository"

## الخطوة 2: تجهيز المشروع محلياً

افتحي PowerShell في مجلد المشروع واكتبي:

```powershell
# تهيئة Git في المشروع
git init

# إضافة كل الملفات
git add .

# عمل أول commit
git commit -m "Initial commit: Business Analytics Dashboard"

# ربط المشروع بـ GitHub (غيري YOUR_USERNAME باسمك على GitHub)
git remote add origin https://github.com/YOUR_USERNAME/business-analytics-dashboard.git

# رفع الكود على GitHub
git branch -M main
git push -u origin main
```

## الخطوة 3: التأكد من الرفع

1. ارجعي لصفحة الـ Repository على GitHub
2. اعملي Refresh
3. لازم تشوفي كل الملفات موجودة

## 🎯 أوامر Git مفيدة للمستقبل

### لو عايزة تعدلي حاجة وترفعيها تاني:

```powershell
# شوفي الملفات المتغيرة
git status

# أضيفي الملفات المتغيرة
git add .

# اعملي commit مع رسالة توضيحية
git commit -m "Update: وصف التعديل اللي عملتيه"

# ارفعي على GitHub
git push
```

### أوامر مفيدة تانية:

```powershell
# شوفي تاريخ الـ commits
git log

# شوفي الفروع الموجودة
git branch

# ارجعي لآخر commit
git reset --hard HEAD

# شوفي الفروق بين الملفات
git diff
```

## 📝 ملاحظات مهمة

1. **لا ترفعي ملفات حساسة:**
   - الـ `.gitignore` موجود ويمنع رفع ملفات `bin/` و `obj/`
   - لو عندك API keys أو passwords، لا تحطيهم في الكود

2. **اكتبي commit messages واضحة:**
   - ✅ "Add customer filtering feature"
   - ✅ "Fix chart display bug"
   - ❌ "update"
   - ❌ "changes"

3. **اعملي commits صغيرة:**
   - كل ما تخلصي feature أو fix، اعملي commit
   - أحسن من commit واحد كبير فيه كل حاجة

## 🚀 نشر المشروع (Deployment)

### خيار 1: GitHub Pages (للـ Frontend فقط)

```powershell
# إنشاء فرع gh-pages
git checkout -b gh-pages
git push origin gh-pages
```

ثم:
1. اذهبي لـ Settings في الـ Repository
2. اختاري Pages من القائمة
3. اختاري Branch: gh-pages
4. احفظي

الموقع هيكون متاح على:
`https://YOUR_USERNAME.github.io/business-analytics-dashboard/my-dashboard.html`

⚠️ ملحوظة: GitHub Pages للـ Frontend فقط. الـ API محتاج hosting منفصل.

### خيار 2: Netlify (للـ Frontend)

1. اذهبي إلى https://netlify.com
2. اضغطي "Add new site" > "Import an existing project"
3. اختاري GitHub واختاري الـ Repository
4. اضغطي Deploy

### خيار 3: Azure (للـ API)

1. إنشاء حساب على https://azure.microsoft.com
2. إنشاء App Service
3. Deploy من GitHub مباشرة

## 📸 إضافة Screenshots

1. خذي screenshots من المشروع
2. إنشئي مجلد `screenshots` في المشروع
3. احفظي الصور فيه
4. ارفعيهم على GitHub:

```powershell
git add screenshots/
git commit -m "Add project screenshots"
git push
```

## ✅ Checklist قبل النشر

- [ ] كل الملفات مرفوعة على GitHub
- [ ] README.md محدث بمعلومات المشروع
- [ ] .gitignore موجود
- [ ] Screenshots مضافة
- [ ] الكود نظيف ومنظم
- [ ] لا توجد ملفات حساسة
- [ ] الـ API شغال محلياً
- [ ] الـ Frontend شغال محلياً

---

🎉 بالتوفيق يا رانيا!
